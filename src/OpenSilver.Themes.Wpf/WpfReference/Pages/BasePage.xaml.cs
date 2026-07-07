using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace WpfReference.Pages
{
    public partial class BasePage : Page
    {
        public BasePage()
        {
            this.InitializeComponent();
        }

        private void Thumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            var thumb = sender as Thumb;
            if (thumb == null) return;
            var left = Canvas.GetLeft(thumb) + e.HorizontalChange;
            var top = Canvas.GetTop(thumb) + e.VerticalChange;

            Canvas.SetLeft(thumb, left);
            Canvas.SetTop(thumb, top);
        }

        private void OpenSampleWindow_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Title",
                Content = new TextBlock { Text = "ChildWindow", Margin = new Thickness(10) },
                Width = 304,
                Height = 152,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Window.GetWindow(this)
            };
            window.ShowDialog();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem)
            {
                MenuOutputTextBlock.Text = $"Clicked: {menuItem.Header}";
            }
        }
    }
}
