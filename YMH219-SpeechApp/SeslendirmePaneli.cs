using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Metinden sese (Text-to-Speech) paneli: ses, hız ve ses düzeyi seçimi, okuma, duraklatma, durdurma,
    /// temizleme ve .txt dosyasından metin açma. Okunan kelime metin içinde sarıyla işaretlenir.
    /// </summary>
    public partial class SeslendirmePaneli : UserControl
    {
        private static readonly Color VurguRengi = Color.FromArgb(255, 224, 102);

        private IslemYoneticisi? islemler;
        private Seslendirici? seslendirici;
        private int vurguBaslangic = -1;
        private int vurguUzunluk;

        public SeslendirmePaneli()
        {
            InitializeComponent();
            Disposed += SeslendirmePaneli_Disposed;
        }

        /// <summary>Durum çubuğunda gösterilecek kısa bir bilgi oluştuğunda.</summary>
        public event EventHandler<string>? BilgiVerildi;

        /// <summary>Okuma servisi kullanılabiliyor mu?</summary>
        public bool ServisHazir
        {
            get { return seslendirici != null; }
        }

        /// <summary>Paneli işlem yöneticisine bağlar ve okuma servisini açar. Form yüklenirken bir kez çağrılır.</summary>
        public void Hazirla(IslemYoneticisi yonetici)
        {
            islemler = yonetici;
            islemler.DurumDegisti += Islemler_DurumDegisti;

            try
            {
                seslendirici = new Seslendirici();
                seslendirici.KelimeOkunuyor += Seslendirici_KelimeOkunuyor;
                seslendirici.OkumaBitti += Seslendirici_OkumaBitti;
                seslendirici.HizAyarla(tbHiz.Value);
                seslendirici.SesDuzeyiAyarla(tbSesDuzeyi.Value);
                SesleriDoldur();
            }
            catch (KonusmaServisiException ex)
            {
                seslendirici?.Dispose();
                seslendirici = null;
                UyariGoster(ex.Message);
                Bildir("Okuma servisi kullanılamıyor.");
            }

            IlerlemeyiSifirla();
            DugmeleriGuncelle();
        }

        /// <summary>Başka bir panelden gelen metni okunacak metin olarak yerleştirir. Okuma sürerken metin değiştirilemez.</summary>
        public bool MetniAl(string metin)
        {
            if (islemler != null && (islemler.Durum == IslemDurumu.Okunuyor || islemler.Durum == IslemDurumu.Duraklatildi))
                return false;

            rtbMetin.Text = metin;
            rtbMetin.Select(rtbMetin.TextLength, 0);
            IlerlemeyiSifirla();
            Bildir("Yazıya dökülen metin seslendirme paneline aktarıldı.");
            return true;
        }

        private void SesleriDoldur()
        {
            List<SesSecenegi> sesler = seslendirici!.Sesler();
            if (sesler.Count == 0)
                throw new KonusmaServisiException(KonusmaHatasi.OkumaSesiYok);

            cmbSes.Items.Clear();
            foreach (SesSecenegi ses in sesler)
                cmbSes.Items.Add(ses);

            // Türkçe ses varsa listenin başındadır; ilk ses seçilince SelectedIndexChanged sesi motora uygular.
            cmbSes.SelectedIndex = 0;
        }

        private void UyariGoster(string mesaj)
        {
            lblUyari.Text = "⚠  " + mesaj;
            lblUyari.Visible = true;
            pnlAyarlar.Visible = false;
        }

        // ------------------------------------------------------------------
        //  Ayarlar
        // ------------------------------------------------------------------

        private void cmbSes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (seslendirici == null || !(cmbSes.SelectedItem is SesSecenegi ses))
                return;

            try
            {
                seslendirici.SesSec(ses);
                Bildir("Ses: " + ses.Ad);
            }
            catch (KonusmaServisiException ex)
            {
                MessageBox.Show(this, ex.Message, "Ses seçilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tbHiz_ValueChanged(object sender, EventArgs e)
        {
            lblHiz.Text = "Hız: " + HizMetni(tbHiz.Value);
            seslendirici?.HizAyarla(tbHiz.Value);
        }

        private void tbSesDuzeyi_ValueChanged(object sender, EventArgs e)
        {
            lblSesDuzeyi.Text = "Ses düzeyi: %" + tbSesDuzeyi.Value;
            seslendirici?.SesDuzeyiAyarla(tbSesDuzeyi.Value);
        }

        /// <summary>Hız çubuğunun değerini okunur bir metne çevirir (ör. "+4 (hızlı)").</summary>
        public static string HizMetni(int hiz)
        {
            if (hiz == 0)
                return "normal";
            return hiz > 0 ? "+" + hiz + " (hızlı)" : hiz + " (yavaş)";
        }

        // ------------------------------------------------------------------
        //  Okuma düğmeleri
        // ------------------------------------------------------------------

        private void btnOku_Click(object sender, EventArgs e)
        {
            if (seslendirici == null || islemler == null || !islemler.YeniIslemBaslayabilir)
                return;

            string metin = rtbMetin.Text;
            if (string.IsNullOrWhiteSpace(metin))
            {
                MessageBox.Show(this, "Okunacak bir metin yazın ya da dosyadan açın.", "Metin boş",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                rtbMetin.Focus();
                return;
            }

            VurguyuKaldir();
            try
            {
                seslendirici.Oku(metin);
            }
            catch (KonusmaServisiException ex)
            {
                MessageBox.Show(this, ex.Message, "Okuma başlatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int kelime = MetinAnalizi.KelimeSayisi(metin);
            rtbMetin.ReadOnly = true;
            pbIlerleme.Value = 0;
            lblIlerleme.Text = "Kelime 0 / " + kelime;
            islemler.Degistir(IslemDurumu.Okunuyor);
            Bildir("Okuma başladı (" + kelime + " kelime).");
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            if (seslendirici == null || islemler == null)
                return;

            if (islemler.Durum == IslemDurumu.Okunuyor)
            {
                seslendirici.Duraklat();
                islemler.Degistir(IslemDurumu.Duraklatildi);
                Bildir("Okuma duraklatıldı.");
            }
            else if (islemler.Durum == IslemDurumu.Duraklatildi)
            {
                seslendirici.DevamEt();
                islemler.Degistir(IslemDurumu.Okunuyor);
                Bildir("Okuma kaldığı yerden sürüyor.");
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            if (seslendirici == null || !seslendirici.Okuyor)
                return;

            // Bitiş, OkumaBitti olayıyla gelir; o zamana kadar düğmeye ikinci kez basılmasın.
            btnDurdur.Enabled = false;
            btnDuraklat.Enabled = false;
            seslendirici.Durdur();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            rtbMetin.Clear();
            IlerlemeyiSifirla();
            rtbMetin.Focus();
            Bildir("Metin temizlendi.");
        }

        private void btnAc_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog pencere = new OpenFileDialog())
            {
                pencere.Title = "Okunacak metni aç";
                pencere.Filter = "Metin dosyaları (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*";
                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    rtbMetin.Text = MetinDosyasi.Oku(pencere.FileName);
                    IlerlemeyiSifirla();
                    Bildir(Path.GetFileName(pencere.FileName) + " açıldı.");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Dosya açılamadı.\n\nAyrıntı: " + ex.Message, "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void rtbMetin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter && btnOku.Enabled)
            {
                e.SuppressKeyPress = true;
                btnOku.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape && btnDurdur.Enabled)
            {
                e.SuppressKeyPress = true;
                btnDurdur.PerformClick();
            }
        }

        private void rtbMetin_TextChanged(object sender, EventArgs e)
        {
            if (islemler == null || islemler.Durum == IslemDurumu.Hazir)
                IlerlemeyiSifirla();
        }

        // ------------------------------------------------------------------
        //  Okuma motorundan gelen olaylar
        // ------------------------------------------------------------------

        private void Seslendirici_KelimeOkunuyor(object? sender, KelimeOkunuyorEventArgs e)
        {
            VurguyuKaldir();

            int baslangic = Math.Min(e.Baslangic, rtbMetin.TextLength);
            int uzunluk = Math.Min(e.Uzunluk, rtbMetin.TextLength - baslangic);
            if (uzunluk > 0)
            {
                rtbMetin.Select(baslangic, uzunluk);
                rtbMetin.SelectionBackColor = VurguRengi;
                rtbMetin.ScrollToCaret();
                rtbMetin.Select(baslangic + uzunluk, 0);
                vurguBaslangic = baslangic;
                vurguUzunluk = uzunluk;
            }

            pbIlerleme.Value = e.Yuzde;
            lblIlerleme.Text = "Kelime " + e.KelimeSirasi + " / " + e.ToplamKelime;
        }

        private void Seslendirici_OkumaBitti(object? sender, OkumaBittiEventArgs e)
        {
            VurguyuKaldir();
            rtbMetin.ReadOnly = false;
            islemler?.Degistir(IslemDurumu.Hazir);

            switch (e.Sonuc)
            {
                case OkumaSonucu.Tamamlandi:
                    pbIlerleme.Value = 100;
                    lblIlerleme.Text = "Tamamlandı";
                    Bildir("Okuma tamamlandı.");
                    break;

                case OkumaSonucu.Durduruldu:
                    lblIlerleme.Text = "Durduruldu";
                    Bildir("Okuma durduruldu.");
                    break;

                default:
                    lblIlerleme.Text = "Hata";
                    Bildir("Okuma bir hata nedeniyle tamamlanamadı.");
                    MessageBox.Show(this, e.HataMesaji ?? "Bilinmeyen bir hata oluştu.", "Okuma tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }

            DugmeleriGuncelle();
        }

        // ------------------------------------------------------------------
        //  Yardımcılar
        // ------------------------------------------------------------------

        private void VurguyuKaldir()
        {
            if (vurguBaslangic < 0)
                return;

            if (vurguBaslangic + vurguUzunluk <= rtbMetin.TextLength)
            {
                rtbMetin.Select(vurguBaslangic, vurguUzunluk);
                rtbMetin.SelectionBackColor = rtbMetin.BackColor;
                rtbMetin.Select(vurguBaslangic + vurguUzunluk, 0);
            }

            vurguBaslangic = -1;
            vurguUzunluk = 0;
        }

        private void IlerlemeyiSifirla()
        {
            pbIlerleme.Value = 0;
            int kelime = MetinAnalizi.KelimeSayisi(rtbMetin.Text);
            lblIlerleme.Text = kelime == 0 ? "Metin boş" : kelime + " kelime";
        }

        private void Islemler_DurumDegisti(object? sender, EventArgs e)
        {
            DugmeleriGuncelle();
        }

        private void DugmeleriGuncelle()
        {
            IslemDurumu durum = islemler == null ? IslemDurumu.Hazir : islemler.Durum;
            bool servis = seslendirici != null;
            bool okumaSuruyor = durum == IslemDurumu.Okunuyor || durum == IslemDurumu.Duraklatildi;

            btnOku.Enabled = servis && durum == IslemDurumu.Hazir;
            btnDuraklat.Enabled = servis && okumaSuruyor;
            btnDuraklat.Text = durum == IslemDurumu.Duraklatildi ? "▶  Devam Et" : "❚❚  Duraklat";
            btnDurdur.Enabled = servis && okumaSuruyor;
            btnTemizle.Enabled = !okumaSuruyor;
            btnAc.Enabled = !okumaSuruyor;
            cmbSes.Enabled = servis && !okumaSuruyor;
            tbHiz.Enabled = servis && !okumaSuruyor;
            tbSesDuzeyi.Enabled = servis && !okumaSuruyor;

            if (durum == IslemDurumu.Dinleniyor)
                lblIpucu.Text = "Mikrofon dinlenirken okuma başlatılamaz; önce dinlemeyi durdurun.";
            else if (okumaSuruyor)
                lblIpucu.Text = "Ses, hız ve ses düzeyi okuma bitince değiştirilebilir.";
            else
                lblIpucu.Text = "Kısayollar: Ctrl+Enter okumaya başlar, Esc okumayı durdurur.";
        }

        private void Bildir(string mesaj)
        {
            BilgiVerildi?.Invoke(this, mesaj);
        }

        private void SeslendirmePaneli_Disposed(object? sender, EventArgs e)
        {
            seslendirici?.Dispose();
            seslendirici = null;
        }
    }
}
