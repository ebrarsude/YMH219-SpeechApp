using System;

namespace YMH219_SpeechApp
{
    /// <summary>Okuma ilerlemesini göstermek için metindeki kelimeleri sayar.</summary>
    public static class MetinAnalizi
    {
        /// <summary>Boşluklarla ayrılmış kelimelerin sayısı.</summary>
        public static int KelimeSayisi(string metin)
        {
            return KelimeSirasi(metin, metin.Length);
        }

        /// <summary>
        /// Verilen karakter konumuna kadar başlayan kelimelerin sayısı; yani o konumdaki kelimenin
        /// 1'den başlayan sırası. Konum ilk kelimeden önceyse 0 döner.
        /// </summary>
        public static int KelimeSirasi(string metin, int karakterKonumu)
        {
            int sinir = Math.Max(0, Math.Min(karakterKonumu, metin.Length));
            int sayi = 0;
            bool kelimeIcinde = false;

            for (int i = 0; i < metin.Length; i++)
            {
                bool bosluk = char.IsWhiteSpace(metin[i]);
                if (!bosluk && !kelimeIcinde)
                {
                    if (i > sinir)
                        break;
                    sayi++;
                }
                kelimeIcinde = !bosluk;
            }

            return sayi;
        }

        /// <summary>Metinden verilen aralığı güvenli biçimde alır (aralık metnin dışına taşarsa kırpar).</summary>
        public static string Parca(string metin, int baslangic, int uzunluk)
        {
            int bas = Math.Max(0, Math.Min(baslangic, metin.Length));
            int son = Math.Max(bas, Math.Min(bas + Math.Max(0, uzunluk), metin.Length));
            return metin.Substring(bas, son - bas);
        }
    }
}
