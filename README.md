# YMH219-FaceRecognition: OpenCV ile Yüz Algılama ve Tanıma

## 1. Proje Adı ve Açıklaması

**Yüz Algılama ve Tanıma**, C# Windows Forms ve OpenCV (OpenCvSharp) ile geliştirilmiş bir masaüstü uygulamasıdır.

Görüntü **kameradan** veya **resim dosyasından** alınır ve içindeki yüzler dikdörtgenle işaretlenir. Kullanıcı kendi oluşturduğu küçük bir yerel örnek kümesiyle (en az 2 etiket) modeli eğitir. Bundan sonra uygulama her yüzün kime ait olduğunu tahmin eder ve **güven skoruyla** birlikte gösterir.

> **Kapsam ve gizlilik:** Proje yalnızca ders kapsamında, **kendi yüzüm** ile denenmiştir. Föyde izin verildiği gibi, kendi yüzümün iki farklı hâli iki ayrı etiket olarak kullanıldı: *gözlüklü* ve *gözlüksüz*. Eğitim örnekleri ve model dosyası yalnızca bilgisayarda (`bin` klasöründe) tutulur, GitHub'a yüklenmez. Uygulama izinsiz kimlik takibi veya gizli görüntü toplama amacıyla kullanılmamalıdır.

## 2. Kullanılan Teknolojiler ve NuGet Paketleri

- **Dil / Platform:** C#, .NET Framework 4.7.2, Windows Forms, x64
- **NuGet paketleri:**
  - **OpenCvSharp4 4.11:** OpenCV'nin C# sarmalayıcısı (`VideoCapture`, `CascadeClassifier`, `LBPHFaceRecognizer`)
  - **OpenCvSharp4.runtime.win:** Windows için yerel OpenCV kütüphaneleri
  - **OpenCvSharp4.Extensions:** OpenCV `Mat` → `Bitmap` dönüşümü (PictureBox'ta göstermek için)
- **Yüz algılama modeli:** `haarcascade_frontalface_default.xml` (OpenCV'nin hazır Haar Cascade modeli, `Models` klasöründe)
- **Yüz tanıma algoritması:** LBPH (Local Binary Patterns Histograms)

## 3. Kurulum ve Çalıştırma Adımları

**Gereksinimler:** Windows 10/11 (64 bit), Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü), kamera (isteğe bağlı, resim dosyasıyla da çalışır).

1. Depoyu klonlayın:
   ```
   git clone https://github.com/Zeyneppceelik/YMH219-FaceRecognition.git
   ```
2. `FaceRecognition.sln` dosyasını Visual Studio ile açın. NuGet paketleri otomatik yüklenir.
3. **F5** ile çalıştırın. Yüz algılama modeli derleme sırasında otomatik olarak çıktı klasörüne kopyalanır.
4. Kamera açılmazsa **Ayarlar → Gizlilik ve güvenlik → Kamera** bölümünden masaüstü uygulamalarına izin verin.

**Kullanım:**
1. **Kamera Başlat**'a basın veya **Görüntü Seç** ile bir resim açın.
2. "Kişi adı (etiket)" kutusuna bir ad yazın (ör. `zeynep gözlüklü`) ve **Görüntüdeki Yüzü Örnek Olarak Ekle** butonuna birkaç kez basın. Başınızı hafifçe çevirerek farklı açılardan örnek eklemek tanımayı iyileştirir.
3. İkinci etiket için de örnek ekleyin (ör. `zeynep gözlüksüz`).
4. **Modeli Eğit**'e basın. Artık her yüzün üstünde tahmin edilen kişi ve güven skoru görünür.

## 4. Temel Özellikler

- Kameradan canlı görüntü alma (**Kamera Başlat / Durdur**)
- Resim dosyası açma (**Görüntü Seç**: jpg, png, bmp)
- Haar Cascade ile yüz algılama ve **yüzleri dikdörtgenle işaretleme**
- Aynı karede **birden fazla yüzü** işaretleme
- **Örnek ekleme ve eğitim ekranı:** etiket yazma, örnek ekleme, etiket listesi (örnek sayısıyla), etiket silme
- **LBPH ile yüz tanıma:** tahmin edilen etiket ve **güven skoru** hem görüntünün üstünde hem sağ panelde gösterilir
  - Güven skoru = `100 − LBPH mesafesi` (mesafe 0'a yaklaştıkça yüz örneklere daha çok benzer)
  - Mesafe 80'in üzerindeyse yüz **"Bilinmiyor"** sayılır ve kırmızı dikdörtgenle gösterilir
- Eğitilen model dosyaya kaydedilir ve program her açıldığında otomatik yüklenir
- **Algılanan yüzleri kaydetme:** ekrandaki tüm yüzler `KaydedilenYuzler` klasörüne ayrı resimler olarak kaydedilir
- Renkli durum şeridi: gri (hazır), yeşil (kamera açık), mavi (resim gösteriliyor), kırmızı (hata)

**Hata Yönetimi**
- Kamera bulunamazsa veya başka bir uygulama kullanıyorsa açıklayıcı bir mesaj gösterilir.
- Yüz algılama modeli (`haarcascade_frontalface_default.xml`) bulunamazsa veya bozuksa kullanıcı uyarılır ve kamera/resim butonları kapatılır.
- Tanıma modeli dosyası yoksa durum bilgisinde bildirilir, bozuksa uyarı verilir.
- 2'den az etiketle eğitim yapılmak istenirse uyarı verilir.
- Boş veya geçersiz karakterli etiket, yüz bulunmayan görüntü ve açılamayan resim dosyası için de uyarı verilir.

**Kod Yapısı**

| Dosya | Görevi |
|-------|--------|
| `CameraService.cs` | Kamerayı açar/kapatır, kare okur. Kamera yoksa hata fırlatır. |
| `FaceDetector.cs` | Haar Cascade modelini yükler, yüzleri bulur, yüzü 100×100 gri olarak keser. |
| `SampleStore.cs` | Eğitim örneklerini her etiket için ayrı klasörde saklar (`Ornekler/<etiket>/*.png`). |
| `FaceRecognizerService.cs` | LBPH modelini eğitir, kaydeder/yükler ve tahmin yapar. |
| `RecognitionResult.cs` | Bir tahminin sonucu: etiket, mesafe, güven yüzdesi. |
| `MainForm.cs` | Arayüz: butonlar, PictureBox, sonuç paneli; çizim ve hata mesajları. |

## 5. Ekran Görüntüleri

**Gözlüksüz yüz tanınıyor (etiket ve güven skoru):**

![Gözlüksüz tanıma](screenshots/tanima-gozluksuz.png)

**Gözlüklü yüz tanınıyor:**

![Gözlüklü tanıma](screenshots/tanima-gozluklu.png)

## 6. Bilinen Sınırlamalar

- LBPH basit bir algoritmadır. Işık, açı ve uzaklık değiştiğinde güven skoru düşer. Az örnekle (5-10) skorlar %30-60 civarındadır, örnek sayısı arttıkça tanıma iyileşir.
- Haar Cascade yalnızca **önden bakan** yüzleri iyi algılar. Yandan bakan veya eğik yüzleri kaçırabilir.
- "Bilinmiyor" eşiği (mesafe 80) sabittir ve kendi denemelerime göre seçilmiştir. Farklı ortamlarda ayar gerekebilir.
- Tanıma, kamera akışında her karede yapıldığı için yavaş bilgisayarlarda görüntü biraz takılabilir.
- Uygulama yalnızca Windows'ta ve 64 bit olarak çalışır.

## 7. Geliştirici

- **Ad Soyad:** Zeynep Çelik
- **Öğrenci No:** 240541057
- **Ders:** YMH219 Nesne Tabanlı Programlama
