namespace FlappyBird
{
    // Ortasında geçiş boşluğu olan üst-alt boru çifti (engel)
    public class Boru
    {
        public const int Genislik = 60;
        public const int BoslukYuksekligi = 150;

        public float X { get; private set; }
        public float BoslukY { get; private set; }   // Boşluğun üst kenarı
        public bool Gecildi { get; set; }            // Skor bir kez artsın diye

        public Boru(float x, float boslukY)
        {
            X = x;
            BoslukY = boslukY;
        }

        // Boruyu sola kaydırır
        public void Kaydir(float hiz) => X -= hiz;

        public bool EkranDisinda => X + Genislik < 0;

        // Ekrandan çıkan boruyu sağa geri taşır
        public void YenidenKonumlandir(float yeniX, float yeniBoslukY)
        {
            X = yeniX;
            BoslukY = yeniBoslukY;
            Gecildi = false;
        }

        public RectangleF UstParca => new RectangleF(X, 0, Genislik, BoslukY);

        public RectangleF AltParca(float zeminY)
        {
            float ustKenar = BoslukY + BoslukYuksekligi;
            return new RectangleF(X, ustKenar, Genislik, zeminY - ustKenar);
        }
    }
}