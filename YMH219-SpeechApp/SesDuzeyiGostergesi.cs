using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Mikrofon ses düzeyini bölmeli bir çubukla gösterir (yeşil → sarı → kırmızı).
    /// Düzey düşerken çubuk yavaşça iner, böylece gösterge titremez.
    /// </summary>
    public class SesDuzeyiGostergesi : Control
    {
        private const int BolmeSayisi = 24;
        private const int DususAdimi = 6;
        private int gosterilenDuzey;

        public SesDuzeyiGostergesi()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>Ekranda gösterilen düzey (0–100).</summary>
        public int GosterilenDuzey
        {
            get { return gosterilenDuzey; }
        }

        /// <summary>Yeni ölçülen düzeyi (0–100) gösterir.</summary>
        public void DuzeyiGoster(int duzey)
        {
            int yeni = Math.Max(0, Math.Min(100, duzey));
            gosterilenDuzey = Math.Max(yeni, gosterilenDuzey - DususAdimi);
            Invalidate();
        }

        public void Sifirla()
        {
            gosterilenDuzey = 0;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            const int bosluk = 2;
            float bolmeGenisligi = (Width - bosluk * (BolmeSayisi - 1)) / (float)BolmeSayisi;
            int yanan = (int)Math.Round(gosterilenDuzey * BolmeSayisi / 100.0);

            for (int i = 0; i < BolmeSayisi; i++)
            {
                float x = i * (bolmeGenisligi + bosluk);
                Color renk = i < yanan ? BolmeRengi(i) : Color.FromArgb(224, 228, 232);
                using (SolidBrush firca = new SolidBrush(renk))
                {
                    g.FillRectangle(firca, x, 0, bolmeGenisligi, Height);
                }
            }
        }

        private static Color BolmeRengi(int sira)
        {
            if (sira < BolmeSayisi * 0.6)
                return Color.FromArgb(67, 160, 71);
            if (sira < BolmeSayisi * 0.85)
                return Color.FromArgb(253, 216, 53);
            return Color.FromArgb(229, 57, 53);
        }
    }
}
