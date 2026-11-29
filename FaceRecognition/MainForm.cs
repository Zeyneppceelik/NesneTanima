using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class MainForm : Form
    {
        private static readonly string ModelDosyasi =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "haarcascade_frontalface_default.xml");

        private static readonly string OrnekKlasoru =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Ornekler");

        private readonly CameraService _kamera = new CameraService();
        private FaceDetector _algilayici;
        private SampleStore _ornekler;
        private FaceRecognizerService _tanima;

        // Ekranda gösterilen son görüntünün gri hali ve içindeki yüzler
        private Mat _sonGri;
        private Mat _sonRenkli;
        private Rect[] _sonYuzler = new Rect[0];

        private static readonly string KayitKlasoru =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "KaydedilenYuzler");

        public MainForm()
        {
            InitializeComponent();

            btnKameraBaslat.Click += BtnKameraBaslat_Click;
            btnKameraDurdur.Click += BtnKameraDurdur_Click;
            btnGorselSec.Click += BtnGorselSec_Click;
            tmrKamera.Tick += TmrKamera_Tick;
            btnOrnekEkle.Click += BtnOrnekEkle_Click;
            btnEtiketSil.Click += BtnEtiketSil_Click;
            lstEtiketler.SelectedIndexChanged += LstEtiketler_SelectedIndexChanged;
            txtEtiket.TextChanged += (s, e) => ButonlariGuncelle();
            btnEgit.Click += BtnEgit_Click;
            btnYuzleriKaydet.Click += BtnYuzleriKaydet_Click;
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                _ornekler = new SampleStore(OrnekKlasoru);
                _tanima = new FaceRecognizerService(OrnekKlasoru);
                EtiketListesiniYenile();
                KayitliModeliYukle();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Örnek klasörü oluşturulamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            try
            {
                _algilayici = new FaceDetector(ModelDosyasi);
                DurumGoster("Hazır — kamerayı başlatın veya bir görüntü seçin", Color.SlateGray);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidDataException)
            {
                DurumGoster("Yüz algılama modeli yüklenemedi", Color.Firebrick);
                MessageBox.Show(ex.Message + "\n\nModels klasöründeki haarcascade_frontalface_default.xml dosyasını kontrol edin.",
                    "Model Dosyası Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnKameraBaslat.Enabled = false;
                btnGorselSec.Enabled = false;
            }
        }

        // ---------------- Kamera ----------------

        private void BtnKameraBaslat_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                _kamera.Baslat(0);
                tmrKamera.Start();
                DurumGoster("● KAMERA AÇIK", Color.SeaGreen);
                ButonlariGuncelle();
            }
            catch (InvalidOperationException ex)
            {
                DurumGoster("Kamera açılamadı", Color.Firebrick);
                MessageBox.Show(ex.Message, "Kamera Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnKameraDurdur_Click(object sender, EventArgs e)
        {
            KamerayiDurdur();
            DurumGoster("Kamera durduruldu", Color.SlateGray);
        }

        private void KamerayiDurdur()
        {
            tmrKamera.Stop();
            _kamera.Durdur();
            ButonlariGuncelle();
        }

        private void TmrKamera_Tick(object sender, EventArgs e)
        {
            using (Mat kare = _kamera.KareOku())
            {
                if (kare == null) return;   // Kare gelmediyse bu turu atla
                Cv2.Flip(kare, kare, FlipMode.Y);   // Ayna görüntüsü (daha doğal görünür)
                GoruntuyuIsle(kare);
            }
        }

        // ---------------- Görüntü dosyası ----------------

        private void BtnGorselSec_Click(object sender, EventArgs e)
        {
            if (dlgGorselAc.ShowDialog(this) != DialogResult.OK) return;

            KamerayiDurdur();
            try
            {
                // Cv2.ImRead Türkçe karakterli yollarda çalışmadığı için dosya önce byte olarak okunur
                byte[] veri = File.ReadAllBytes(dlgGorselAc.FileName);
                using (Mat resim = Cv2.ImDecode(veri, ImreadModes.Color))
                {
                    if (resim.Empty())
                        throw new InvalidDataException("Dosya bir resim olarak okunamadı.");

                    GoruntuyuIsle(resim);
                    DurumGoster("Görüntü: " + Path.GetFileName(dlgGorselAc.FileName), Color.SteelBlue);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
            {
                MessageBox.Show("Resim açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Örnek ekleme ----------------

        /// <summary>Ekrandaki en büyük yüzü, yazılan etiketle örnek olarak kaydeder.</summary>
        private void BtnOrnekEkle_Click(object sender, EventArgs e)
        {
            if (_sonGri == null || _sonYuzler.Length == 0)
            {
                MessageBox.Show("Görüntüde yüz bulunamadı. Kameraya düz bakın veya başka bir resim seçin.",
                    "Yüz Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_sonYuzler.Length > 1)
                DurumGoster("Birden fazla yüz var — en büyük yüz örnek olarak alındı", Color.DarkOrange);

            try
            {
                using (Mat yuz = FaceDetector.YuzuKes(_sonGri, _sonYuzler[0]))
                {
                    string etiket = SampleStore.EtiketiDuzenle(txtEtiket.Text);
                    _ornekler.OrnekEkle(etiket, yuz);
                    EtiketListesiniYenile(etiket);
                    ModelDurumuGoster("Yeni örnek eklendi. Tanımada kullanılması için modeli yeniden eğitin.", Color.DarkOrange);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Etiket", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEtiket.Focus();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Örnek kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEtiketSil_Click(object sender, EventArgs e)
        {
            if (!(lstEtiketler.SelectedItem is EtiketOgesi oge)) return;

            var cevap = MessageBox.Show(
                $"\"{oge.Etiket}\" etiketine ait {oge.Adet} örnek kalıcı olarak silinecek. Emin misiniz?",
                "Etiketi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            try
            {
                _ornekler.EtiketSil(oge.Etiket);
                _tanima.Sifirla();   // Silinen kişi eski modelde kalmasın
                EtiketListesiniYenile();
                SonucuGoster(null);
                ModelDurumuGoster("Etiket silindi. Modeli yeniden eğitin.", Color.DarkOrange);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Silinemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LstEtiketler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEtiketler.SelectedItem is EtiketOgesi oge)
                txtEtiket.Text = oge.Etiket;   // Aynı kişiye hızlıca yeni örnek eklemek için
            ButonlariGuncelle();
        }

        /// <summary>Etiket listesini diskteki örneklere göre yeniden doldurur.</summary>
        private void EtiketListesiniYenile(string secilecek = null)
        {
            if (_ornekler == null) return;

            lstEtiketler.BeginUpdate();
            lstEtiketler.Items.Clear();
            foreach (var cift in _ornekler.EtiketSayilari())
            {
                int index = lstEtiketler.Items.Add(new EtiketOgesi(cift.Key, cift.Value));
                if (cift.Key == secilecek) lstEtiketler.SelectedIndex = index;
            }
            lstEtiketler.EndUpdate();
            ButonlariGuncelle();
        }

        /// <summary>ListBox'ta "zeynep  (12 örnek)" şeklinde görünen öğe.</summary>
        private sealed class EtiketOgesi
        {
            public string Etiket { get; }
            public int Adet { get; }

            public EtiketOgesi(string etiket, int adet)
            {
                Etiket = etiket;
                Adet = adet;
            }

            public override string ToString() => $"{Etiket}  ({Adet} örnek)";
        }

        // ---------------- Model eğitimi ----------------

        private void KayitliModeliYukle()
        {
            try
            {
                if (_tanima.Yukle())
                    ModelDurumuGoster("Kayıtlı model yüklendi.\nEtiketler: " + string.Join(", ", _tanima.Etiketler), Color.SeaGreen);
                else
                    ModelDurumuGoster("Model dosyası bulunamadı.\nEn az 2 etiket için örnek ekleyip \"Modeli Eğit\"e basın.", Color.DimGray);
            }
            catch (InvalidDataException ex)
            {
                ModelDurumuGoster("Model dosyası bozuk, yeniden eğitin.", Color.Firebrick);
                MessageBox.Show(ex.Message, "Model Dosyası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEgit_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                int adet = _tanima.Egit(_ornekler);
                ModelDurumuGoster($"Model eğitildi: {adet} örnek, {_tanima.Etiketler.Count} etiket.\nEtiketler: " +
                    string.Join(", ", _tanima.Etiketler), Color.SeaGreen);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Eğitim Yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is OpenCVException)
            {
                MessageBox.Show("Model eğitilirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ModelDurumuGoster(string mesaj, Color renk)
        {
            lblModelDurumu.Text = mesaj;
            lblModelDurumu.ForeColor = renk;
        }

        // ---------------- Ortak görüntü işleme ----------------

        /// <summary>
        /// Görüntüdeki yüzleri bulur; model eğitildiyse her yüzü tanır.
        /// Yüzleri dikdörtgen ve etiketle işaretleyip PictureBox'ta gösterir.
        /// </summary>
        private void GoruntuyuIsle(Mat renkli)
        {
            _sonRenkli?.Dispose();
            _sonRenkli = renkli.Clone();   // "Yüzleri Kaydet" için çizimsiz kopya
            _sonGri?.Dispose();
            _sonGri = FaceDetector.GriyeCevir(renkli);
            _sonYuzler = _algilayici.YuzleriBul(_sonGri);

            var sonuclar = new RecognitionResult[_sonYuzler.Length];
            if (_tanima != null && _tanima.EgitildiMi)
            {
                for (int i = 0; i < _sonYuzler.Length; i++)
                    using (Mat yuz = FaceDetector.YuzuKes(_sonGri, _sonYuzler[i]))
                        sonuclar[i] = _tanima.Tahmin(yuz);
            }

            Bitmap resim = BitmapConverter.ToBitmap(renkli);
            YuzleriCiz(resim, sonuclar);
            GoruntuGoster(resim);

            lblYuzSayisi.Text = "Algılanan yüz sayısı: " + _sonYuzler.Length;
            SonucuGoster(sonuclar.Length > 0 ? sonuclar[0] : null);   // En büyük yüzün sonucu
            ButonlariGuncelle();
        }

        /// <summary>
        /// Yüzlerin etrafına dikdörtgen, üstüne etiket ve güven skoru çizer.
        /// (System.Drawing kullanıldı çünkü OpenCV'nin PutText'i Türkçe karakterleri yazamıyor.)
        /// </summary>
        private void YuzleriCiz(Bitmap resim, RecognitionResult[] sonuclar)
        {
            float olcek = Math.Max(1f, resim.Width / 640f);   // Büyük resimlerde çizgi ve yazı da büyüsün

            using (Graphics g = Graphics.FromImage(resim))
            using (var yazi = new Font("Segoe UI", 16f * olcek, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                for (int i = 0; i < _sonYuzler.Length; i++)
                {
                    Rect r = _sonYuzler[i];
                    RecognitionResult sonuc = sonuclar[i];

                    // Model yoksa veya yüz tanındıysa yeşil, bilinmeyen yüz kırmızı
                    Color renk = sonuc == null || sonuc.TanindiMi ? Color.LimeGreen : Color.Red;

                    using (var kalem = new Pen(renk, 3f * olcek))
                        g.DrawRectangle(kalem, r.X, r.Y, r.Width, r.Height);

                    if (sonuc == null) continue;

                    string metin = sonuc.TanindiMi ? $"{sonuc.Etiket}  %{sonuc.GuvenYuzde}" : sonuc.Etiket;
                    SizeF boyut = g.MeasureString(metin, yazi);
                    float y = Math.Max(0, r.Y - boyut.Height - 2);

                    using (var zemin = new SolidBrush(renk))
                        g.FillRectangle(zemin, r.X, y, boyut.Width, boyut.Height);
                    g.DrawString(metin, yazi, Brushes.Black, r.X, y);
                }
            }
        }

        /// <summary>Sağdaki "Tanıma Sonucu" panelini günceller.</summary>
        private void SonucuGoster(RecognitionResult sonuc)
        {
            if (sonuc == null)
            {
                lblEtiket.Text = _tanima != null && _tanima.EgitildiMi ? "—" : "(model eğitilmedi)";
                lblEtiket.ForeColor = Color.DimGray;
                prgGuven.Value = 0;
                lblGuven.Text = "-";
                return;
            }

            lblEtiket.Text = sonuc.Etiket;
            lblEtiket.ForeColor = sonuc.TanindiMi ? Color.SeaGreen : Color.Firebrick;
            prgGuven.Value = sonuc.GuvenYuzde;
            lblGuven.Text = $"%{sonuc.GuvenYuzde}  (mesafe {sonuc.Mesafe:F0})";
        }

        // ---------------- Algılanan yüzleri kaydetme ----------------

        /// <summary>Ekrandaki tüm yüzleri renkli olarak KaydedilenYuzler klasörüne ayrı dosyalar halinde kaydeder.</summary>
        private void BtnYuzleriKaydet_Click(object sender, EventArgs e)
        {
            if (_sonRenkli == null || _sonYuzler.Length == 0) return;

            try
            {
                Directory.CreateDirectory(KayitKlasoru);
                string zaman = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                for (int i = 0; i < _sonYuzler.Length; i++)
                {
                    using (var yuz = new Mat(_sonRenkli, _sonYuzler[i]))
                    {
                        Cv2.ImEncode(".png", yuz, out byte[] veri);
                        File.WriteAllBytes(Path.Combine(KayitKlasoru, $"{zaman}_yuz{i + 1}.png"), veri);
                    }
                }

                var cevap = MessageBox.Show(
                    $"{_sonYuzler.Length} yüz kaydedildi:\n{KayitKlasoru}\n\nKlasör açılsın mı?",
                    "Yüzler Kaydedildi", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (cevap == DialogResult.Yes)
                    System.Diagnostics.Process.Start("explorer.exe", "\"" + KayitKlasoru + "\"");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Yüzler kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GoruntuGoster(Bitmap resim)
        {
            Image eski = picGoruntu.Image;
            picGoruntu.Image = resim;
            eski?.Dispose();
        }

        private void ButonlariGuncelle()
        {
            bool kameraAcik = _kamera.CalisiyorMu;
            btnKameraBaslat.Enabled = !kameraAcik && _algilayici != null;
            btnKameraDurdur.Enabled = kameraAcik;
            btnOrnekEkle.Enabled = _ornekler != null && _sonYuzler.Length > 0 && txtEtiket.Text.Trim().Length > 0;
            btnEtiketSil.Enabled = lstEtiketler.SelectedItem != null;
            btnYuzleriKaydet.Enabled = _sonYuzler.Length > 0;
            btnEgit.Enabled = _tanima != null && lstEtiketler.Items.Count >= FaceRecognizerService.EnAzEtiket;
        }

        private void DurumGoster(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            pnlDurum.BackColor = renk;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrKamera.Stop();
            _kamera.Dispose();
            _algilayici?.Dispose();
            _tanima?.Dispose();
            _sonGri?.Dispose();
            _sonRenkli?.Dispose();
            picGoruntu.Image?.Dispose();
        }
    }
}
