using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GMap.NET;
using GMap.NET.MapProviders;

namespace WinBotX.Views
{
    /// <summary>
    /// Interaction logic for MapView.xaml
    /// </summary>
    public partial class MapView : UserControl
    {
        public MapView()
        {
            InitializeComponent();
        }

        private void MapView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Set the cache location
                GMaps.Instance.CacheLocation = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "GMapCache");

                GMaps.Instance.Mode = AccessMode.ServerAndCache;
                // Set map provider to OpenStreetMap
                MapViewControl.MapProvider = OpenStreetMapProvider.Instance;
                MapViewControl.MinZoom = 2;
                MapViewControl.MaxZoom = 18;
                // Set initial zoom
                MapViewControl.Zoom = 12;
                // Set initial position (e.g., Rome, Italy)
                MapViewControl.Position = new PointLatLng(41.9028, 12.4964);

                // Map interaction settings
                MapViewControl.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;
                MapViewControl.CanDragMap = true;
                MapViewControl.DragButton = MouseButton.Left;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Could not initialize map: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Clean up map resources
            MapViewControl.Dispose();
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateToHome();
        }
    }
}
