using System;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace FaceRecognition
{
    /// <summary>
    /// Haar Cascade modeli ile görüntüdeki yüzleri bulur.
    /// </summary>
    public sealed class FaceDetector : IDisposable
    {
        /// <summary>Tanıma için kullanılan yüz görüntüsünün boyutu (gri, kare).</summary>
        public static readonly Size YuzBoyutu = new Size(100, 100);

        private readonly CascadeClassifier _cascade;

        /// <summary>
        /// Model dosyasını yükler.
        /// Dosya yoksa FileNotFoundException, bozuksa InvalidDataException fırlatır.
        /// </summary>
        public FaceDetector(string modelDosyasi)
        {
            if (!File.Exists(modelDosyasi))
                throw new FileNotFoundException("Yüz algılama modeli bulunamadı:\n" + modelDosyasi, modelDosyasi);

            _cascade = new CascadeClassifier(modelDosyasi);
            if (_cascade.Empty())
            {
                _cascade.Dispose();
                throw new InvalidDataException("Yüz algılama modeli okunamadı (dosya bozuk olabilir):\n" + modelDosyasi);
            }
        }

        /// <summary>Renkli (BGR) görüntüyü gri tona çevirir ve ışık farklarını azaltır.</summary>
        public static Mat GriyeCevir(Mat renkli)
        {
            var gri = new Mat();
            Cv2.CvtColor(renkli, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);
            return gri;
        }

        /// <summary>Gri görüntüdeki yüzlerin dikdörtgenlerini büyükten küçüğe sıralı döndürür.</summary>
        public Rect[] YuzleriBul(Mat gri)
        {
            // Çok küçük "yüzler" genelde yanlış algılamadır (ağaç, desen vb.).
            // En küçük yüz boyutu resmin kısa kenarının 1/10'u kadar olsun (en az 60 piksel).
            int enKucuk = Math.Max(60, Math.Min(gri.Width, gri.Height) / 10);

            Rect[] yuzler = _cascade.DetectMultiScale(
                gri,
                scaleFactor: 1.1,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new Size(enKucuk, enKucuk));

            return yuzler.OrderByDescending(r => r.Width * r.Height).ToArray();
        }

        /// <summary>Yüz bölgesini kesip tanıma için standart boyuta getirir.</summary>
        public static Mat YuzuKes(Mat gri, Rect yuz)
        {
            using (var bolge = new Mat(gri, yuz))
            {
                var kucuk = new Mat();
                Cv2.Resize(bolge, kucuk, YuzBoyutu);
                return kucuk;
            }
        }

        public void Dispose() => _cascade.Dispose();
    }
}
