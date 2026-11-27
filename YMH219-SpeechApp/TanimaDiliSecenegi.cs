using System.Globalization;
using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    /// <summary>Windows'ta yüklü konuşma tanıma motorlarından biri (tanıma dili listesinde bir satır).</summary>
    public sealed class TanimaDiliSecenegi
    {
        public TanimaDiliSecenegi(string kimlik, CultureInfo kultur, string aciklama)
        {
            Kimlik = kimlik;
            Kultur = kultur;
            Aciklama = aciklama;
        }

        /// <summary>Motorun kimliği; SpeechRecognitionEngine bu kimlikle oluşturulur.</summary>
        public string Kimlik { get; }

        public CultureInfo Kultur { get; }

        public string Aciklama { get; }

        public bool TurkceMi
        {
            get { return Kultur.TwoLetterISOLanguageName == "tr"; }
        }

        public static TanimaDiliSecenegi Olustur(RecognizerInfo bilgi)
        {
            return new TanimaDiliSecenegi(bilgi.Id, bilgi.Culture, bilgi.Description);
        }

        public override string ToString()
        {
            return Kultur.NativeName + "  ·  " + Kultur.Name;
        }
    }
}
