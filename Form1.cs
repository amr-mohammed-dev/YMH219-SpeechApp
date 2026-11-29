using System.Globalization;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        Label lblDurum = new Label();

        RichTextBox rtbMetin = new RichTextBox();
        Button btnOku = new Button();
        Button btnDuraklat = new Button();
        Button btnOkumayiDurdur = new Button();
        Button btnMetinTemizle = new Button();

        RichTextBox rtbTanima = new RichTextBox();
        Button btnDinle = new Button();
        Button btnDinlemeyiDurdur = new Button();
        Button btnTanimaTemizle = new Button();

        SpeechSynthesizer? sentezleyici;
        SpeechRecognitionEngine? tanimaMotoru;
        bool dinliyor = false;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            SentezleyiciyiHazirla();
            DurumYaz("Hazır");

            FormClosing += (s, e) =>
            {
                sentezleyici?.Dispose();
                TanimayiKapat();
            };
        }

        private void Form1_Load(object? sender, EventArgs e)
        {

        }

        private static Button YeniDugme(string metin, int x, int y, int genislik)
        {
            Button b = new Button();
            b.Text = metin;
            b.Location = new Point(x, y);
            b.Size = new Size(genislik, 34);
            return b;
        }

        private void DurumYaz(string metin, Color? renk = null)
        {
            lblDurum.Text = "Durum: " + metin;
            lblDurum.ForeColor = renk ?? Color.Black;
        }

        private void ArayuzuOlustur()
        {
            Text = "Speech-to-Text ve Text-to-Speech";
            ClientSize = new Size(780, 520);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            lblDurum.Location = new Point(12, 12);
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            GroupBox gbOkuma = new GroupBox();
            gbOkuma.Text = "Metin → Ses (Text-to-Speech)";
            gbOkuma.Location = new Point(12, 40);
            gbOkuma.Size = new Size(756, 215);

            rtbMetin.Location = new Point(12, 26);
            rtbMetin.Size = new Size(730, 120);
            rtbMetin.Text = "Merhaba, bu bir metinden sese dönüştürme denemesidir.";

            btnOku = YeniDugme("Metni Oku", 12, 160, 130);
            btnDuraklat = YeniDugme("Duraklat", 150, 160, 130);
            btnOkumayiDurdur = YeniDugme("Durdur", 288, 160, 130);
            btnMetinTemizle = YeniDugme("Temizle", 426, 160, 130);

            gbOkuma.Controls.AddRange(new Control[]
            {
                rtbMetin, btnOku, btnDuraklat, btnOkumayiDurdur, btnMetinTemizle
            });

            GroupBox gbTanima = new GroupBox();
            gbTanima.Text = "Ses → Metin (Speech-to-Text)";
            gbTanima.Location = new Point(12, 265);
            gbTanima.Size = new Size(756, 240);

            rtbTanima.Location = new Point(12, 26);
            rtbTanima.Size = new Size(730, 135);

            btnDinle = YeniDugme("Dinlemeyi Başlat", 12, 175, 170);
            btnDinlemeyiDurdur = YeniDugme("Dinlemeyi Durdur", 190, 175, 170);
            btnTanimaTemizle = YeniDugme("Temizle", 368, 175, 130);

            gbTanima.Controls.AddRange(new Control[]
            {
                rtbTanima, btnDinle, btnDinlemeyiDurdur, btnTanimaTemizle
            });

            Controls.Add(lblDurum);
            Controls.Add(gbOkuma);
            Controls.Add(gbTanima);

            btnOku.Click += BtnOku_Click;
            btnDuraklat.Click += BtnDuraklat_Click;
            btnOkumayiDurdur.Click += BtnOkumayiDurdur_Click;
            btnMetinTemizle.Click += (s, e) => rtbMetin.Clear();

            btnDinle.Click += BtnDinle_Click;
            btnDinlemeyiDurdur.Click += BtnDinlemeyiDurdur_Click;
            btnTanimaTemizle.Click += (s, e) => rtbTanima.Clear();

            btnDinlemeyiDurdur.Enabled = false;
        }

        private void SentezleyiciyiHazirla()
        {
            try
            {
                sentezleyici = new SpeechSynthesizer();
                sentezleyici.SetOutputToDefaultAudioDevice();
                sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;

                foreach (InstalledVoice ses in sentezleyici.GetInstalledVoices())
                {
                    if (ses.VoiceInfo.Culture.TwoLetterISOLanguageName == "tr")
                    {
                        sentezleyici.SelectVoice(ses.VoiceInfo.Name);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                sentezleyici = null;
                MessageBox.Show("Ses sentezleyici başlatılamadı. Ses aygıtınızı kontrol edin.\n\n" + ex.Message);
            }
        }

        private void BtnOku_Click(object? sender, EventArgs e)
        {
            if (sentezleyici == null)
            {
                MessageBox.Show("Ses sentezleyici kullanılamıyor.");
                return;
            }

            if (string.IsNullOrWhiteSpace(rtbMetin.Text))
            {
                MessageBox.Show("Okunacak metin yok! Lütfen bir metin yazın.");
                return;
            }

            if (sentezleyici.State != SynthesizerState.Ready)
            {
                DurumYaz("Zaten okunuyor...", Color.DarkOrange);
                return;
            }

            try
            {
                sentezleyici.SpeakAsync(rtbMetin.Text);
                DurumYaz("Okunuyor...", Color.Green);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Okuma hatası: " + ex.Message);
                DurumYaz("Hata", Color.Red);
            }
        }

        private void BtnDuraklat_Click(object? sender, EventArgs e)
        {
            if (sentezleyici == null)
                return;

            try
            {
                if (sentezleyici.State == SynthesizerState.Speaking)
                {
                    sentezleyici.Pause();
                    btnDuraklat.Text = "Devam Et";
                    DurumYaz("Duraklatıldı", Color.DarkOrange);
                }
                else if (sentezleyici.State == SynthesizerState.Paused)
                {
                    sentezleyici.Resume();
                    btnDuraklat.Text = "Duraklat";
                    DurumYaz("Okunuyor...", Color.Green);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Duraklatma hatası: " + ex.Message);
            }
        }

        private void BtnOkumayiDurdur_Click(object? sender, EventArgs e)
        {
            if (sentezleyici == null)
                return;

            try
            {
                if (sentezleyici.State == SynthesizerState.Paused)
                    sentezleyici.Resume();

                sentezleyici.SpeakAsyncCancelAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durdurma hatası: " + ex.Message);
            }
        }

        private void Sentezleyici_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Sentezleyici_SpeakCompleted(sender, e)));
                return;
            }

            btnDuraklat.Text = "Duraklat";

            if (e.Cancelled)
                DurumYaz("Okuma durduruldu", Color.Red);
            else
                DurumYaz("Okuma tamamlandı", Color.DarkGreen);
        }

        private void BtnDinle_Click(object? sender, EventArgs e)
        {
            if (dinliyor)
                return;

            try
            {
                if (SpeechRecognitionEngine.InstalledRecognizers().Count == 0)
                {
                    MessageBox.Show("Bilgisayarda yüklü bir konuşma tanıma dili bulunamadı.\n" +
                        "Windows Ayarları > Zaman ve Dil > Konuşma bölümünden bir dil ekleyin.");
                    DurumYaz("Tanıma dili yok", Color.Red);
                    return;
                }

                RecognizerInfo? secilen = null;
                foreach (RecognizerInfo bilgi in SpeechRecognitionEngine.InstalledRecognizers())
                {
                    if (bilgi.Culture.TwoLetterISOLanguageName == "tr")
                    {
                        secilen = bilgi;
                        break;
                    }
                }

                if (secilen == null)
                    secilen = SpeechRecognitionEngine.InstalledRecognizers()[0];

                tanimaMotoru = new SpeechRecognitionEngine(secilen);
                tanimaMotoru.LoadGrammar(new DictationGrammar());
                tanimaMotoru.SetInputToDefaultAudioDevice();
                tanimaMotoru.SpeechRecognized += TanimaMotoru_SpeechRecognized;
                tanimaMotoru.RecognizeAsync(RecognizeMode.Multiple);

                dinliyor = true;
                btnDinle.Enabled = false;
                btnDinlemeyiDurdur.Enabled = true;
                DurumYaz("Dinleniyor (" + secilen.Culture.Name + ")...", Color.Green);
            }
            catch (InvalidOperationException ex)
            {
                TanimayiKapat();
                MessageBox.Show("Mikrofona erişilemedi. Mikrofonun takılı ve açık olduğundan emin olun.\n\n" + ex.Message);
                DurumYaz("Mikrofon hatası", Color.Red);
            }
            catch (Exception ex)
            {
                TanimayiKapat();
                MessageBox.Show("Konuşma tanıma başlatılamadı.\n\n" + ex.Message);
                DurumYaz("Tanıma hatası", Color.Red);
            }
        }

        private void TanimaMotoru_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => TanimaMotoru_SpeechRecognized(sender, e)));
                return;
            }

            string zaman = DateTime.Now.ToString("HH:mm:ss");
            rtbTanima.AppendText("[" + zaman + "] " + e.Result.Text + Environment.NewLine);
        }

        private void BtnDinlemeyiDurdur_Click(object? sender, EventArgs e)
        {
            TanimayiKapat();
            DurumYaz("Dinleme durduruldu", Color.Red);
        }

        private void TanimayiKapat()
        {
            dinliyor = false;

            if (tanimaMotoru != null)
            {
                try { tanimaMotoru.RecognizeAsyncCancel(); } catch (Exception) { }
                try { tanimaMotoru.Dispose(); } catch (Exception) { }
                tanimaMotoru = null;
            }

            if (!IsDisposed)
            {
                btnDinle.Enabled = true;
                btnDinlemeyiDurdur.Enabled = false;
            }
        }
    }
}