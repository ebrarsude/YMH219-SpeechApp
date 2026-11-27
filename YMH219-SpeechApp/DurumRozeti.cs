using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Etkin işlemi renkli bir rozet olarak gösterir: hazırken gri bir nokta, okuma ve dinleme sırasında
    /// hareket eden ses çubukları, duraklatıldığında duraklatma simgesi.
    /// </summary>
    public class DurumRozeti : Control
    {
        private readonly System.Windows.Forms.Timer animasyon = new System.Windows.Forms.Timer();
        private IslemDurumu durum = IslemDurumu.Hazir;
        private int adim;

        public DurumRozeti()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            animasyon.Interval = 110;
            animasyon.Tick += Animasyon_Tick;
        }

        public IslemDurumu Durum
        {
            get { return durum; }
        }

        public void DurumuGoster(IslemDurumu yeniDurum)
        {
            durum = yeniDurum;
            animasyon.Enabled = yeniDurum == IslemDurumu.Okunuyor || yeniDurum == IslemDurumu.Dinleniyor;
            Invalidate();
        }

        /// <summary>Rozetin zemin rengi.</summary>
        public static Color ZeminRengi(IslemDurumu durum)
        {
            switch (durum)
            {
                case IslemDurumu.Okunuyor: return Color.FromArgb(46, 125, 50);
                case IslemDurumu.Duraklatildi: return Color.FromArgb(249, 168, 37);
                case IslemDurumu.Dinleniyor: return Color.FromArgb(198, 40, 40);
                default: return Color.FromArgb(84, 110, 122);
            }
        }

        private static Color YaziRengi(IslemDurumu durum)
        {
            return durum == IslemDurumu.Duraklatildi ? Color.FromArgb(62, 39, 35) : Color.White;
        }

        private void Animasyon_Tick(object? sender, EventArgs e)
        {
            adim++;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle alan = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = YuvarlakDikdortgen(alan, Height / 2))
            using (SolidBrush zemin = new SolidBrush(ZeminRengi(durum)))
            {
                g.FillPath(zemin, yol);
            }

            Color yazi = YaziRengi(durum);
            int simgeX = Height / 2 - 2;
            int ortaY = Height / 2;

            using (SolidBrush simge = new SolidBrush(yazi))
            {
                if (durum == IslemDurumu.Hazir)
                {
                    g.FillEllipse(simge, simgeX + 2, ortaY - 5, 10, 10);
                }
                else if (durum == IslemDurumu.Duraklatildi)
                {
                    g.FillRectangle(simge, simgeX + 1, ortaY - 7, 4, 14);
                    g.FillRectangle(simge, simgeX + 9, ortaY - 7, 4, 14);
                }
                else
                {
                    // Dört çubuk, farklı evrelerde inip kalkarak ses dalgası izlenimi verir.
                    for (int i = 0; i < 4; i++)
                    {
                        double evre = adim * 0.55 + i * 1.3;
                        int yukseklik = 5 + (int)Math.Round((Math.Sin(evre) + 1) * 5);
                        g.FillRectangle(simge, simgeX + i * 4, ortaY - yukseklik / 2, 3, yukseklik);
                    }
                }
            }

            Rectangle yaziAlani = new Rectangle(simgeX + 20, 0, Width - simgeX - 24, Height);
            TextRenderer.DrawText(g, IslemYoneticisi.KisaAd(durum), Font, yaziAlani, yazi,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }

        private static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
        {
            int cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
            yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
            yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                animasyon.Dispose();
            base.Dispose(disposing);
        }
    }
}
