using System;
using OpenCvSharp;

namespace FaceRecognition
{
    /// <summary>
    /// Bilgisayar kamerasını açar, kapatır ve kare (frame) okur.
    /// </summary>
    public sealed class CameraService : IDisposable
    {
        private VideoCapture _capture;

        public bool CalisiyorMu => _capture != null && _capture.IsOpened();

        /// <summary>
        /// Verilen numaradaki kamerayı açar.
        /// Kamera bulunamazsa veya başka bir uygulama kullanıyorsa InvalidOperationException fırlatır.
        /// </summary>
        public void Baslat(int kameraNo = 0)
        {
            if (CalisiyorMu) return;

            // DirectShow, Windows'ta kameranın daha hızlı açılmasını sağlar
            _capture = new VideoCapture(kameraNo, VideoCaptureAPIs.DSHOW);

            if (!_capture.IsOpened())
            {
                Durdur();
                throw new InvalidOperationException(
                    "Kamera açılamadı.\n\n" +
                    "• Bilgisayarda kamera takılı olduğundan emin olun.\n" +
                    "• Kamera başka bir uygulama tarafından kullanılıyor olabilir.\n" +
                    "• Ayarlar → Gizlilik ve güvenlik → Kamera bölümünden masaüstü uygulamalarına izin verin.");
            }

            _capture.FrameWidth = 640;
            _capture.FrameHeight = 480;
        }

        /// <summary>Kameradan bir kare okur. Okunamazsa null döner (çağıran Dispose etmelidir).</summary>
        public Mat KareOku()
        {
            if (!CalisiyorMu) return null;

            var kare = new Mat();
            if (!_capture.Read(kare) || kare.Empty())
            {
                kare.Dispose();
                return null;
            }
            return kare;
        }

        public void Durdur()
        {
            if (_capture == null) return;
            _capture.Release();
            _capture.Dispose();
            _capture = null;
        }

        public void Dispose() => Durdur();
    }
}
