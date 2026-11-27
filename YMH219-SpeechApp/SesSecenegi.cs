using System.Globalization;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    /// <summary>Windows'ta yüklü okuma seslerinden biri (ses listesinde bir satır).</summary>
    public sealed class SesSecenegi
    {
        public SesSecenegi(string ad, CultureInfo kultur, VoiceGender cinsiyet)
        {
            Ad = ad;
            Kultur = kultur;
            Cinsiyet = cinsiyet;
        }

        /// <summary>Sesin Windows'taki adı; SpeechSynthesizer.SelectVoice bu adla çağrılır.</summary>
        public string Ad { get; }

        public CultureInfo Kultur { get; }

        public VoiceGender Cinsiyet { get; }

        public bool TurkceMi
        {
            get { return Kultur.TwoLetterISOLanguageName == "tr"; }
        }

        public string CinsiyetMetni
        {
            get
            {
                switch (Cinsiyet)
                {
                    case VoiceGender.Male: return "Erkek";
                    case VoiceGender.Female: return "Kadın";
                    case VoiceGender.Neutral: return "Nötr";
                    default: return "Belirtilmemiş";
                }
            }
        }

        public static SesSecenegi Olustur(VoiceInfo bilgi)
        {
            return new SesSecenegi(bilgi.Name, bilgi.Culture, bilgi.Gender);
        }

        public override string ToString()
        {
            return Ad + "  ·  " + Kultur.NativeName + "  ·  " + CinsiyetMetni;
        }
    }
}
