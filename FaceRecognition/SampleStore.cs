using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace FaceRecognition
{
    /// <summary>
    /// Eğitim için kullanılan yüz örneklerini diskte saklar.
    /// Her etiket (kişi) için ayrı bir klasör vardır:
    ///   Ornekler/zeynep/20261129_171530_123.png
    ///   Ornekler/ayse/...
    /// </summary>
    public sealed class SampleStore
    {
        public string KokKlasor { get; }

        public SampleStore(string kokKlasor)
        {
            KokKlasor = kokKlasor;
            Directory.CreateDirectory(KokKlasor);
        }

        /// <summary>
        /// Etiket adını kontrol edip düzenler. Geçersizse ArgumentException fırlatır.
        /// </summary>
        public static string EtiketiDuzenle(string etiket)
        {
            etiket = (etiket ?? "").Trim();

            if (etiket.Length == 0)
                throw new ArgumentException("Lütfen önce kişi adını (etiketi) yazın.");

            if (etiket.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException("Etiket şu karakterleri içeremez:  \\ / : * ? \" < > |");

            return etiket;
        }

        /// <summary>Yüz görüntüsünü etiketin klasörüne kaydeder ve dosya yolunu döndürür.</summary>
        public string OrnekEkle(string etiket, Mat yuz)
        {
            etiket = EtiketiDuzenle(etiket);
            string klasor = Path.Combine(KokKlasor, etiket);
            Directory.CreateDirectory(klasor);

            string dosya = Path.Combine(klasor, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");

            // Cv2.ImWrite Türkçe karakterli yollarda sorun çıkardığı için önce belleğe kodlanır
            Cv2.ImEncode(".png", yuz, out byte[] veri);
            File.WriteAllBytes(dosya, veri);
            return dosya;
        }

        /// <summary>Her etiketin kaç örneği olduğunu döndürür (alfabetik).</summary>
        public SortedDictionary<string, int> EtiketSayilari()
        {
            var sonuc = new SortedDictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            foreach (string klasor in Directory.GetDirectories(KokKlasor))
            {
                int adet = Directory.GetFiles(klasor, "*.png").Length;
                if (adet > 0)
                    sonuc[Path.GetFileName(klasor)] = adet;
            }
            return sonuc;
        }

        /// <summary>Tüm örnek dosyalarını (etiket, dosya yolu) çiftleri olarak döndürür.</summary>
        public IEnumerable<KeyValuePair<string, string>> TumOrnekler()
        {
            return Directory.GetDirectories(KokKlasor)
                .SelectMany(klasor => Directory.GetFiles(klasor, "*.png")
                    .Select(dosya => new KeyValuePair<string, string>(Path.GetFileName(klasor), dosya)));
        }

        /// <summary>Bir etiketin tüm örneklerini siler.</summary>
        public void EtiketSil(string etiket)
        {
            string klasor = Path.Combine(KokKlasor, EtiketiDuzenle(etiket));
            if (Directory.Exists(klasor))
                Directory.Delete(klasor, recursive: true);
        }
    }
}
