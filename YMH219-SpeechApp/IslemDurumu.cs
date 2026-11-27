namespace YMH219_SpeechApp
{
    /// <summary>Uygulamada o anda yürüyen işlem. Aynı anda yalnızca biri etkin olabilir.</summary>
    public enum IslemDurumu
    {
        /// <summary>Hiçbir işlem yürümüyor.</summary>
        Hazir,

        /// <summary>Metin sesli okunuyor (Text-to-Speech).</summary>
        Okunuyor,

        /// <summary>Okuma duraklatıldı; devam ettirilebilir veya durdurulabilir.</summary>
        Duraklatildi,

        /// <summary>Mikrofon dinleniyor, konuşma yazıya dökülüyor (Speech-to-Text).</summary>
        Dinleniyor
    }
}
