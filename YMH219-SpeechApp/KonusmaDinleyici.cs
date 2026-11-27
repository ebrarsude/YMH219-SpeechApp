using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Recognition;
using System.Threading;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Windows'un konuşma tanıma motorunu (SpeechRecognitionEngine) saran sınıf. Varsayılan mikrofonu serbest
    /// konuşma (dikte) modunda dinler; tanınan ifadeleri, geçici tahminleri ve mikrofon düzeyini olaylarla
    /// arayüz iş parçacığında bildirir.
    /// </summary>
    public sealed class KonusmaDinleyici : IDisposable
    {
        private readonly SynchronizationContext? arayuzBaglami;
        private SpeechRecognitionEngine? motor;
        private bool durdurmaIstendi;
        private bool atildi;

        public KonusmaDinleyici()
        {
            arayuzBaglami = SynchronizationContext.Current;
        }

        /// <summary>Bir ifade tanındığında oluşur.</summary>
        public event EventHandler<TaninanIfade>? IfadeTanindi;

        /// <summary>Konuşma sürerken motorun o anki tahmini (henüz kesinleşmemiş metin).</summary>
        public event EventHandler<string>? TahminDegisti;

        /// <summary>Konuşma algılandı ama anlaşılamadı.</summary>
        public event EventHandler? IfadeAnlasilamadi;

        /// <summary>Mikrofon ses düzeyi (0–100).</summary>
        public event EventHandler<int>? SesDuzeyiDegisti;

        /// <summary>Dinleme, kullanıcı durdurduğu için ya da bir hata yüzünden bittiğinde oluşur.</summary>
        public event EventHandler<DinlemeBittiEventArgs>? DinlemeBitti;

        public bool Dinliyor
        {
            get { return motor != null; }
        }

        /// <summary>Windows'ta yüklü tanıma motorları. Liste boşsa bu bilgisayarda tanıma yapılamaz.</summary>
        /// <exception cref="KonusmaServisiException">Tanıma servisine erişilemezse.</exception>
        public static List<TanimaDiliSecenegi> TanimaDilleri()
        {
            try
            {
                return SpeechRecognitionEngine.InstalledRecognizers()
                    .Select(TanimaDiliSecenegi.Olustur)
                    .OrderByDescending(d => d.TurkceMi)
                    .ThenBy(d => d.Kultur.Name, StringComparer.Ordinal)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new KonusmaServisiException(KonusmaHatasi.TanimaServisiAcilamadi(ex), ex);
            }
        }

        /// <summary>Seçilen dildeki motorla varsayılan mikrofonu dinlemeye başlar.</summary>
        /// <exception cref="KonusmaServisiException">Motor açılamazsa veya mikrofon kullanılamazsa.</exception>
        public void Baslat(TanimaDiliSecenegi dil)
        {
            if (motor != null)
                throw new InvalidOperationException("Dinleme zaten sürüyor.");

            SpeechRecognitionEngine yeni;
            try
            {
                yeni = new SpeechRecognitionEngine(dil.Kimlik);
            }
            catch (Exception ex)
            {
                throw new KonusmaServisiException(KonusmaHatasi.TanimaMotoruAcilamadi(dil, ex), ex);
            }

            try
            {
                yeni.LoadGrammar(new DictationGrammar());
            }
            catch (Exception ex)
            {
                yeni.Dispose();
                throw new KonusmaServisiException(KonusmaHatasi.TanimaMotoruAcilamadi(dil, ex), ex);
            }

            try
            {
                yeni.SetInputToDefaultAudioDevice();
            }
            catch (Exception ex)
            {
                yeni.Dispose();
                throw new KonusmaServisiException(KonusmaHatasi.MikrofonKullanilamiyor(ex), ex);
            }

            yeni.SpeechRecognized += Motor_SpeechRecognized;
            yeni.SpeechHypothesized += Motor_SpeechHypothesized;
            yeni.SpeechRecognitionRejected += Motor_SpeechRecognitionRejected;
            yeni.AudioLevelUpdated += Motor_AudioLevelUpdated;
            yeni.RecognizeCompleted += Motor_RecognizeCompleted;

            motor = yeni;
            durdurmaIstendi = false;

            try
            {
                yeni.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch (Exception ex)
            {
                MotoruBirak();
                throw new KonusmaServisiException(KonusmaHatasi.MikrofonKullanilamiyor(ex), ex);
            }
        }

        /// <summary>
        /// Dinlemeyi hemen keser; o sırada söylenmekte olan cümle yazıya dökülmeyebilir.
        /// Bitiş, <see cref="DinlemeBitti"/> olayıyla bildirilir.
        /// </summary>
        public void Durdur()
        {
            if (motor == null || durdurmaIstendi)
                return;

            durdurmaIstendi = true;
            motor.RecognizeAsyncCancel();
        }

        private void Motor_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            string metin = e.Result.Text.Trim();
            if (metin.Length == 0)
                return;

            TaninanIfade ifade = new TaninanIfade(DateTime.Now, metin, e.Result.Confidence);
            ArayuzdeYayinla(() => IfadeTanindi?.Invoke(this, ifade));
        }

        private void Motor_SpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
        {
            string tahmin = e.Result.Text;
            ArayuzdeYayinla(() => TahminDegisti?.Invoke(this, tahmin));
        }

        private void Motor_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
        {
            ArayuzdeYayinla(() => IfadeAnlasilamadi?.Invoke(this, EventArgs.Empty));
        }

        private void Motor_AudioLevelUpdated(object? sender, AudioLevelUpdatedEventArgs e)
        {
            int duzey = e.AudioLevel;
            ArayuzdeYayinla(() => SesDuzeyiDegisti?.Invoke(this, duzey));
        }

        private void Motor_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
        {
            string? hataMesaji = null;
            if (e.Error != null)
                hataMesaji = KonusmaHatasi.DinlemeKesildi(e.Error);
            else if (!durdurmaIstendi && e.InputStreamEnded)
                hataMesaji = KonusmaHatasi.DinlemeKesildi(new InvalidOperationException("Mikrofondan ses gelmiyor."));

            bool kullaniciDurdurdu = durdurmaIstendi && hataMesaji == null;

            // Motor kendi olayının içinden değil, olay bittikten sonra serbest bırakılır.
            Sirala(() =>
            {
                MotoruBirak();
                DinlemeBitti?.Invoke(this, new DinlemeBittiEventArgs(kullaniciDurdurdu, hataMesaji));
            });
        }

        private void MotoruBirak()
        {
            SpeechRecognitionEngine? eski = motor;
            if (eski == null)
                return;

            motor = null;
            eski.SpeechRecognized -= Motor_SpeechRecognized;
            eski.SpeechHypothesized -= Motor_SpeechHypothesized;
            eski.SpeechRecognitionRejected -= Motor_SpeechRecognitionRejected;
            eski.AudioLevelUpdated -= Motor_AudioLevelUpdated;
            eski.RecognizeCompleted -= Motor_RecognizeCompleted;
            eski.Dispose();
        }

        private void ArayuzdeYayinla(Action islem)
        {
            if (atildi)
                return;

            if (arayuzBaglami == null || arayuzBaglami == SynchronizationContext.Current)
                islem();
            else
                Sirala(islem);
        }

        /// <summary>İşlemi arayüz kuyruğunun sonuna ekler (arayüz bağlamı yoksa hemen çalıştırır).</summary>
        private void Sirala(Action islem)
        {
            if (arayuzBaglami == null)
            {
                if (!atildi)
                    islem();
                return;
            }

            arayuzBaglami.Post(_ =>
            {
                if (!atildi)
                    islem();
            }, null);
        }

        public void Dispose()
        {
            if (atildi)
                return;

            atildi = true;
            if (motor != null)
            {
                try
                {
                    motor.RecognizeAsyncCancel();
                }
                catch (Exception)
                {
                    // Uygulama kapanırken dinlemenin kesilememesi önemli değildir; motor yine de serbest bırakılır.
                }
                MotoruBirak();
            }
        }
    }
}
