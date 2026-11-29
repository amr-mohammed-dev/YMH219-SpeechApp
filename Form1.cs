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

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            DurumYaz("Hazır");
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

        private void DurumYaz(string metin)
        {
            lblDurum.Text = "Durum: " + metin;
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

            btnOku.Click += (s, e) => DurumYaz("Okuma sonraki adımda eklenecek");
            btnDuraklat.Click += (s, e) => DurumYaz("Duraklatma sonraki adımda eklenecek");
            btnOkumayiDurdur.Click += (s, e) => DurumYaz("Durdurma sonraki adımda eklenecek");
            btnMetinTemizle.Click += (s, e) => rtbMetin.Clear();

            btnDinle.Click += (s, e) => DurumYaz("Dinleme sonraki adımda eklenecek");
            btnDinlemeyiDurdur.Click += (s, e) => DurumYaz("Dinlemeyi durdurma sonraki adımda eklenecek");
            btnTanimaTemizle.Click += (s, e) => rtbTanima.Clear();
        }
    }
}