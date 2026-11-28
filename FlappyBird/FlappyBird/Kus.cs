namespace FlappyBird
{
    // Oyuncunun kontrol ettiği kuş
    public class Kus
    {
        public float X { get; }
        public float Y { get; private set; }
        public float DikeyHiz { get; private set; }
        public const int Boyut = 30;

        private const float YerCekimi = 0.6f;
        private const float ZiplamaGucu = -9f;
        private const float MaksDusmeHizi = 12f;

        public Kus(float x, float y)
        {
            X = x;
            Y = y;
        }

        // Boşluk tuşuna basınca yukarı doğru hız verir
        public void Zipla() => DikeyHiz = ZiplamaGucu;

        // Her karede yer çekimini uygular
        public void Guncelle()
        {
            DikeyHiz = Math.Min(DikeyHiz + YerCekimi, MaksDusmeHizi);
            Y += DikeyHiz;

            // Ekranın üstünden çıkmasın
            if (Y < 0)
            {
                Y = 0;
                DikeyHiz = 0;
            }
        }

        // Çarpışma kontrolü için kuşun kapladığı alan
        public RectangleF Sinirlar => new RectangleF(X, Y, Boyut, Boyut);
    }
}
