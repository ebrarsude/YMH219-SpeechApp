using System;

namespace YMH219_SpeechApp
{
    /// <summary>Okumanın nasıl sona erdiği.</summary>
    public enum OkumaSonucu
    {
        Tamamlandi,
        Durduruldu,
        Hata
    }

    /// <summary>Okunmakta olan kelimenin metindeki yeri ve okumanın ilerlemesi.</summary>
    public sealed class KelimeOkunuyorEventArgs : EventArgs
    {
        public KelimeOkunuyorEventArgs(int baslangic, int uzunluk, int kelimeSirasi, int toplamKelime)
        {
            Baslangic = baslangic;
            Uzunluk = uzunluk;
            KelimeSirasi = kelimeSirasi;
            ToplamKelime = toplamKelime;
        }

        public int Baslangic { get; }

        public int Uzunluk { get; }

        /// <summary>Okunan kelimenin 1'den başlayan sırası.</summary>
        public int KelimeSirasi { get; }

        public int ToplamKelime { get; }

        public int Yuzde
        {
            get { return ToplamKelime == 0 ? 0 : Math.Min(100, KelimeSirasi * 100 / ToplamKelime); }
        }
    }

    public sealed class OkumaBittiEventArgs : EventArgs
    {
        public OkumaBittiEventArgs(OkumaSonucu sonuc, string? hataMesaji)
        {
            Sonuc = sonuc;
            HataMesaji = hataMesaji;
        }

        public OkumaSonucu Sonuc { get; }

        /// <summary>Sonuç <see cref="OkumaSonucu.Hata"/> ise kullanıcıya gösterilecek açıklama.</summary>
        public string? HataMesaji { get; }
    }

    public sealed class DinlemeBittiEventArgs : EventArgs
    {
        public DinlemeBittiEventArgs(bool kullaniciDurdurdu, string? hataMesaji)
        {
            KullaniciDurdurdu = kullaniciDurdurdu;
            HataMesaji = hataMesaji;
        }

        public bool KullaniciDurdurdu { get; }

        /// <summary>Dinleme bir hata yüzünden bittiyse kullanıcıya gösterilecek açıklama.</summary>
        public string? HataMesaji { get; }
    }
}
