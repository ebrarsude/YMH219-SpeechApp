using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Sesten metne (Speech-to-Text) paneli: tanıma dili seçimi, dinlemeyi başlatma/durdurma, mikrofon düzeyi,
    /// yazıya dökülen metin, zaman damgalı tanıma kayıtları ve .txt dosyasına kaydetme.
    /// </summary>
    public partial class YaziyaDokmePaneli : UserControl
    {
        private readonly List<TaninanIfade> ifadeler = new List<TaninanIfade>();
        private IslemYoneticisi? islemler;
        private KonusmaDinleyici? dinleyici;
        private bool durduruluyor;

        public YaziyaDokmePaneli()
        {
            InitializeComponent();
            Disposed += YaziyaDokmePaneli_Disposed;
        }

        /// <summary>Durum çubuğunda gösterilecek kısa bir bilgi oluştuğunda.</summary>
        public event EventHandler<string>? BilgiVerildi;

        /// <summary>Kullanıcı yazıya dökülen metni seslendirme paneline göndermek istediğinde.</summary>
        public event EventHandler<string>? SeslendirmeyeAktarIstendi;

        /// <summary>Tanıma servisi ve en az bir tanıma dili kullanılabiliyor mu?</summary>
        public bool ServisHazir
        {
            get { return dinleyici != null; }
        }

        /// <summary>Bu oturumda tanınan ifadeler.</summary>
        public IReadOnlyList<TaninanIfade> Ifadeler
        {
            get { return ifadeler; }
        }

        /// <summary>Paneli işlem yöneticisine bağlar ve yüklü tanıma dillerini listeler. Form yüklenirken bir kez çağrılır.</summary>
        public void Hazirla(IslemYoneticisi yonetici)
        {
            islemler = yonetici;
            islemler.DurumDegisti += Islemler_DurumDegisti;

            try
            {
                List<TanimaDiliSecenegi> diller = KonusmaDinleyici.TanimaDilleri();
                if (diller.Count == 0)
                {
                    UyariGoster(KonusmaHatasi.TanimaDiliYok);
                    Bildir("Konuşma tanıma motoru bulunamadı.");
                }
                else
                {
                    foreach (TanimaDiliSecenegi dil in diller)
                        cmbDil.Items.Add(dil);

                    dinleyici = new KonusmaDinleyici();
                    dinleyici.IfadeTanindi += Dinleyici_IfadeTanindi;
                    dinleyici.TahminDegisti += Dinleyici_TahminDegisti;
                    dinleyici.IfadeAnlasilamadi += Dinleyici_IfadeAnlasilamadi;
                    dinleyici.SesDuzeyiDegisti += Dinleyici_SesDuzeyiDegisti;
                    dinleyici.DinlemeBitti += Dinleyici_DinlemeBitti;
                    cmbDil.SelectedIndex = 0;
                }
            }
            catch (KonusmaServisiException ex)
            {
                UyariGoster(ex.Message);
                Bildir("Konuşma tanıma servisi kullanılamıyor.");
            }

            DugmeleriGuncelle();
        }

        private void UyariGoster(string mesaj)
        {
            lblUyari.Text = "⚠  " + mesaj;
            lblUyari.Visible = true;
            pnlKontrol.Visible = false;
            lblDilNotu.Text = "";
        }

        private TanimaDiliSecenegi? SeciliDil
        {
            get { return cmbDil.SelectedItem as TanimaDiliSecenegi; }
        }

        // ------------------------------------------------------------------
        //  Düğmeler
        // ------------------------------------------------------------------

        private void cmbDil_SelectedIndexChanged(object sender, EventArgs e)
        {
            TanimaDiliSecenegi? dil = SeciliDil;
            if (dil == null)
                lblDilNotu.Text = "";
            else if (dil.TurkceMi)
                lblDilNotu.Text = "Seçili motor Türkçe konuşmayı yazıya döker.";
            else
                lblDilNotu.Text = "Konuşmanızı " + dil.Kultur.NativeName + " dilinde yapın. " +
                                  "Windows'un masaüstü konuşma tanıma motoru Türkçeyi desteklemez.";

            DugmeleriGuncelle();
        }

        private void btnDinle_Click(object sender, EventArgs e)
        {
            TanimaDiliSecenegi? dil = SeciliDil;
            if (dinleyici == null || islemler == null || dil == null || !islemler.YeniIslemBaslayabilir)
                return;

            try
            {
                dinleyici.Baslat(dil);
            }
            catch (KonusmaServisiException ex)
            {
                Bildir("Dinleme başlatılamadı.");
                MessageBox.Show(this, ex.Message, "Dinleme başlatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            durduruluyor = false;
            lblTahmin.Text = "Algılanan: —";
            islemler.Degistir(IslemDurumu.Dinleniyor);
            Bildir("Mikrofon dinleniyor (" + dil.Kultur.NativeName + ").");
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            if (dinleyici == null || !dinleyici.Dinliyor)
                return;

            // Bitiş, DinlemeBitti olayıyla gelir; o zamana kadar düğmeye ikinci kez basılmasın.
            durduruluyor = true;
            DugmeleriGuncelle();
            Bildir("Dinleme durduruluyor…");
            dinleyici.Durdur();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            bool zamanDamgali = chkZamanDamgasi.Checked;
            if (zamanDamgali ? ifadeler.Count == 0 : string.IsNullOrWhiteSpace(rtbYazi.Text))
            {
                MessageBox.Show(this,
                    zamanDamgali ? "Henüz tanınan bir ifade yok." : "Kaydedilecek metin yok.",
                    "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Title = zamanDamgali ? "Tanıma kayıtlarını kaydet" : "Yazıya dökülen metni kaydet";
                pencere.Filter = "Metin dosyası (*.txt)|*.txt";
                pencere.FileName = MetinDosyasi.DosyaAdiOner(zamanDamgali ? "tanima_kaydi" : "yazi", DateTime.Now);
                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;

                string icerik = zamanDamgali
                    ? MetinDosyasi.ZamanDamgaliMetin(ifadeler, SeciliDil?.ToString() ?? "-", DateTime.Now)
                    : rtbYazi.Text;

                try
                {
                    MetinDosyasi.Kaydet(pencere.FileName, icerik);
                    Bildir(Path.GetFileName(pencere.FileName) + " kaydedildi.");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Dosya kaydedilemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show(this, "Yazıya dökülen metin ve tanıma kayıtları silinsin mi?",
                "Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;

            ifadeler.Clear();
            lvKayitlar.Items.Clear();
            rtbYazi.Clear();
            Bildir("Metin ve kayıtlar temizlendi.");
        }

        private void btnAktar_Click(object sender, EventArgs e)
        {
            string metin = rtbYazi.Text.Trim();
            if (metin.Length > 0)
                SeslendirmeyeAktarIstendi?.Invoke(this, metin);
        }

        private void rtbYazi_TextChanged(object sender, EventArgs e)
        {
            DugmeleriGuncelle();
        }

        private void lvKayitlar_Resize(object sender, EventArgs e)
        {
            // "Tanınan ifade" sütunu, saat ve güven sütunlarından kalan genişliğin tamamını kullanır.
            int kalan = lvKayitlar.ClientSize.Width - chSaat.Width - chGuven.Width - 4;
            chIfade.Width = Math.Max(120, kalan);
        }

        // ------------------------------------------------------------------
        //  Tanıma motorundan gelen olaylar
        // ------------------------------------------------------------------

        private void Dinleyici_IfadeTanindi(object? sender, TaninanIfade ifade)
        {
            ifadeler.Add(ifade);

            string ayirici = rtbYazi.TextLength == 0 || char.IsWhiteSpace(rtbYazi.Text[rtbYazi.TextLength - 1]) ? "" : " ";
            rtbYazi.AppendText(ayirici + ifade.Metin);
            rtbYazi.ScrollToCaret();

            ListViewItem satir = new ListViewItem(ifade.Zaman.ToString("HH:mm:ss"));
            satir.SubItems.Add(ifade.Metin);
            satir.SubItems.Add("%" + ifade.GuvenYuzdesi);
            if (ifade.GuvenDusuk)
                satir.ForeColor = Color.Gray;
            lvKayitlar.Items.Add(satir);
            satir.EnsureVisible();

            lblTahmin.Text = "Algılanan: —";
            Bildir("Tanındı: \"" + ifade.Metin + "\" (güven %" + ifade.GuvenYuzdesi + ")");
        }

        private void Dinleyici_TahminDegisti(object? sender, string tahmin)
        {
            lblTahmin.Text = "Algılanan: " + tahmin + " …";
        }

        private void Dinleyici_IfadeAnlasilamadi(object? sender, EventArgs e)
        {
            lblTahmin.Text = "Algılanan: (anlaşılamadı, tekrar deneyin)";
            Bildir("Konuşma algılandı ama anlaşılamadı.");
        }

        private void Dinleyici_SesDuzeyiDegisti(object? sender, int duzey)
        {
            sesDuzeyiGostergesi.DuzeyiGoster(duzey);
        }

        private void Dinleyici_DinlemeBitti(object? sender, DinlemeBittiEventArgs e)
        {
            durduruluyor = false;
            sesDuzeyiGostergesi.Sifirla();
            lblTahmin.Text = "Algılanan: —";
            islemler?.Degistir(IslemDurumu.Hazir);
            DugmeleriGuncelle();

            if (e.HataMesaji != null)
            {
                Bildir("Dinleme bir hata nedeniyle durdu.");
                MessageBox.Show(this, e.HataMesaji, "Dinleme durdu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Bildir("Dinleme durduruldu. Bu oturumda " + ifadeler.Count + " ifade tanındı.");
            }
        }

        // ------------------------------------------------------------------
        //  Yardımcılar
        // ------------------------------------------------------------------

        private void Islemler_DurumDegisti(object? sender, EventArgs e)
        {
            DugmeleriGuncelle();
        }

        private void DugmeleriGuncelle()
        {
            IslemDurumu durum = islemler == null ? IslemDurumu.Hazir : islemler.Durum;
            bool servis = dinleyici != null;
            bool dinliyor = durum == IslemDurumu.Dinleniyor;
            bool metinVar = rtbYazi.TextLength > 0;

            btnDinle.Enabled = servis && durum == IslemDurumu.Hazir && SeciliDil != null;
            btnDurdur.Enabled = servis && dinliyor && !durduruluyor;
            cmbDil.Enabled = servis && !dinliyor;
            btnKaydet.Enabled = metinVar || ifadeler.Count > 0;
            btnTemizle.Enabled = !dinliyor && (metinVar || ifadeler.Count > 0);
            btnAktar.Enabled = !dinliyor && metinVar;

            if (durum == IslemDurumu.Okunuyor || durum == IslemDurumu.Duraklatildi)
                lblIpucu.Text = "Metin okunurken dinleme başlatılamaz; önce okumayı durdurun.";
            else if (dinliyor)
                lblIpucu.Text = "Kısa cümlelerle, net konuşun. Durdur'a bastığınız anda söylenen cümle yazıya dökülmeyebilir.";
            else
                lblIpucu.Text = "Metni düzeltebilir, kaydedebilir ya da seslendirme paneline aktarıp okutabilirsiniz.";
        }

        private void Bildir(string mesaj)
        {
            BilgiVerildi?.Invoke(this, mesaj);
        }

        private void YaziyaDokmePaneli_Disposed(object? sender, EventArgs e)
        {
            dinleyici?.Dispose();
            dinleyici = null;
        }
    }
}
