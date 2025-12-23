using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using SmartTodoWPF.Models;
using SmartTodoWPF.Services;

namespace SmartTodoWPF;

public partial class MainWindow : Window
{
    private readonly TodoManager manager = new();

    public MainWindow()
    {
        InitializeComponent();
        manager.LoadFromFile();
        Refresh();
    }

    private void Refresh()
    {
        TodoGrid.ItemsSource = null;
        TodoGrid.ItemsSource = manager.GetTasks();
    }

    private void AddTask_Click(object sender, RoutedEventArgs e)
    {
        if (TitleBox.Text == "" || PriorityBox.SelectedItem == null || DueDatePicker.SelectedDate == null)
            return;

        manager.AddTask(
            TitleBox.Text,
            (PriorityBox.SelectedItem as ComboBoxItem).Content.ToString(),
            DescriptionBox.Text,
            DueDatePicker.SelectedDate.Value
        );

        TitleBox.Clear();
        Refresh();
    }

    private void CompleteTask_Click(object sender, RoutedEventArgs e)
    {
        if (TodoGrid.SelectedItem is TodoItem task)
        {
            manager.CompleteTask(task.Id);
            Refresh();
        }
    }

    private void DeleteTask_Click(object sender, RoutedEventArgs e)
    {
        if (TodoGrid.SelectedItem is TodoItem task)
        {
            manager.DeleteTask(task.Id);
            Refresh();
        }
    }
}
