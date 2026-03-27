using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace TaskManager
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskItem> tasks;

        public MainWindow()
        {
            InitializeComponent();
            tasks = new ObservableCollection<TaskItem>();
            TaskListBox.ItemsSource = tasks;
        }

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskTextBox.Text))
            {
                tasks.Add(new TaskItem { TaskName = TaskTextBox.Text, IsCompleted = false });
                TaskTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите задачу.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem != null)
            {
                tasks.Remove((TaskItem)TaskListBox.SelectedItem);
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите задачу для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ClearAllButton_Click(object sender, RoutedEventArgs e)
        {
            tasks.Clear();
        }

        private void MarkCompletedButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem != null)
            {
                var selectedTask = (TaskItem)TaskListBox.SelectedItem;
                selectedTask.IsCompleted = !selectedTask.IsCompleted;
                TaskListBox.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите задачу для пометки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SortTasksButton_Click(object sender, RoutedEventArgs e)
        {
            var sortedTasks = tasks.OrderBy(t => t.TaskName).ToList();
            tasks = new ObservableCollection<TaskItem>(sortedTasks);
            TaskListBox.ItemsSource = tasks;
            MessageBox.Show("Задачи отсортированы по алфавиту.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class TaskItem : INotifyPropertyChanged
    {
        private string taskName;
        private bool isCompleted;

        public string TaskName
        {
            get { return taskName; }
            set
            {
                taskName = value;
                OnPropertyChanged("TaskName");
            }
        }

        public bool IsCompleted
        {
            get { return isCompleted; }
            set
            {
                isCompleted = value;
                OnPropertyChanged("IsCompleted");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class TaskStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool isCompleted && isCompleted)
            {
                return TextDecorations.Strikethrough;
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
