using System;
using System.Speech.Recognition;
using System.Windows; // For MessageBox

namespace WinBotX.Services
{
    public class VoiceRecognitionService
    {
        private static VoiceRecognitionService _instance;
        public static VoiceRecognitionService Instance => _instance ?? (_instance = new VoiceRecognitionService());

        private readonly SpeechRecognitionEngine _recognizer;

        public event EventHandler<SpeechRecognizedEventArgs> SpeechRecognized;

        private VoiceRecognitionService()
        {
            try
            {
                _recognizer = new SpeechRecognitionEngine();
                _recognizer.SetInputToDefaultAudioDevice();
                _recognizer.SpeechRecognized += OnSpeechRecognized;
            }
            catch (Exception)
            {
                // This can happen if no audio input device is available or speech components are not installed.
                _recognizer = null;
                MessageBox.Show("Could not initialize speech recognition. Please ensure a microphone is connected and language packs are installed.", "Speech Recognition Error");
            }
        }

        private void OnSpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            // Forward the event to external listeners
            if (e.Result != null && e.Result.Confidence > 0.7) // Only accept reasonably confident matches
            {
                SpeechRecognized?.Invoke(this, e);
            }
        }

        public void LoadGrammar(Grammar grammar)
        {
            if (_recognizer == null) return;
            _recognizer.UnloadAllGrammars();
            _recognizer.LoadGrammar(grammar);
        }

        public void StartRecognition()
        {
            if (_recognizer == null) return;
            try
            {
                if (_recognizer.AudioState == AudioState.Stopped)
                {
                    _recognizer.RecognizeAsync(RecognizeMode.Multiple);
                }
            }
            catch (InvalidOperationException)
            {
                // Can happen if it's already running in some state. Ignore.
            }
        }

        public void StopRecognition()
        {
            if (_recognizer == null) return;
            if (_recognizer.AudioState != AudioState.Stopped)
            {
                _recognizer.RecognizeAsyncStop();
            }
        }
    }
}
