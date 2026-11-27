using System;

namespace YMH219_SpeechApp
{
    /// <summary>Konuşma tanıma motorunun yazıya döktüğü tek bir ifade.</summary>
    public sealed class TaninanIfade
    {
        public TaninanIfade(DateTime zaman, string metin, float guven)
        {
            Zaman = zaman;
            Metin = metin;
            Guven = Math.Max(0f, Math.Min(1f, guven));
        }

        public DateTime Zaman { get; }

        public string Metin { get; }

        /// <summary>Motorun sonuçtan ne kadar emin olduğu (0 ile 1 arası).</summary>
        public float Guven { get; }

        public int GuvenYuzdesi
        {
            get { return (int)Math.Round(Guven * 100, MidpointRounding.AwayFromZero); }
        }

        /// <summary>Güveni düşük sonuçlar listede soluk gösterilir.</summary>
        public bool GuvenDusuk
        {
            get { return Guven < 0.5f; }
        }

        /// <summary>Zaman damgalı kayıt dosyasındaki satır.</summary>
        public string DosyaSatiri()
        {
            return "[" + Zaman.ToString("dd.MM.yyyy HH:mm:ss") + "] " + Metin + "  (güven %" + GuvenYuzdesi + ")";
        }

        public override string ToString()
        {
            return Zaman.ToString("HH:mm:ss") + "  " + Metin;
        }
    }
}
