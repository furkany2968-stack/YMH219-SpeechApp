using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Recognition;

namespace YMH219_SpeechApp.Services
{
    public class SpeechToTextService : IDisposable
    {
        private SpeechRecognitionEngine? _recognizer;
        private bool _disposed;

        public bool IsListening { get; private set; }

        public event EventHandler<string>? TextRecognized;
        public event EventHandler<bool>? ListeningStateChanged;
        public event EventHandler<string>? ErrorOccurred;

        public IReadOnlyList<RecognizerInfo> GetInstalledRecognizers()
        {
            return SpeechRecognitionEngine.InstalledRecognizers().ToList();
        }

        public void StartListening(RecognizerInfo? recognizerInfo)
        {
            if (IsListening) return;

            if (recognizerInfo == null)
            {
                throw new InvalidOperationException(
                    "Sistemde yüklü bir Windows konuşma tanıma dili bulunamadı. " +
                    "Windows Ayarları > Zaman ve Dil > Konuşma bölümünden bir dil paketi yükleyin.");
            }

            CleanupEngine();

            try
            {
                _recognizer = new SpeechRecognitionEngine(recognizerInfo);
                _recognizer.LoadGrammar(new DictationGrammar());

                try
                {
                    _recognizer.SetInputToDefaultAudioDevice();
                }
                catch (InvalidOperationException ex)
                {
                    throw new InvalidOperationException(
                        "Varsayılan mikrofon bulunamadı veya erişim izni yok. " +
                        "Mikrofon bağlantısını ve Windows gizlilik ayarlarını kontrol edin.", ex);
                }

                _recognizer.SpeechRecognized += OnSpeechRecognized;
                _recognizer.RecognizeCompleted += OnRecognizeCompleted;

                _recognizer.RecognizeAsync(RecognizeMode.Multiple);
                IsListening = true;
                ListeningStateChanged?.Invoke(this, true);
            }
            catch
            {
                CleanupEngine();
                throw;
            }
        }

        public void StopListening()
        {
            if (!IsListening || _recognizer == null) return;

            try
            {
                _recognizer.RecognizeAsyncStop();
            }
            catch (InvalidOperationException)
            {
                _recognizer.RecognizeAsyncCancel();
            }

            IsListening = false;
            ListeningStateChanged?.Invoke(this, false);
        }

        private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
            {
                TextRecognized?.Invoke(this, e.Result.Text);
            }
        }

        private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
        {
            IsListening = false;
            ListeningStateChanged?.Invoke(this, false);

            if (e.Error != null)
            {
                ErrorOccurred?.Invoke(this, $"Konuşma tanıma hatası: {e.Error.Message}");
            }
        }

        private void CleanupEngine()
        {
            if (_recognizer == null) return;

            _recognizer.SpeechRecognized -= OnSpeechRecognized;
            _recognizer.RecognizeCompleted -= OnRecognizeCompleted;

            try
            {
                _recognizer.RecognizeAsyncCancel();
            }
            catch
            {
                // Motor zaten durmuşsa yoksay
            }

            _recognizer.Dispose();
            _recognizer = null;
            IsListening = false;
        }

        public void Dispose()
        {
            if (_disposed) return;

            CleanupEngine();
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
