namespace FaceRecognition
{
    /// <summary>Bir yüz için tanıma sonucu.</summary>
    public sealed class RecognitionResult
    {
        public const string BilinmeyenEtiket = "Bilinmiyor";

        /// <summary>Tahmin edilen kişi (eşik aşıldıysa "Bilinmiyor").</summary>
        public string Etiket { get; }

        /// <summary>LBPH mesafesi: 0'a yaklaştıkça yüz eğitim örneklerine daha çok benziyor.</summary>
        public double Mesafe { get; }

        /// <summary>Kullanıcıya gösterilen güven skoru (0–100).</summary>
        public int GuvenYuzde { get; }

        public bool TanindiMi { get; }

        public RecognitionResult(string etiket, double mesafe, int guvenYuzde, bool tanindiMi)
        {
            Etiket = etiket;
            Mesafe = mesafe;
            GuvenYuzde = guvenYuzde;
            TanindiMi = tanindiMi;
        }
    }
}
