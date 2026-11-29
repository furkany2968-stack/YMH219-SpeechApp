using System;
using System.IO;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using System.Windows.Forms;
using YMH219_SpeechApp.Services;

namespace YMH219_SpeechApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly TextToSpeechService _ttsService;
        private readonly SpeechToTextService _sttService;

        private sealed class RecognizerItem
        {
            public RecognizerInfo Info { get; }
            public RecognizerItem(RecognizerInfo info) => Info = info;
            public override string ToString() => $"{Info.Description} ({Info.Culture.Name})";
        }

        public MainForm()
        {
            InitializeComponent();

            _ttsService = new TextToSpeechService();
            _sttService = new SpeechToTextService();

            BindEvents();
            LoadSpeechOptions();
        }

        private void BindEvents()
        {
            // TTS UI olayları
            trkRate.ValueChanged += (s, e) => lblRate.Text = $"Hız: {trkRate.Value}";
            btnTtsStart.Click += BtnTtsStart_Click;
            btnTtsPauseResume.Click += BtnTtsPauseResume_Click;
            btnTtsStop.Click += BtnTtsStop_Click;
            btnTtsClear.Click += BtnTtsClear_Click;

            // STT UI olayları
            btnSttStart.Click += BtnSttStart_Click;
            btnSttStop.Click += BtnSttStop_Click;
            btnSttClear.Click += BtnSttClear_Click;
            btnSttSave.Click += BtnSttSave_Click;

            // Servis olayları
            _ttsService.StateChanged += (s, state) => SafeInvoke(() => UpdateTtsUiState(state));
            _ttsService.ErrorOccurred += (s, msg) => SafeInvoke(() => ShowError(msg));

            _sttService.TextRecognized += (s, text) => SafeInvoke(() => AppendRecognizedText(text));
            _sttService.ListeningStateChanged += (s, isListening) => SafeInvoke(() => UpdateSttUiState(isListening));
            _sttService.ErrorOccurred += (s, msg) => SafeInvoke(() => ShowError(msg));
        }

        private void LoadSpeechOptions()
        {
            try
            {
                var voices = _ttsService.GetInstalledVoices();
                cmbVoices.Items.Clear();
                foreach (var voice in voices)
                {
                    cmbVoices.Items.Add(voice);
                }

                if (cmbVoices.Items.Count > 0)
                {
                    cmbVoices.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Yüklü sesler alınamadı: {ex.Message}");
            }

            try
            {
                var recognizers = _sttService.GetInstalledRecognizers();
                cmbRecognizers.Items.Clear();
                foreach (var rec in recognizers)
                {
                    cmbRecognizers.Items.Add(new RecognizerItem(rec));
                }

                if (cmbRecognizers.Items.Count > 0)
                {
                    cmbRecognizers.SelectedIndex = 0;
                }
                else
                {
                    UpdateStatus("Uyarı: Sistemde konuşma tanıma dil paketi bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Konuşma tanıma motorları yüklenemedi: {ex.Message}");
            }
        }

        // ===== Text-to-Speech İşlemleri =====

        private void BtnTtsStart_Click(object? sender, EventArgs e)
        {
            try
            {
                // Mikrofon dinleniyorsa çakışmayı önlemek için durdur
                if (_sttService.IsListening)
                {
                    _sttService.StopListening();
                }

                string? selectedVoice = cmbVoices.SelectedItem?.ToString();
                _ttsService.Speak(rtbTtsInput.Text, selectedVoice, trkRate.Value);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnTtsPauseResume_Click(object? sender, EventArgs e)
        {
            try
            {
                _ttsService.TogglePauseResume();
            }
            catch (Exception ex)
            {
                ShowError($"Duraklatma/Devam etme hatası: {ex.Message}");
            }
        }

        private void BtnTtsStop_Click(object? sender, EventArgs e)
        {
            _ttsService.Stop();
        }

        private void BtnTtsClear_Click(object? sender, EventArgs e)
        {
            _ttsService.Stop();
            rtbTtsInput.Clear();
            UpdateStatus("Hazır");
        }

        private void UpdateTtsUiState(SynthesizerState state)
        {
            switch (state)
            {
                case SynthesizerState.Speaking:
                    btnTtsPauseResume.Enabled = true;
                    btnTtsPauseResume.Text = "Duraklat";
                    btnTtsStop.Enabled = true;
                    UpdateStatus("Metin sesli okunuyor...");
                    break;

                case SynthesizerState.Paused:
                    btnTtsPauseResume.Enabled = true;
                    btnTtsPauseResume.Text = "Devam Et";
                    btnTtsStop.Enabled = true;
                    UpdateStatus("Okuma duraklatıldı.");
                    break;

                case SynthesizerState.Ready:
                default:
                    btnTtsPauseResume.Enabled = false;
                    btnTtsPauseResume.Text = "Duraklat";
                    btnTtsStop.Enabled = false;
                    if (!_sttService.IsListening)
                    {
                        UpdateStatus("Hazır");
                    }
                    break;
            }
        }

        // ===== Speech-to-Text İşlemleri =====

        private void BtnSttStart_Click(object? sender, EventArgs e)
        {
            try
            {
                // Sesli okuma aktifse mikrofon kendi sesini dinlemesin diye durdur
                if (_ttsService.CurrentState != SynthesizerState.Ready)
                {
                    _ttsService.Stop();
                }

                var selectedItem = cmbRecognizers.SelectedItem as RecognizerItem;
                _sttService.StartListening(selectedItem?.Info);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                UpdateSttUiState(false);
            }
        }

        private void BtnSttStop_Click(object? sender, EventArgs e)
        {
            _sttService.StopListening();
        }

        private void BtnSttClear_Click(object? sender, EventArgs e)
        {
            rtbSttOutput.Clear();
        }

        private void BtnSttSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbSttOutput.Text))
            {
                MessageBox.Show("Kaydedilecek metin bulunmuyor.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
                Title = "Metni Kaydet"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(dialog.FileName, rtbSttOutput.Text, Encoding.UTF8);
                    UpdateStatus($"Metin kaydedildi: {Path.GetFileName(dialog.FileName)}");
                }
                catch (Exception ex)
                {
                    ShowError($"Dosya kaydedilemedi: {ex.Message}");
                }
            }
        }

        private void AppendRecognizedText(string text)
        {
            string line = chkTimestamp.Checked
                ? $"[{DateTime.Now:HH:mm:ss}] {text}"
                : text;

            rtbSttOutput.AppendText(line + Environment.NewLine);
            rtbSttOutput.ScrollToCaret();
        }

        private void UpdateSttUiState(bool isListening)
        {
            btnSttStart.Enabled = !isListening;
            btnSttStop.Enabled = isListening;
            cmbRecognizers.Enabled = !isListening;

            if (isListening)
            {
                UpdateStatus("Mikrofon dinleniyor... Konuşabilirsiniz.");
            }
            else if (_ttsService.CurrentState == SynthesizerState.Ready)
            {
                UpdateStatus("Hazır");
            }
        }

        // ===== Yardımcı Metotlar ve Kaynak Temizliği =====

        private void UpdateStatus(string message)
        {
            lblStatus.Text = $"Durum: {message}";
        }

        private void ShowError(string message)
        {
            UpdateStatus("Hata oluştu.");
            MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void SafeInvoke(Action action)
        {
            if (IsDisposed || Disposing) return;

            if (InvokeRequired)
            {
                BeginInvoke(action);
            }
            else
            {
                action();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _ttsService.Dispose();
            _sttService.Dispose();
            base.OnFormClosing(e);
        }
    }
}
