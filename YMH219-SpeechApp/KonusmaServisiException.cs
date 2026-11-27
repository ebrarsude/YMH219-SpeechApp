using System;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Okuma veya tanıma servisine erişilemediğinde fırlatılır. Mesajı doğrudan kullanıcıya gösterilecek biçimdedir;
    /// asıl hata <see cref="Exception.InnerException"/> içinde saklanır.
    /// </summary>
    public class KonusmaServisiException : Exception
    {
        public KonusmaServisiException(string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
        }
    }
}
