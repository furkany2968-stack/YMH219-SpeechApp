using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp.Services
{
    public class TextToSpeechService : IDisposable
    {
        private readonly SpeechSynthesizer _synthesizer;
        private bool _disposed;

        public event EventHandler<SynthesizerState>? StateChanged;
        public event EventHandler<string>? ErrorOccurred;

        public SynthesizerState CurrentState => _synthesizer.State;

        public TextToSpeechService()
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SetOutputToDefaultAudioDevice();

            _synthesizer.StateChanged += (s, e) => StateChanged?.Invoke(this, e.State);
            _synthesizer.SpeakCompleted += (s, e) =>
            {
                if (e.Error != null)
                {
                    ErrorOccurred?.Invoke(this, $"Okuma hatası: {e.Error.Message}");
                }
            };
        }

        public IReadOnlyList<string> GetInstalledVoices()
        {
            return _synthesizer
                .GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }

        public void Speak(string text, string? voiceName, int rate)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Okutulacak metin boş olamaz.");
            }

            // Duraklatılmış haldeyken iptal edilirse motor kilitlenmesin diye önce devam ettirilir
            if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
            }

            _synthesizer.SpeakAsyncCancelAll();

            if (!string.IsNullOrWhiteSpace(voiceName))
            {
                _synthesizer.SelectVoice(voiceName);
            }

            _synthesizer.Rate = Math.Clamp(rate, -10, 10);
            _synthesizer.SpeakAsync(text);
        }

        public void TogglePauseResume()
        {
            if (_synthesizer.State == SynthesizerState.Speaking)
            {
                _synthesizer.Pause();
            }
            else if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
            }
        }

        public void Stop()
        {
            if (_synthesizer.State == SynthesizerState.Paused)
            {
                _synthesizer.Resume();
            }

            _synthesizer.SpeakAsyncCancelAll();
        }

        public void Dispose()
        {
            if (_disposed) return;

            Stop();
            _synthesizer.Dispose();
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
