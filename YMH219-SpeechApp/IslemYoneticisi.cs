using System;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Etkin işlemi tek bir yerde tutar ve değiştiğinde arayüze bildirir.
    /// Okuma ile dinleme aynı anda yürütülmez: hoparlörden çıkan ses mikrofona girerse tanıma sonucu bozulur.
    /// </summary>
    public sealed class IslemYoneticisi
    {
        private IslemDurumu durum = IslemDurumu.Hazir;

        /// <summary>Etkin işlem değiştiğinde oluşur.</summary>
        public event EventHandler? DurumDegisti;

        public IslemDurumu Durum
        {
            get { return durum; }
        }

        /// <summary>Yeni bir okuma veya dinleme başlatılabilir mi?</summary>
        public bool YeniIslemBaslayabilir
        {
            get { return durum == IslemDurumu.Hazir; }
        }

        public void Degistir(IslemDurumu yeniDurum)
        {
            if (yeniDurum == durum)
                return;

            durum = yeniDurum;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Durum göstergesinde yazan kısa ad.</summary>
        public static string KisaAd(IslemDurumu durum)
        {
            switch (durum)
            {
                case IslemDurumu.Okunuyor: return "OKUNUYOR";
                case IslemDurumu.Duraklatildi: return "DURAKLATILDI";
                case IslemDurumu.Dinleniyor: return "DİNLENİYOR";
                default: return "HAZIR";
            }
        }

        /// <summary>Durum göstergesinin altında yazan açıklama.</summary>
        public static string Aciklama(IslemDurumu durum)
        {
            switch (durum)
            {
                case IslemDurumu.Okunuyor: return "Metin hoparlörden okunuyor.";
                case IslemDurumu.Duraklatildi: return "Okuma bekletiliyor. Devam Et ya da Durdur'u seçin.";
                case IslemDurumu.Dinleniyor: return "Mikrofon açık; konuşmanız yazıya dökülüyor.";
                default: return "Okuma veya dinleme başlatılabilir.";
            }
        }
    }
}
