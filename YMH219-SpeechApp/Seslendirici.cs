using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;
using System.Threading;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Windows'un okuma motorunu (SpeechSynthesizer) saran sınıf: ses listesi, hız ve ses düzeyi ayarı,
    /// okuma, duraklatma, devam ettirme ve durdurma. Olaylarını her zaman arayüz iş parçacığında yayınlar.
    /// </summary>
    public sealed class Seslendirici : IDisposable
    {
        public const int EnDusukHiz = -10;
        public const int EnYuksekHiz = 10;

        private readonly SpeechSynthesizer sentezleyici;
        private readonly SynchronizationContext? arayuzBaglami;
        private string okunanMetin = "";
        private int toplamKelime;
        private bool okuyor;
        private bool duraklatildi;
        private bool durdurmaIstendi;
        private bool atildi;

        /// <exception cref="KonusmaServisiException">Okuma servisine veya ses çıkışına erişilemezse.</exception>
        public Seslendirici()
        {
            arayuzBaglami = SynchronizationContext.Current;

            SpeechSynthesizer? yeni = null;
            try
            {
                yeni = new SpeechSynthesizer();
                yeni.SetOutputToDefaultAudioDevice();
            }
            catch (Exception ex)
            {
                yeni?.Dispose();
                throw new KonusmaServisiException(KonusmaHatasi.OkumaServisiAcilamadi(ex), ex);
            }

            sentezleyici = yeni;
            sentezleyici.SpeakProgress += Sentezleyici_SpeakProgress;
            sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;
        }

        /// <summary>Motor bir kelimeyi okumaya başladığında oluşur.</summary>
        public event EventHandler<KelimeOkunuyorEventArgs>? KelimeOkunuyor;

        /// <summary>Okuma tamamlandığında, durdurulduğunda veya hata ile bittiğinde oluşur.</summary>
        public event EventHandler<OkumaBittiEventArgs>? OkumaBitti;

        public bool Okuyor
        {
            get { return okuyor; }
        }

        public bool Duraklatildi
        {
            get { return duraklatildi; }
        }

        public int Hiz
        {
            get { return sentezleyici.Rate; }
        }

        public int SesDuzeyi
        {
            get { return sentezleyici.Volume; }
        }

        /// <summary>Etkin okuma sesleri; Türkçe sesler listenin başındadır.</summary>
        public List<SesSecenegi> Sesler()
        {
            try
            {
                return sentezleyici.GetInstalledVoices()
                    .Where(s => s.Enabled)
                    .Select(s => SesSecenegi.Olustur(s.VoiceInfo))
                    .OrderByDescending(s => s.TurkceMi)
                    .ThenBy(s => s.Ad, StringComparer.CurrentCulture)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new KonusmaServisiException(KonusmaHatasi.OkumaServisiAcilamadi(ex), ex);
            }
        }

        public void SesSec(SesSecenegi ses)
        {
            try
            {
                sentezleyici.SelectVoice(ses.Ad);
            }
            catch (Exception ex)
            {
                throw new KonusmaServisiException(KonusmaHatasi.SesSecilemedi(ses.Ad, ex), ex);
            }
        }

        /// <summary>Okuma hızı: -10 (en yavaş) ile 10 (en hızlı) arası, 0 normal hız.</summary>
        public void HizAyarla(int hiz)
        {
            sentezleyici.Rate = Math.Max(EnDusukHiz, Math.Min(EnYuksekHiz, hiz));
        }

        /// <summary>Ses düzeyi: 0 ile 100 arası.</summary>
        public void SesDuzeyiAyarla(int duzey)
        {
            sentezleyici.Volume = Math.Max(0, Math.Min(100, duzey));
        }

        /// <summary>Metni arka planda okumaya başlar; ilerleme ve bitiş olaylarla bildirilir.</summary>
        public void Oku(string metin)
        {
            if (okuyor)
                throw new InvalidOperationException("Okuma zaten sürüyor.");
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Okunacak metin boş.", nameof(metin));

            okunanMetin = metin;
            toplamKelime = MetinAnalizi.KelimeSayisi(metin);
            durdurmaIstendi = false;
            duraklatildi = false;
            okuyor = true;

            try
            {
                sentezleyici.SpeakAsync(metin);
            }
            catch (Exception ex)
            {
                okuyor = false;
                throw new KonusmaServisiException(KonusmaHatasi.OkumaBasarisiz(ex), ex);
            }
        }

        public void Duraklat()
        {
            if (!okuyor || duraklatildi)
                return;

            sentezleyici.Pause();
            duraklatildi = true;
        }

        public void DevamEt()
        {
            if (!okuyor || !duraklatildi)
                return;

            sentezleyici.Resume();
            duraklatildi = false;
        }

        /// <summary>Okumayı keser. Bitiş, <see cref="OkumaBitti"/> olayıyla (Durduruldu) bildirilir.</summary>
        public void Durdur()
        {
            if (!okuyor)
                return;

            durdurmaIstendi = true;
            sentezleyici.SpeakAsyncCancelAll();

            // Duraklatılmış okuma iptal edildiğinde motor, devam ettirilene kadar bitiş olayını göndermez.
            if (duraklatildi)
            {
                sentezleyici.Resume();
                duraklatildi = false;
            }
        }

        private void Sentezleyici_SpeakProgress(object? sender, SpeakProgressEventArgs e)
        {
            int sira = Math.Max(1, MetinAnalizi.KelimeSirasi(okunanMetin, e.CharacterPosition));
            KelimeOkunuyorEventArgs bilgi = new KelimeOkunuyorEventArgs(e.CharacterPosition, e.CharacterCount, sira, toplamKelime);
            ArayuzdeYayinla(() =>
            {
                if (okuyor)
                    KelimeOkunuyor?.Invoke(this, bilgi);
            });
        }

        private void Sentezleyici_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            OkumaSonucu sonuc;
            string? hataMesaji = null;

            if (e.Error != null)
            {
                sonuc = OkumaSonucu.Hata;
                hataMesaji = KonusmaHatasi.OkumaBasarisiz(e.Error);
            }
            else if (e.Cancelled || durdurmaIstendi)
            {
                sonuc = OkumaSonucu.Durduruldu;
            }
            else
            {
                sonuc = OkumaSonucu.Tamamlandi;
            }

            ArayuzdeYayinla(() =>
            {
                okuyor = false;
                duraklatildi = false;
                OkumaBitti?.Invoke(this, new OkumaBittiEventArgs(sonuc, hataMesaji));
            });
        }

        /// <summary>Motor olaylarını başka bir iş parçacığından gönderse bile arayüze arayüz iş parçacığında iletir.</summary>
        private void ArayuzdeYayinla(Action islem)
        {
            if (atildi)
                return;

            if (arayuzBaglami == null || arayuzBaglami == SynchronizationContext.Current)
            {
                islem();
            }
            else
            {
                arayuzBaglami.Post(_ =>
                {
                    if (!atildi)
                        islem();
                }, null);
            }
        }

        public void Dispose()
        {
            if (atildi)
                return;

            atildi = true;
            sentezleyici.SpeakProgress -= Sentezleyici_SpeakProgress;
            sentezleyici.SpeakCompleted -= Sentezleyici_SpeakCompleted;

            try
            {
                sentezleyici.SpeakAsyncCancelAll();
                if (duraklatildi)
                    sentezleyici.Resume();
            }
            catch (Exception)
            {
                // Uygulama kapanırken motorun durdurulamaması önemli değildir; nesne yine de serbest bırakılır.
            }

            sentezleyici.Dispose();
        }
    }
}
