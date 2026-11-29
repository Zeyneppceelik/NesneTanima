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

        // Ekranda gösterilen son görüntünün gri hali ve içindeki yüzler
        private Mat _sonGri;
        private Rect[] _sonYuzler = new Rect[0];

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
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                _ornekler = new SampleStore(OrnekKlasoru);
                EtiketListesiniYenile();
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
                EtiketListesiniYenile();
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

        // ---------------- Ortak görüntü işleme ----------------

        /// <summary>Görüntüdeki yüzleri bulur, dikdörtgen çizer ve PictureBox'ta gösterir.</summary>
        private void GoruntuyuIsle(Mat renkli)
        {
            _sonGri?.Dispose();
            _sonGri = FaceDetector.GriyeCevir(renkli);
            _sonYuzler = _algilayici.YuzleriBul(_sonGri);

            foreach (Rect yuz in _sonYuzler)
                Cv2.Rectangle(renkli, yuz, new Scalar(0, 200, 0), 2);

            lblYuzSayisi.Text = "Algılanan yüz sayısı: " + _sonYuzler.Length;
            GoruntuGoster(renkli);
            ButonlariGuncelle();
        }

        private void GoruntuGoster(Mat renkli)
        {
            Image eski = picGoruntu.Image;
            picGoruntu.Image = BitmapConverter.ToBitmap(renkli);
            eski?.Dispose();
        }

        private void ButonlariGuncelle()
        {
            bool kameraAcik = _kamera.CalisiyorMu;
            btnKameraBaslat.Enabled = !kameraAcik && _algilayici != null;
            btnKameraDurdur.Enabled = kameraAcik;
            btnOrnekEkle.Enabled = _ornekler != null && _sonYuzler.Length > 0 && txtEtiket.Text.Trim().Length > 0;
            btnEtiketSil.Enabled = lstEtiketler.SelectedItem != null;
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
            _sonGri?.Dispose();
            picGoruntu.Image?.Dispose();
        }
    }
}
