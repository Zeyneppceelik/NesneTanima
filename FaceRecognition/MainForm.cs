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

        private readonly CameraService _kamera = new CameraService();
        private FaceDetector _algilayici;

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
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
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
