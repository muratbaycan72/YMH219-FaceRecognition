using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Haar Cascade modeli ile görüntüdeki yüzleri bulur.
    public class YuzBulucu : IDisposable
    {
        public const int OrnekBoyutu = 200;   // Tanımada kullanılan kare yüz boyutu

        private readonly CascadeClassifier _siniflandirici;

        public YuzBulucu(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException("Model dosyası bulunamadı: " + modelYolu, modelYolu);

            _siniflandirici = new CascadeClassifier(modelYolu);

            if (_siniflandirici.Empty())
            {
                _siniflandirici.Dispose();
                throw new InvalidDataException("Model dosyası okunamadı: " + modelYolu);
            }
        }

        // Bulunan her yüz için bir dikdörtgen döndürür.
        public Rect[] Bul(Mat gri)
        {
            using Mat dengeli = new();
            Cv2.EqualizeHist(gri, dengeli);   // Işık farklarını azaltır.

            return _siniflandirici.DetectMultiScale(
                dengeli,
                scaleFactor: 1.1,
                minNeighbors: 5,
                minSize: new OpenCvSharp.Size(60, 60));
        }

        public static Mat GriYap(Mat renkli)
        {
            Mat gri = new();
            Cv2.CvtColor(renkli, gri, ColorConversionCodes.BGR2GRAY);
            return gri;
        }

        // Yüz bölgesini keser, sabit boyuta getirir ve parlaklığını dengeler.
        public static Mat Hazirla(Mat gri, Rect alan)
        {
            using Mat kesit = new(gri, alan);
            Mat yuz = new();
            Cv2.Resize(kesit, yuz, new OpenCvSharp.Size(OrnekBoyutu, OrnekBoyutu));
            Cv2.EqualizeHist(yuz, yuz);
            return yuz;
        }

        public void Dispose() => _siniflandirici.Dispose();
    }
}
