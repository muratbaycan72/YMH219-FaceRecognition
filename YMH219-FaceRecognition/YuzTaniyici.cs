using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    // Uzaklık küçüldükçe yüz, kayıtlı örneğe daha çok benzer.
    public record TanimaSonucu(string Ad, double Uzaklik, bool Tanindi);

    // LBPH (Local Binary Patterns Histograms) yöntemi ile yüz tanıma.
    public class YuzTaniyici : IDisposable
    {
        private LBPHFaceRecognizer? _model;
        private List<string> _adlar = new();

        // Model, kayıtlı örneklerden her seferinde yeniden eğitilir.
        public void Egit(EgitimVerisi veri)
        {
            _model?.Dispose();
            _model = null;

            if (veri.Yuzler.Count == 0) return;

            LBPHFaceRecognizer model = LBPHFaceRecognizer.Create();
            model.Train(veri.Yuzler, veri.Kimlikler);

            _adlar = veri.Adlar.ToList();
            _model = model;
        }

        // Kayıtlı örnek yoksa null döner.
        public TanimaSonucu? Tani(Mat yuz, double esik)
        {
            if (_model == null) return null;

            _model.Predict(yuz, out int kimlik, out double uzaklik);

            // En yakın örnek bile eşikten uzaksa kişi tanınmamış sayılır.
            bool tanindi = kimlik >= 0 && kimlik < _adlar.Count && uzaklik <= esik;

            return new TanimaSonucu(tanindi ? _adlar[kimlik] : "Bilinmiyor", uzaklik, tanindi);
        }

        public void Dispose()
        {
            _model?.Dispose();
            _model = null;
        }
    }
}
