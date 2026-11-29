using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    /// <summary>
    /// LBPH (Local Binary Patterns Histograms) algoritması ile yüz tanıma.
    /// Örneklerden model eğitir, modeli dosyaya kaydeder/yükler ve yeni bir yüzün kime ait olduğunu tahmin eder.
    /// </summary>
    public sealed class FaceRecognizerService : IDisposable
    {
        /// <summary>Bu mesafenin üzerindeki yüzler "Bilinmiyor" sayılır.</summary>
        public const double TanimaEsigi = 80;

        /// <summary>Eğitim için gereken en az etiket (kişi) sayısı.</summary>
        public const int EnAzEtiket = 2;

        private readonly string _modelDosyasi;
        private readonly string _etiketDosyasi;

        private LBPHFaceRecognizer _model;
        private List<string> _etiketler = new List<string>();   // Sayı → isim eşlemesi (index = sayı)

        public bool EgitildiMi => _model != null;
        public IReadOnlyList<string> Etiketler => _etiketler;

        public FaceRecognizerService(string klasor)
        {
            _modelDosyasi = Path.Combine(klasor, "model.yml");
            _etiketDosyasi = Path.Combine(klasor, "etiketler.txt");
        }

        /// <summary>
        /// Örnek kümesindeki tüm yüzlerle modeli eğitir ve dosyaya kaydeder.
        /// En az 2 etiket yoksa InvalidOperationException fırlatır. Eğitilen örnek sayısını döndürür.
        /// </summary>
        public int Egit(SampleStore ornekler)
        {
            var etiketler = new List<string>();
            var yuzler = new List<Mat>();
            var numaralar = new List<int>();

            try
            {
                foreach (var ornek in ornekler.TumOrnekler())
                {
                    Mat yuz = Cv2.ImDecode(File.ReadAllBytes(ornek.Value), ImreadModes.Grayscale);
                    if (yuz.Empty()) { yuz.Dispose(); continue; }   // Bozuk dosyayı atla

                    if (yuz.Size() != FaceDetector.YuzBoyutu)
                        Cv2.Resize(yuz, yuz, FaceDetector.YuzBoyutu);

                    int numara = etiketler.IndexOf(ornek.Key);
                    if (numara < 0)
                    {
                        etiketler.Add(ornek.Key);
                        numara = etiketler.Count - 1;
                    }

                    yuzler.Add(yuz);
                    numaralar.Add(numara);
                }

                if (etiketler.Count < EnAzEtiket)
                    throw new InvalidOperationException(
                        $"Eğitim için en az {EnAzEtiket} farklı etiket (kişi) gerekli. Şu an {etiketler.Count} etiket var.\n\n" +
                        "Örnek: kendi yüzünüz için \"zeynep gözlüklü\" ve \"zeynep gözlüksüz\" gibi iki etiket kullanabilirsiniz.");

                var yeniModel = LBPHFaceRecognizer.Create(radius: 1, neighbors: 8, gridX: 8, gridY: 8);
                yeniModel.Train(yuzler, numaralar);

                _model?.Dispose();
                _model = yeniModel;
                _etiketler = etiketler;
                Kaydet();

                return yuzler.Count;
            }
            finally
            {
                foreach (Mat m in yuzler) m.Dispose();
            }
        }

        /// <summary>
        /// Daha önce kaydedilmiş modeli yükler. Model dosyası yoksa false döner;
        /// dosya bozuksa InvalidDataException fırlatır.
        /// </summary>
        public bool Yukle()
        {
            if (!File.Exists(_modelDosyasi) || !File.Exists(_etiketDosyasi))
                return false;

            try
            {
                // OpenCV Türkçe karakterli yolları okuyamadığı için model metni C# ile okunup belleğe verilir
                string yaml = File.ReadAllText(_modelDosyasi, Encoding.UTF8);
                var model = LBPHFaceRecognizer.Create();
                using (var fs = new FileStorage(yaml, FileStorage.Modes.Read | FileStorage.Modes.Memory))
                {
                    model.Read(fs.Root());
                }

                _model?.Dispose();
                _model = model;
                _etiketler = File.ReadAllLines(_etiketDosyasi, Encoding.UTF8).Where(s => s.Length > 0).ToList();
                return true;
            }
            catch (OpenCVException ex)
            {
                _model = null;
                throw new InvalidDataException("Kayıtlı model dosyası okunamadı, modeli yeniden eğitin.\n" + ex.Message, ex);
            }
        }

        /// <summary>Kesilmiş (100x100 gri) yüzün kime ait olduğunu tahmin eder.</summary>
        public RecognitionResult Tahmin(Mat yuz)
        {
            if (_model == null)
                throw new InvalidOperationException("Model henüz eğitilmedi.");

            _model.Predict(yuz, out int numara, out double mesafe);

            // Mesafeyi kullanıcının anlayacağı 0–100 arası bir güven skoruna çevir
            int guven = (int)Math.Round(Math.Max(0, Math.Min(100, 100 - mesafe)));
            bool tanindi = mesafe <= TanimaEsigi && numara >= 0 && numara < _etiketler.Count;

            string etiket = tanindi ? _etiketler[numara] : RecognitionResult.BilinmeyenEtiket;
            return new RecognitionResult(etiket, mesafe, guven, tanindi);
        }

        /// <summary>Modeli ve etiket listesini siler (örnekler değişince eski model geçersiz olur).</summary>
        public void Sifirla()
        {
            _model?.Dispose();
            _model = null;
            _etiketler = new List<string>();
            if (File.Exists(_modelDosyasi)) File.Delete(_modelDosyasi);
            if (File.Exists(_etiketDosyasi)) File.Delete(_etiketDosyasi);
        }

        private void Kaydet()
        {
            using (var fs = new FileStorage(".yml", FileStorage.Modes.Write | FileStorage.Modes.Memory))
            {
                _model.Write(fs);
                File.WriteAllText(_modelDosyasi, fs.ReleaseAndGetString(), Encoding.UTF8);
            }
            File.WriteAllLines(_etiketDosyasi, _etiketler, Encoding.UTF8);
        }

        public void Dispose() => _model?.Dispose();
    }
}
