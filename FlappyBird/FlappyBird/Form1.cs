namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly Oyun oyun;
        private bool duraklatildi;

        private readonly Font skorYazisi = new Font("Segoe UI", 28, FontStyle.Bold);
        private readonly Font bilgiYazisi = new Font("Segoe UI", 10, FontStyle.Bold);
        private readonly Font mesajYazisi = new Font("Segoe UI", 13, FontStyle.Bold);
        private readonly StringFormat ortala = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;   // Çizim sýrasýnda titremeyi önler

            // Oyun alaný = formun menü altýndaki kýsmý
            oyun = new Oyun(ClientSize.Width, ClientSize.Height - menuStrip1.Height);

            // Olay baðlantýlarý
            oyunTimer.Tick += OyunTimer_Tick;
            KeyDown += Form1_KeyDown;
            MouseDown += (s, e) => { if (!duraklatildi) oyun.Zipla(); };
            Paint += Form1_Paint;
            yeniOyunMenu.Click += (s, e) => YeniOyunBaslat();
            duraklatMenu.Click += (s, e) => DuraklatDevamEt();
            cikisMenu.Click += (s, e) => Close();
            yardimMenu.Click += YardimMenu_Click;

            oyunTimer.Start();
        }

        // Oyun döngüsü: her 20 ms'de bir durumu güncelle ve yeniden çiz
        private void OyunTimer_Tick(object? sender, EventArgs e)
        {
            oyun.Guncelle();
            Invalidate();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Space:
                    if (!duraklatildi) oyun.Zipla();
                    e.SuppressKeyPress = true;
                    break;
                case Keys.Enter:
                    if (oyun.OyunBitti) YeniOyunBaslat();
                    break;
                case Keys.P:
                    DuraklatDevamEt();
                    break;
            }
        }

        private void YeniOyunBaslat()
        {
            oyun.YeniOyun();
            duraklatildi = false;
            duraklatMenu.Text = "Duraklat";
            oyunTimer.Start();
            Invalidate();
        }

        private void DuraklatDevamEt()
        {
            if (!oyun.Basladi || oyun.OyunBitti) return;

            duraklatildi = !duraklatildi;
            if (duraklatildi) oyunTimer.Stop();
            else oyunTimer.Start();

            duraklatMenu.Text = duraklatildi ? "Devam Et" : "Duraklat";
            Invalidate();
        }

        private void YardimMenu_Click(object? sender, EventArgs e)
        {
            bool calisiyordu = oyunTimer.Enabled;
            oyunTimer.Stop();
            MessageBox.Show(
                "BOÞLUK veya fare týklamasý: Zýpla\n" +
                "P: Duraklat / Devam et\n" +
                "F2: Yeni oyun\n" +
                "ENTER: Oyun bitince yeniden baþla\n\n" +
                "Borulara ve zemine çarpmadan ilerle. Her 5 puanda oyun hýzlanýr.",
                "Nasýl Oynanýr?", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (calisiyordu) oyunTimer.Start();
        }

        // Tüm çizim burada yapýlýr
        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TranslateTransform(0, menuStrip1.Height);   // Oyun alaný menünün altýndan baþlar

            // Borular
            foreach (var boru in oyun.Borular)
            {
                BoruCiz(g, boru.UstParca);
                BoruCiz(g, boru.AltParca(oyun.ZeminY));
            }

            // Zemin
            g.FillRectangle(Brushes.SaddleBrown, 0, oyun.ZeminY, oyun.Genislik, oyun.Yukseklik - oyun.ZeminY);
            g.FillRectangle(Brushes.LimeGreen, 0, oyun.ZeminY, oyun.Genislik, 8);

            // Kuþ
            KusCiz(g, oyun.Oyuncu);

            // Skor (gölgeli)
            var skorAlani = new RectangleF(0, 15, oyun.Genislik, 50);
            var golgeAlani = skorAlani;
            golgeAlani.Offset(2, 2);
            g.DrawString(oyun.Skor.ToString(), skorYazisi, Brushes.Black, golgeAlani, ortala);
            g.DrawString(oyun.Skor.ToString(), skorYazisi, Brushes.White, skorAlani, ortala);

            // Alt bilgi çubuðu
            g.DrawString($"En yüksek: {oyun.EnYuksekSkor}     Hýz: {oyun.Hiz:0.0}",
                bilgiYazisi, Brushes.White, 12, oyun.ZeminY + 22);

            // Durum mesajlarý
            if (!oyun.Basladi)
                MesajGoster(g, "Baþlamak için\nBOÞLUK tuþuna bas");
            else if (oyun.OyunBitti)
                MesajGoster(g, $"GAME OVER\n\nSkor: {oyun.Skor}\nEn yüksek: {oyun.EnYuksekSkor}\n\nYeniden: ENTER veya F2");
            else if (duraklatildi)
                MesajGoster(g, "DURAKLATILDI\n\nDevam etmek için P");
        }

        private static void BoruCiz(Graphics g, RectangleF parca)
        {
            g.FillRectangle(Brushes.ForestGreen, parca);
            g.DrawRectangle(Pens.DarkGreen, parca.X, parca.Y, parca.Width, parca.Height);
        }

        private static void KusCiz(Graphics g, Kus kus)
        {
            float x = kus.X, y = kus.Y;
            g.FillEllipse(Brushes.Gold, kus.Sinirlar);
            g.DrawEllipse(Pens.DarkOrange, kus.Sinirlar);
            g.FillEllipse(Brushes.White, x + 16, y + 5, 10, 10);   // Göz
            g.FillEllipse(Brushes.Black, x + 21, y + 8, 4, 4);     // Göz bebeði
            g.FillPolygon(Brushes.OrangeRed, new PointF[]          // Gaga
            {
                new PointF(x + 27, y + 13),
                new PointF(x + 38, y + 17),
                new PointF(x + 27, y + 21)
            });
        }

        private void MesajGoster(Graphics g, string mesaj)
        {
            var alan = new RectangleF(30, oyun.Yukseklik / 2f - 100, oyun.Genislik - 60, 200);
            using var arkaPlan = new SolidBrush(Color.FromArgb(170, Color.Black));
            g.FillRectangle(arkaPlan, alan);
            g.DrawString(mesaj, mesajYazisi, Brushes.White, alan, ortala);
        }
    }
}
