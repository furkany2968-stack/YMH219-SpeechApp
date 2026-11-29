using System.Drawing;
using System.Windows.Forms;

namespace YMH219_SpeechApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        // TTS Kontrolleri
        private GroupBox grpTts = null!;
        private RichTextBox rtbTtsInput = null!;
        private Label lblVoice = null!;
        private ComboBox cmbVoices = null!;
        private Label lblRate = null!;
        private TrackBar trkRate = null!;
        private Button btnTtsStart = null!;
        private Button btnTtsPauseResume = null!;
        private Button btnTtsStop = null!;
        private Button btnTtsClear = null!;

        // STT Kontrolleri
        private GroupBox grpStt = null!;
        private RichTextBox rtbSttOutput = null!;
        private Label lblRecognizer = null!;
        private ComboBox cmbRecognizers = null!;
        private CheckBox chkTimestamp = null!;
        private Button btnSttStart = null!;
        private Button btnSttStop = null!;
        private Button btnSttClear = null!;
        private Button btnSttSave = null!;

        // Durum Çubuğu
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblStatus = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            grpTts = new GroupBox();
            rtbTtsInput = new RichTextBox();
            lblVoice = new Label();
            cmbVoices = new ComboBox();
            lblRate = new Label();
            trkRate = new TrackBar();
            btnTtsStart = new Button();
            btnTtsPauseResume = new Button();
            btnTtsStop = new Button();
            btnTtsClear = new Button();

            grpStt = new GroupBox();
            rtbSttOutput = new RichTextBox();
            lblRecognizer = new Label();
            cmbRecognizers = new ComboBox();
            chkTimestamp = new CheckBox();
            btnSttStart = new Button();
            btnSttStop = new Button();
            btnSttClear = new Button();
            btnSttSave = new Button();

            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();

            ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
            grpTts.SuspendLayout();
            grpStt.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // ===== TTS GroupBox =====
            grpTts.Text = "Text-to-Speech (Metinden Sese)";
            grpTts.Location = new Point(12, 12);
            grpTts.Size = new Size(736, 265);
            grpTts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            rtbTtsInput.Location = new Point(15, 25);
            rtbTtsInput.Size = new Size(706, 130);
            rtbTtsInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbTtsInput.Font = new Font("Segoe UI", 10F);

            lblVoice.Text = "Ses:";
            lblVoice.AutoSize = true;
            lblVoice.Location = new Point(15, 171);

            cmbVoices.Location = new Point(55, 168);
            cmbVoices.Size = new Size(275, 23);
            cmbVoices.DropDownStyle = ComboBoxStyle.DropDownList;

            lblRate.Text = "Hız: 0";
            lblRate.AutoSize = true;
            lblRate.Location = new Point(350, 171);

            trkRate.Location = new Point(410, 164);
            trkRate.Size = new Size(180, 35);
            trkRate.Minimum = -10;
            trkRate.Maximum = 10;
            trkRate.Value = 0;
            trkRate.TickFrequency = 2;

            btnTtsStart.Text = "Başlat";
            btnTtsStart.Location = new Point(15, 212);
            btnTtsStart.Size = new Size(110, 34);

            btnTtsPauseResume.Text = "Duraklat";
            btnTtsPauseResume.Location = new Point(135, 212);
            btnTtsPauseResume.Size = new Size(125, 34);
            btnTtsPauseResume.Enabled = false;

            btnTtsStop.Text = "Durdur";
            btnTtsStop.Location = new Point(270, 212);
            btnTtsStop.Size = new Size(110, 34);
            btnTtsStop.Enabled = false;

            btnTtsClear.Text = "Temizle";
            btnTtsClear.Location = new Point(390, 212);
            btnTtsClear.Size = new Size(110, 34);

            grpTts.Controls.AddRange(new Control[]
            {
                rtbTtsInput, lblVoice, cmbVoices, lblRate, trkRate,
                btnTtsStart, btnTtsPauseResume, btnTtsStop, btnTtsClear
            });

            // ===== STT GroupBox =====
            grpStt.Text = "Speech-to-Text (Sesten Metne)";
            grpStt.Location = new Point(12, 288);
            grpStt.Size = new Size(736, 285);
            grpStt.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            rtbSttOutput.Location = new Point(15, 25);
            rtbSttOutput.Size = new Size(706, 155);
            rtbSttOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbSttOutput.Font = new Font("Segoe UI", 10F);

            lblRecognizer.Text = "Tanıma Dili:";
            lblRecognizer.AutoSize = true;
            lblRecognizer.Location = new Point(15, 196);
            lblRecognizer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            cmbRecognizers.Location = new Point(105, 192);
            cmbRecognizers.Size = new Size(275, 23);
            cmbRecognizers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecognizers.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            chkTimestamp.Text = "Zaman damgası ekle";
            chkTimestamp.AutoSize = true;
            chkTimestamp.Checked = true;
            chkTimestamp.Location = new Point(400, 195);
            chkTimestamp.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnSttStart.Text = "Dinlemeyi Başlat";
            btnSttStart.Location = new Point(15, 232);
            btnSttStart.Size = new Size(145, 34);
            btnSttStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnSttStop.Text = "Dinlemeyi Durdur";
            btnSttStop.Location = new Point(170, 232);
            btnSttStop.Size = new Size(145, 34);
            btnSttStop.Enabled = false;
            btnSttStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnSttClear.Text = "Temizle";
            btnSttClear.Location = new Point(325, 232);
            btnSttClear.Size = new Size(110, 34);
            btnSttClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnSttSave.Text = ".txt Kaydet";
            btnSttSave.Location = new Point(445, 232);
            btnSttSave.Size = new Size(125, 34);
            btnSttSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            grpStt.Controls.AddRange(new Control[]
            {
                rtbSttOutput, lblRecognizer, cmbRecognizers, chkTimestamp,
                btnSttStart, btnSttStop, btnSttClear, btnSttSave
            });

            // ===== StatusStrip =====
            lblStatus.Text = "Durum: Hazır";
            statusStrip.Items.Add(lblStatus);

            // ===== MainForm =====
            Text = "YMH219 - Speech-to-Text & Text-to-Speech Uygulaması";
            ClientSize = new Size(760, 610);
            MinimumSize = new Size(720, 580);
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(grpTts);
            Controls.Add(grpStt);
            Controls.Add(statusStrip);

            ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
            grpTts.ResumeLayout(false);
            grpTts.PerformLayout();
            grpStt.ResumeLayout(false);
            grpStt.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
