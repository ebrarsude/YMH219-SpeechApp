using System;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Konuşma servislerinden gelen teknik hataları kullanıcının anlayacağı Türkçe açıklamalara çevirir.
    /// Teknik ayrıntı, sorunun bildirilebilmesi için mesajın sonuna eklenir.
    /// </summary>
    public static class KonusmaHatasi
    {
        public const string TanimaDiliYok =
            "Bu bilgisayarda yüklü bir konuşma tanıma motoru bulunamadı. Windows Ayarları > Saat ve dil > Dil ve bölge " +
            "bölümünden İngilizce (ABD) dilini \"Konuşma tanıma\" özelliğiyle ekleyin, ardından uygulamayı yeniden açın.";

        public const string OkumaSesiYok =
            "Windows'ta etkin bir okuma sesi bulunamadı. Windows Ayarları > Saat ve dil > Konuşma bölümünden bir ses ekleyin.";

        private const string DesteklenmiyorMetni =
            "Konuşma servisi bu işletim sisteminde desteklenmiyor. Uygulama Windows'ta çalıştırılmalıdır.";

        public static string OkumaServisiAcilamadi(Exception ex)
        {
            if (ex is PlatformNotSupportedException)
                return DesteklenmiyorMetni + Ayrinti(ex);

            return "Windows okuma (Text-to-Speech) servisine erişilemedi. Hoparlör veya kulaklığın bağlı ve " +
                   "Windows ses ayarlarında etkin olduğunu denetleyin." + Ayrinti(ex);
        }

        public static string TanimaServisiAcilamadi(Exception ex)
        {
            if (ex is PlatformNotSupportedException)
                return DesteklenmiyorMetni + Ayrinti(ex);

            return "Windows konuşma tanıma servisine erişilemedi." + Ayrinti(ex);
        }

        public static string TanimaMotoruAcilamadi(TanimaDiliSecenegi dil, Exception ex)
        {
            return "\"" + dil + "\" tanıma motoru başlatılamadı. Listeden başka bir tanıma dili seçmeyi deneyin." + Ayrinti(ex);
        }

        public static string MikrofonKullanilamiyor(Exception ex)
        {
            return "Mikrofon bulunamadı veya kullanılamıyor. Lütfen şunları denetleyin:\n" +
                   "• Mikrofon bilgisayara takılı mı?\n" +
                   "• Windows Ayarları > Sistem > Ses bölümünde giriş aygıtı olarak seçili mi?\n" +
                   "• Gizlilik ve güvenlik > Mikrofon bölümünde masaüstü uygulamalarına izin verilmiş mi?" + Ayrinti(ex);
        }

        public static string OkumaBasarisiz(Exception ex)
        {
            return "Metin okunamadı. Ses çıkış aygıtı çıkarılmış ya da başka bir uygulama tarafından kullanılıyor olabilir." + Ayrinti(ex);
        }

        public static string DinlemeKesildi(Exception ex)
        {
            return "Dinleme bir hata nedeniyle durdu. Mikrofon çıkarılmış ya da başka bir uygulama tarafından kullanılıyor olabilir." + Ayrinti(ex);
        }

        public static string SesSecilemedi(string sesAdi, Exception ex)
        {
            return "\"" + sesAdi + "\" sesi kullanılamıyor; Windows'ta devre dışı bırakılmış olabilir. Başka bir ses seçin." + Ayrinti(ex);
        }

        private static string Ayrinti(Exception ex)
        {
            return "\n\nAyrıntı: " + ex.Message;
        }
    }
}
