using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Web kamerasını açar, kare okur ve kapatır.
    public class KameraKaynagi : IDisposable
    {
        private VideoCapture? _yakalama;

        public bool Acik => _yakalama != null;

        public void Ac(int kameraNo = 0)
        {
            Kapat();

            // Önce DirectShow, açılamazsa varsayılan sürücü denenir.
            VideoCapture yakalama = new(kameraNo, VideoCaptureAPIs.DSHOW);
            if (!yakalama.IsOpened())
            {
                yakalama.Dispose();
                yakalama = new VideoCapture(kameraNo);
            }

            if (!yakalama.IsOpened())
            {
                yakalama.Dispose();
                throw new InvalidOperationException(
                    "Kamera bulunamadı veya başka bir uygulama tarafından kullanılıyor.");
            }

            yakalama.FrameWidth = 640;
            yakalama.FrameHeight = 480;
            _yakalama = yakalama;
        }

        public bool KareOku(Mat hedef) =>
            _yakalama != null && _yakalama.Read(hedef) && !hedef.Empty();

        public void Kapat()
        {
            _yakalama?.Dispose();
            _yakalama = null;
        }

        public void Dispose() => Kapat();
    }
}
