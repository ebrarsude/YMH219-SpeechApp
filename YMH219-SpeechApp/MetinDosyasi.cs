using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace YMH219_SpeechApp
{
    /// <summary>Metinleri .txt dosyasına yazar ve .txt dosyasından okur (UTF-8).</summary>
    public static class MetinDosyasi
    {
        /// <summary>
        /// Türkçe karakterlerin her düzenleyicide doğru görünmesi için UTF-8 imzasıyla (BOM) yazar.
        /// Satır sonları Windows biçimine (CRLF) çevrilir.
        /// </summary>
        public static void Kaydet(string yol, string metin)
        {
            string windowsSatirlari = metin.Replace("\r\n", "\n").Replace("\n", "\r\n");
            File.WriteAllText(yol, windowsSatirlari, new UTF8Encoding(true));
        }

        /// <summary>Dosyayı okur; kodlamayı dosyanın imzasından anlar, imza yoksa UTF-8 kabul eder.</summary>
        public static string Oku(string yol)
        {
            return File.ReadAllText(yol, Encoding.UTF8);
        }

        /// <summary>Tanıma kayıtlarını zaman damgalı satırlar hâlinde tek bir metne dönüştürür.</summary>
        public static string ZamanDamgaliMetin(IEnumerable<TaninanIfade> ifadeler, string dil, DateTime olusturma)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("YMH219 SpeechApp - Konuşma Tanıma Kaydı");
            sb.AppendLine("Tanıma dili : " + dil);
            sb.AppendLine("Kayıt       : " + olusturma.ToString("dd.MM.yyyy HH:mm:ss"));
            sb.AppendLine(new string('-', 50));

            int sayi = 0;
            foreach (TaninanIfade ifade in ifadeler)
            {
                sb.AppendLine(ifade.DosyaSatiri());
                sayi++;
            }

            sb.AppendLine(new string('-', 50));
            sb.AppendLine("Toplam " + sayi + " ifade");
            return sb.ToString();
        }

        /// <summary>Kaydetme penceresinde önerilecek dosya adı, ör. "yazi_2026-11-27_1530.txt".</summary>
        public static string DosyaAdiOner(string onEk, DateTime zaman)
        {
            return onEk + "_" + zaman.ToString("yyyy-MM-dd_HHmm") + ".txt";
        }
    }
}
