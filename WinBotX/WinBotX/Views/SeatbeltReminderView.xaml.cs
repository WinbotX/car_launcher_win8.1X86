using System.Windows;
using System.Windows.Controls;

namespace WinBotX.Views
{
    /// <summary>
    /// Interaction logic for SeatbeltReminderView.xaml
    /// </summary>
    public partial class SeatbeltReminderView : UserControl
    {
        public SeatbeltReminderView()
        {
            InitializeComponent();
        }

        private void DismissButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.DismissOverlay();
        }
    }
}
