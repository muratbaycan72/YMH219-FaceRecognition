using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Listede gösterilen kişi bilgisi.
    public record KisiBilgisi(string Ad, int OrnekSayisi)
    {
        public override string ToString() => $"{Ad} ({OrnekSayisi} örnek)";
    }

    // Eğitimde kullanılan yüzler. Kimlik numarası, Adlar listesindeki sıradır.
    public class EgitimVerisi : IDisposable
    {
        public List<Mat> Yuzler { get; } = new();
        public List<int> Kimlikler { get; } = new();
        public List<string> Adlar { get; } = new();

        public void Dispose()
        {
            foreach (Mat yuz in Yuzler)
                yuz.Dispose();

            Yuzler.Clear();
        }
    }

    // Yüz örneklerini yalnızca bu bilgisayarda saklar: her kişi için bir klasör.
    public class OrnekDeposu
    {
        // %AppData%\YMH219-FaceRecognition\Ornekler
        public static string VarsayilanKlasor => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-FaceRecognition", "Ornekler");

        public string Klasor { get; }

        public OrnekDeposu(string klasor)
        {
            Klasor = klasor;
        }

        // Ad, klasör adı olarak kullanılabilir olmalıdır.
        public static bool AdGecerliMi(string ad) =>
            !string.IsNullOrWhiteSpace(ad) &&
            ad.Length <= 30 &&
            ad.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
            !ad.EndsWith('.');

        public void Kaydet(string ad, Mat yuz)
        {
            if (!AdGecerliMi(ad))
                throw new ArgumentException("Geçersiz kişi adı.", nameof(ad));

            string kisiKlasoru = Path.Combine(Klasor, ad);
            Directory.CreateDirectory(kisiKlasoru);

            // Türkçe karakterli yollar için görüntü bellekte kodlanıp .NET ile yazılır.
            Cv2.ImEncode(".png", yuz, out byte[] veri);
            File.WriteAllBytes(Path.Combine(kisiKlasoru, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}.png"), veri);
        }

        public List<KisiBilgisi> Kisiler()
        {
            if (!Directory.Exists(Klasor))
                return new List<KisiBilgisi>();

            return Directory.GetDirectories(Klasor)
                .Select(k => new KisiBilgisi(Path.GetFileName(k), Directory.GetFiles(k, "*.png").Length))
                .Where(k => k.OrnekSayisi > 0)
                .OrderBy(k => k.Ad)
                .ToList();
        }

        public EgitimVerisi Yukle()
        {
            EgitimVerisi veri = new();

            foreach (KisiBilgisi kisi in Kisiler())
            {
                int kimlik = veri.Adlar.Count;
                veri.Adlar.Add(kisi.Ad);

                foreach (string dosya in Directory.GetFiles(Path.Combine(Klasor, kisi.Ad), "*.png"))
                {
                    Mat yuz = Cv2.ImDecode(File.ReadAllBytes(dosya), ImreadModes.Grayscale);

                    if (yuz.Empty())   // Bozuk dosya atlanır.
                    {
                        yuz.Dispose();
                        continue;
                    }

                    veri.Yuzler.Add(yuz);
                    veri.Kimlikler.Add(kimlik);
                }
            }

            return veri;
        }

        public void Sil(string ad)
        {
            if (!AdGecerliMi(ad)) return;

            string kisiKlasoru = Path.Combine(Klasor, ad);
            if (Directory.Exists(kisiKlasoru))
                Directory.Delete(kisiKlasoru, recursive: true);
        }
    }
}
