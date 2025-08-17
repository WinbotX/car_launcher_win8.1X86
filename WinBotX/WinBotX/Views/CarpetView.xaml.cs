using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Speech.Synthesis;
using System.Speech.Recognition;
using WinBotX.Services;
using System.Collections.Generic;

namespace WinBotX.Views
{
    public partial class CarpetView : UserControl
    {
        private DispatcherTimer _animationTimer;
        private readonly Random _random = new Random();
        private readonly SpeechSynthesizer _synthesizer = new SpeechSynthesizer();

        private readonly List<string> _jokes = new List<string>
        {
            "Perché i computer hanno sempre freddo? Perché lasciano sempre le finestre aperte!",
            "Cosa dice un programmatore quando muore? 'Hello, world'... No, scherzo, dice 'null pointer exception'!",
            "Qual è il colmo per un informatico? Avere un hardware debole e un software instabile."
        };

        private readonly List<string> _advice = new List<string>
        {
            "Ricorda di fare delle pause regolari. I tuoi occhi e la tua mente ti ringrazieranno.",
            "Un backup al giorno toglie il medico di torno... o almeno, il tecnico.",
            "Non rimandare a domani quello che puoi far fare a uno script oggi."
        };

        public CarpetView()
        {
            InitializeComponent();
        }

        private void CarpetView_Loaded(object sender, RoutedEventArgs e)
        {
            _synthesizer.SpeakAsync("Ciao winbotX!");
            _animationTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
            _animationTimer.Tick += AnimationTimer_Tick;
            _animationTimer.Start();
            AnimationTimer_Tick(null, null);
        }

        private void CarpetView_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_animationTimer != null)
            {
                _animationTimer.Stop();
                _animationTimer.Tick -= AnimationTimer_Tick;
            }
            VoiceRecognitionService.Instance.SpeechRecognized -= OnSpeechRecognized;
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            MoveEye(LeftEye);
            MoveEye(RightEye);
        }

        private void MoveEye(Ellipse eye)
        {
            if (EyeCanvas.ActualWidth > eye.Width && EyeCanvas.ActualHeight > eye.Height)
            {
                Canvas.SetLeft(eye, _random.NextDouble() * (EyeCanvas.ActualWidth - eye.Width));
                Canvas.SetTop(eye, _random.NextDouble() * (EyeCanvas.ActualHeight - eye.Height));
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateToHome();
        }

        private void TalkButton_Click(object sender, RoutedEventArgs e)
        {
            TalkButton.Content = "Listening...";
            TalkButton.IsEnabled = false;

            var choices = new Choices("raccontami una barzelletta", "che ore sono", "dammi un consiglio");
            var grammar = new Grammar(new GrammarBuilder(choices));

            VoiceRecognitionService.Instance.LoadGrammar(grammar);
            VoiceRecognitionService.Instance.SpeechRecognized += OnSpeechRecognized;
            _synthesizer.SpeakAsync("Sono in ascolto.");
        }

        private void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                switch (e.Result.Text)
                {
                    case "raccontami una barzelletta":
                        _synthesizer.SpeakAsync(_jokes[_random.Next(_jokes.Count)]);
                        break;
                    case "che ore sono":
                        string time = $"Sono le {DateTime.Now:HH:mm}";
                        _synthesizer.SpeakAsync(time);
                        break;
                    case "dammi un consiglio":
                        _synthesizer.SpeakAsync(_advice[_random.Next(_advice.Count)]);
                        break;
                }
            });
        }
    }
}
