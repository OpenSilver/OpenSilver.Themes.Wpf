using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfReference.Pages
{
    public partial class WpfControlsPage : Page
    {
        public WpfControlsPage()
        {
            InitializeComponent();

            var items = new List<object>
            {
                new { Name = "Alice", Age = 30, City = "Paris" },
                new { Name = "Bob", Age = 25, City = "London" },
                new { Name = "Charlie", Age = 35, City = "Berlin" },
                new { Name = "Diana", Age = 28, City = "Madrid" },
                new { Name = "Eve", Age = 42, City = "Rome" },
            };

            var listView = (ListView)((Grid)Content).Children[1];
            listView.ItemsSource = items;
        }

        private void OpenSampleWindow_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Sample Window",
                Content = new TextBlock { Text = "Window Content", Margin = new Thickness(10) },
                Width = 304,
                Height = 152,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Window.GetWindow(this)
            };
            window.ShowDialog();
        }
    }
}
