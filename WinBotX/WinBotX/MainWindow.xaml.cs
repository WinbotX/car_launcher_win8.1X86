using System.Windows;
using System.Windows.Controls;
using System.Speech.Synthesis;
using System.Speech.Recognition; // Added for voice recognition
using System.Media;
using System.IO;
using WinBotX.Services; // Added for the service
using WinBotX.Views;

namespace WinBotX
{
    public partial class MainWindow : Window
    {
        private object _mainScreenContent;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _mainScreenContent = this.Content;
            ShowSeatbeltReminder();
            InitializeVoiceRecognition();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Stop voice recognition when the app closes
            VoiceRecognitionService.Instance.StopRecognition();
        }

        private void ShowSeatbeltReminder()
        {
            var reminderView = new SeatbeltReminderView();
            OverlayContainer.Children.Add(reminderView);
            OverlayContainer.Visibility = Visibility.Visible;

            try
            {
                string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", "belt_alert.wav");
                if (File.Exists(soundPath))
                {
                    new SoundPlayer(soundPath).Play();
                }
                new SpeechSynthesizer().SpeakAsync("Mettetevi la cintura, grazie.");
            }
            catch { /* Ignore media errors */ }
        }

        private void InitializeVoiceRecognition()
        {
            var choices = new Choices("Musica", "Mappe", "Giochi", "Modalità Carpet", "Chiudi");
            var grammarBuilder = new GrammarBuilder(choices);
            var grammar = new Grammar(grammarBuilder);

            VoiceRecognitionService.Instance.LoadGrammar(grammar);
            VoiceRecognitionService.Instance.SpeechRecognized += OnSpeechRecognized;
            VoiceRecognitionService.Instance.StartRecognition();
        }

        private void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string command = e.Result.Text;
            // Ensure we are on the main screen before processing navigation commands
            if (this.Content != _mainScreenContent) return;

            Dispatcher.Invoke(() =>
            {
                switch (command)
                {
                    case "Musica":
                        MusicButton_Click(null, null);
                        break;
                    case "Mappe":
                        MapButton_Click(null, null);
                        break;
                    case "Giochi":
                        GamesButton_Click(null, null);
                        break;
                    case "Modalità Carpet":
                        CarpetModeButton_Click(null, null);
                        break;
                    case "Chiudi": // "Close" command
                        Application.Current.Shutdown();
                        break;
                }
            });
        }

        public void NavigateToHome()
        {
            this.Content = _mainScreenContent;
            // When returning home, re-enable home screen grammar
            InitializeVoiceRecognition();
        }

        public void DismissOverlay()
        {
            OverlayContainer.Children.Clear();
            OverlayContainer.Visibility = Visibility.Collapsed;
        }

        private void MusicButton_Click(object sender, RoutedEventArgs e)
        {
            VoiceRecognitionService.Instance.SpeechRecognized -= OnSpeechRecognized;
            this.Content = new MusicView();
        }

        private void MapButton_Click(object sender, RoutedEventArgs e)
        {
            VoiceRecognitionService.Instance.SpeechRecognized -= OnSpeechRecognized;
            this.Content = new MapView();
        }

        private void GamesButton_Click(object sender, RoutedEventArgs e)
        {
            VoiceRecognitionService.Instance.SpeechRecognized -= OnSpeechRecognized;
            this.Content = new GamesView();
        }

        private void CarpetModeButton_Click(object sender, RoutedEventArgs e)
        {
            VoiceRecognitionService.Instance.SpeechRecognized -= OnSpeechRecognized;
            this.Content = new CarpetView();
        }
    }
}
