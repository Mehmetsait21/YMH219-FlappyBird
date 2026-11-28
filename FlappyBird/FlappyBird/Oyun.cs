namespace FlappyBird
{
    // Oyunun tüm durumunu (skor, hız, kuş, borular) yöneten sınıf
    public class Oyun
    {
        public int Genislik { get; }
        public int Yukseklik { get; }
        public float ZeminY => Yukseklik - 60;

        public Kus Oyuncu { get; private set; }
        public List<Boru> Borular { get; } = new List<Boru>();

        public int Skor { get; private set; }
        public int EnYuksekSkor { get; private set; }
        public float Hiz { get; private set; }
        public bool Basladi { get; private set; }
        public bool OyunBitti { get; private set; }

        private const float BaslangicHizi = 4f;
        private const int BoruAraligi = 220;   // İki boru arasındaki yatay mesafe
        private readonly Random rastgele = new Random();
        private readonly string skorDosyasi = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "FlappyBird", "enyuksekskor.txt");

        public Oyun(int genislik, int yukseklik)
        {
            Genislik = genislik;
            Yukseklik = yukseklik;
            Oyuncu = new Kus(80, yukseklik / 2f);
            EnYuksekSkoruYukle();
            YeniOyun();
        }

        // Oyunu başlangıç durumuna getirir
        public void YeniOyun()
        {
            Oyuncu = new Kus(80, Yukseklik / 2f);
            Borular.Clear();
            for (int i = 0; i < 3; i++)
                Borular.Add(new Boru(Genislik + i * BoruAraligi, RastgeleBoslukY()));

            Skor = 0;
            Hiz = BaslangicHizi;
            Basladi = false;
            OyunBitti = false;
        }

        // İlk basışta oyunu başlatır, sonra kuşu zıplatır
        public void Zipla()
        {
            if (OyunBitti) return;
            Basladi = true;
            Oyuncu.Zipla();
        }

        // Oyun döngüsünün bir adımı: Timer her tetiklendiğinde çağrılır
        public void Guncelle()
        {
            if (!Basladi || OyunBitti) return;

            Oyuncu.Guncelle();

            foreach (var boru in Borular)
            {
                boru.Kaydir(Hiz);

                // Ekrandan çıkan boruyu en sağdaki borunun arkasına taşı
                if (boru.EkranDisinda)
                {
                    float enSagX = Borular.Max(b => b.X);
                    boru.YenidenKonumlandir(enSagX + BoruAraligi, RastgeleBoslukY());
                }

                // Kuş borunun sağ kenarını geçince skor artar
                if (!boru.Gecildi && boru.X + Boru.Genislik < Oyuncu.X)
                {
                    boru.Gecildi = true;
                    Skor++;
                    if (Skor % 5 == 0) Hiz += 0.5f;   // Her 5 puanda oyun hızlanır
                }

                // Boruya çarpma kontrolü
                if (Oyuncu.Sinirlar.IntersectsWith(boru.UstParca) ||
                    Oyuncu.Sinirlar.IntersectsWith(boru.AltParca(ZeminY)))
                {
                    OyunuBitir();
                    return;
                }
            }

            // Zemine çarpma kontrolü
            if (Oyuncu.Y + Kus.Boyut >= ZeminY)
                OyunuBitir();
        }

        private void OyunuBitir()
        {
            OyunBitti = true;
            if (Skor > EnYuksekSkor)
            {
                EnYuksekSkor = Skor;
                EnYuksekSkoruKaydet();
            }
        }

        private float RastgeleBoslukY() =>
            rastgele.Next(60, (int)ZeminY - Boru.BoslukYuksekligi - 60);

        private void EnYuksekSkoruYukle()
        {
            try
            {
                if (File.Exists(skorDosyasi) &&
                    int.TryParse(File.ReadAllText(skorDosyasi), out int skor))
                    EnYuksekSkor = skor;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                EnYuksekSkor = 0;   // Dosya okunamazsa sıfırdan başla
            }
        }

        private void EnYuksekSkoruKaydet()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(skorDosyasi)!);
                File.WriteAllText(skorDosyasi, EnYuksekSkor.ToString());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Skor kaydedilemezse oyun yine de devam eder
            }
        }
    }
}
