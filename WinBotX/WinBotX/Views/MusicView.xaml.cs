using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WinBotX.Views
{
    /// <summary>
    /// Interaction logic for MusicView.xaml
    /// </summary>
    public partial class MusicView : UserControl
    {
        private readonly MediaPlayer _mediaPlayer = new MediaPlayer();
        private List<string> _musicFiles = new List<string>();

        public MusicView()
        {
            InitializeComponent();
            this.Loaded += MusicView_Loaded;
        }

        private void MusicView_Loaded(object sender, RoutedEventArgs e)
        {
            string myMusic = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
            string musicFolderPath = Path.Combine(myMusic, "WinBotX_Music");

            try
            {
                if (!Directory.Exists(musicFolderPath))
                {
                    Directory.CreateDirectory(musicFolderPath);
                }

                var supportedExtensions = new string[] { ".mp3", ".wav" };
                _musicFiles = Directory.GetFiles(musicFolderPath)
                                      .Where(f => supportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                                      .ToList();

                SongListBox.Items.Clear();
                foreach (var file in _musicFiles)
                {
                    SongListBox.Items.Add(Path.GetFileNameWithoutExtension(file));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading music files: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            if (SongListBox.SelectedIndex != -1)
            {
                try
                {
                    string selectedFilePath = _musicFiles[SongListBox.SelectedIndex];
                    _mediaPlayer.Open(new Uri(selectedFilePath));
                    _mediaPlayer.Play();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error playing file: {ex.Message}", "Playback Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (_mediaPlayer.CanPause)
            {
                _mediaPlayer.Pause();
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _mediaPlayer.Stop();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            _mediaPlayer.Stop();
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateToHome();
        }
    }
}
