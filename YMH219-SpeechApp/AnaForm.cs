using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Ana pencere. Soldaki menüden "Metni Seslendir" ve "Sesi Yazıya Dök" panelleri arasında geçilir;
    /// etkin işlem menünün altındaki rozette, son olay ise durum çubuğunda gösterilir.
    /// </summary>
    public partial class AnaForm : Form
    {
        private static readonly Color MenuZemini = Color.FromArgb(30, 42, 56);
        private static readonly Color SeciliMenuZemini = Color.FromArgb(43, 58, 76);
        private static readonly Color MenuYazisi = Color.FromArgb(207, 216, 220);

        private readonly IslemYoneticisi islemler = new IslemYoneticisi();
        private readonly Font menuYazisiNormal;
        private readonly Font menuYazisiKalin;

        public AnaForm()
        {
            InitializeComponent();

            menuYazisiNormal = btnMenuSeslendir.Font;
            menuYazisiKalin = new Font(menuYazisiNormal, FontStyle.Bold);
            Disposed += (s, e) => menuYazisiKalin.Dispose();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            islemler.DurumDegisti += Islemler_DurumDegisti;
            seslendirmePaneli.BilgiVerildi += Panel_BilgiVerildi;
            yaziyaDokmePaneli.BilgiVerildi += Panel_BilgiVerildi;
            yaziyaDokmePaneli.SeslendirmeyeAktarIstendi += YaziyaDokmePaneli_SeslendirmeyeAktarIstendi;

            seslendirmePaneli.Hazirla(islemler);
            yaziyaDokmePaneli.Hazirla(islemler);

            PaneliGoster(seslendirmePaneli);
            DurumuGoster();
        }

        private void btnMenuSeslendir_Click(object sender, EventArgs e)
        {
            PaneliGoster(seslendirmePaneli);
        }

        private void btnMenuYaziya_Click(object sender, EventArgs e)
        {
            PaneliGoster(yaziyaDokmePaneli);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.D1))
            {
                PaneliGoster(seslendirmePaneli);
                return true;
            }
            if (keyData == (Keys.Control | Keys.D2))
            {
                PaneliGoster(yaziyaDokmePaneli);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>İstenen paneli gösterir ve menüde ilgili düğmeyi seçili gösterir.</summary>
        private void PaneliGoster(UserControl panel)
        {
            bool seslendirme = panel == seslendirmePaneli;
            seslendirmePaneli.Visible = seslendirme;
            yaziyaDokmePaneli.Visible = !seslendirme;

            Button secili = seslendirme ? btnMenuSeslendir : btnMenuYaziya;
            Button diger = seslendirme ? btnMenuYaziya : btnMenuSeslendir;

            secili.BackColor = SeciliMenuZemini;
            secili.ForeColor = Color.White;
            secili.Font = menuYazisiKalin;
            diger.BackColor = MenuZemini;
            diger.ForeColor = MenuYazisi;
            diger.Font = menuYazisiNormal;

            pnlSecimCubugu.Top = secili.Top;
            pnlSecimCubugu.BringToFront();
        }

        private void Islemler_DurumDegisti(object? sender, EventArgs e)
        {
            DurumuGoster();
        }

        private void DurumuGoster()
        {
            durumRozeti.DurumuGoster(islemler.Durum);
            lblDurumAciklama.Text = IslemYoneticisi.Aciklama(islemler.Durum);
            Text = islemler.Durum == IslemDurumu.Hazir
                ? "Ses Stüdyosu - YMH219"
                : "Ses Stüdyosu - YMH219 · " + IslemYoneticisi.KisaAd(islemler.Durum);
        }

        private void Panel_BilgiVerildi(object? sender, string mesaj)
        {
            lblDurumCubugu.Text = DateTime.Now.ToString("HH:mm:ss") + "   " + mesaj;
        }

        private void YaziyaDokmePaneli_SeslendirmeyeAktarIstendi(object? sender, string metin)
        {
            if (!seslendirmePaneli.MetniAl(metin))
            {
                MessageBox.Show(this, "Okuma sürerken metin aktarılamaz. Önce okumayı durdurun.", "Aktarılamadı",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PaneliGoster(seslendirmePaneli);
        }
    }
}
