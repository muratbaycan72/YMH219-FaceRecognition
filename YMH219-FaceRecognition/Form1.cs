using System.Diagnostics;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Kullanıcı etkileşimini yönetir; tespit, tanıma ve kayıt sınıflarını bir araya getirir.
    public partial class Form1 : Form
    {
        private const string ModelDosyasi = "haarcascade_frontalface_default.xml";
        private const int ToplanacakOrnek = 10;
        private const int OrnekAraligi = 6;      // Her 6 karede bir örnek alınır.
        private const int BosKareSiniri = 40;

        private readonly OrnekDeposu _depo = new(OrnekDeposu.VarsayilanKlasor);
        private readonly YuzTaniyici _taniyici = new();
        private readonly KameraKaynagi _kamera = new();
        private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 50 };

        private YuzBulucu? _bulucu;
        private Mat? _sonKare;                    // Çizimsiz son görüntü
        private Rect[] _sonYuzler = Array.Empty<Rect>();
        private string _toplananAd = "";
        private int _kalanOrnek;
        private int _kareSayaci;
        private int _bosKare;

        public Form1()
        {
            InitializeComponent();
            _zamanlayici.Tick += Zamanlayici_Tick;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                _bulucu = new YuzBulucu(Path.Combine(AppContext.BaseDirectory, ModelDosyasi));
                KisileriYenile();
                ModeliEgit();
                DurumYaz("Hazır. Kamerayı başlatın veya bir görüntü seçin.");
            }
            catch (Exception ex)
            {
                DurumYaz("Yüz tespiti kullanılamıyor.");
                HataGoster("Uygulama başlatılırken model yüklenemedi.", ex);
            }

            ArayuzuGuncelle();
        }

        // ---------- Kamera ----------

        private void btnBaslat_Click(object? sender, EventArgs e)
        {
            DurumYaz("Kamera açılıyor...");
            lblDurum.Refresh();
            Cursor = Cursors.WaitCursor;

            try
            {
                _kamera.Ac();
                _bosKare = 0;
                _zamanlayici.Start();
                DurumYaz("● Kamera açık");
            }
            catch (Exception ex)
            {
                DurumYaz("Kamera açılamadı.");
                HataGoster("Kamera açılamadı. Bağlantıyı ve Windows kamera iznini kontrol edin.", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            ArayuzuGuncelle();
        }

        private void btnDurdur_Click(object? sender, EventArgs e)
        {
            KamerayiDurdur();
            DurumYaz("Kamera durduruldu.");
        }

        private void KamerayiDurdur()
        {
            _zamanlayici.Stop();
            _kamera.Kapat();

            // Yarıda kalan toplamada alınan örnekler de modele eklenir.
            if (_kalanOrnek > 0)
            {
                _kalanOrnek = 0;
                KisileriYenile();
                ModeliEgit();
                YenidenIsle();
            }

            ArayuzuGuncelle();
        }

        private void Zamanlayici_Tick(object? sender, EventArgs e)
        {
            try
            {
                using Mat kare = new();

                if (!_kamera.KareOku(kare))
                {
                    if (++_bosKare >= BosKareSiniri)
                    {
                        KamerayiDurdur();
                        DurumYaz("Kameradan görüntü alınamıyor.");
                        MessageBox.Show("Kameradan görüntü alınamıyor.", "Kamera",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                _bosKare = 0;
                KareIsle(kare);
                OrnekTopla();
            }
            catch (Exception ex)
            {
                _zamanlayici.Stop();
                _kalanOrnek = 0;
                _kamera.Kapat();
                ArayuzuGuncelle();
                DurumYaz("Kamera durduruldu.");
                HataGoster("Görüntü işlenirken hata oluştu.", ex);
            }
        }

        // ---------- Görüntü dosyası ----------

        private void btnGoruntuSec_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog pencere = new()
            {
                Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            KamerayiDurdur();

            try
            {
                using Mat resim = Cv2.ImDecode(File.ReadAllBytes(pencere.FileName), ImreadModes.Color);

                if (resim.Empty())
                    throw new InvalidDataException("Dosya görüntü olarak açılamadı.");

                // Büyük görüntüler en fazla 1280 piksele küçültülür.
                double oran = Math.Min(1.0, 1280.0 / Math.Max(resim.Width, resim.Height));
                if (oran < 1.0)
                    Cv2.Resize(resim, resim, new OpenCvSharp.Size(), oran, oran);

                KareIsle(resim);
                DurumYaz("Görüntü: " + Path.GetFileName(pencere.FileName));
            }
            catch (Exception ex)
            {
                DurumYaz("Görüntü açılamadı.");
                HataGoster("Görüntü açılamadı.", ex);
            }

            ArayuzuGuncelle();
        }

        // ---------- Tespit ve tanıma ----------

        // Yüzleri bulur, tanır ve sonucu görüntünün üzerine çizer.
        private void KareIsle(Mat kare)
        {
            if (_bulucu == null) return;

            using Mat gri = YuzBulucu.GriYap(kare);
            Rect[] yuzler = _bulucu.Bul(gri);

            Bitmap resim = BitmapeCevir(kare);
            List<string> satirlar = new();

            using (Graphics cizim = Graphics.FromImage(resim))
            {
                foreach (Rect alan in yuzler)
                {
                    using Mat yuz = YuzBulucu.Hazirla(gri, alan);
                    TanimaSonucu? sonuc = _taniyici.Tani(yuz, (double)numEsik.Value);

                    string yazi = sonuc == null ? "Yüz (kayıt yok)" : $"{sonuc.Ad} ({sonuc.Uzaklik:F0})";
                    Color renk = sonuc == null ? Color.Orange
                               : sonuc.Tanindi ? Color.LimeGreen : Color.Red;

                    YuzuCiz(cizim, resim.Width, alan, yazi, renk);
                    satirlar.Add(yazi);
                }
            }

            ResmiGoster(resim);

            lblSonuc.Text = yuzler.Length == 0
                ? "Yüz bulunamadı."
                : $"Bulunan yüz: {yuzler.Length}  →  {string.Join("  |  ", satirlar)}";

            // Örnek eklemek için görüntü ve yüz konumları saklanır.
            bool ilkKare = _sonKare == null;
            Mat kopya = kare.Clone();
            _sonKare?.Dispose();
            _sonKare = kopya;
            _sonYuzler = yuzler;

            if (ilkKare) ArayuzuGuncelle();   // Örnek Ekle düğmesi etkinleşir.
        }

        // Saklanan görüntüyü güncel model ve eşikle tekrar işler.
        private void YenidenIsle()
        {
            if (_sonKare == null || _kamera.Acik) return;

            try
            {
                using Mat kopya = _sonKare.Clone();
                KareIsle(kopya);
            }
            catch (Exception ex)
            {
                HataGoster("Görüntü işlenemedi.", ex);
            }
        }

        private static Bitmap BitmapeCevir(Mat kare)
        {
            Cv2.ImEncode(".bmp", kare, out byte[] veri);
            using MemoryStream akis = new(veri);
            using Bitmap gecici = new(akis);
            return new Bitmap(gecici);   // Akıştan bağımsız kopya
        }

        private static void YuzuCiz(Graphics cizim, int genislik, Rect alan, string yazi, Color renk)
        {
            using Pen kalem = new(renk, Math.Max(2, genislik / 250));
            using Font yaziTipi = new("Segoe UI", Math.Max(16, genislik / 40), FontStyle.Bold, GraphicsUnit.Pixel);
            using SolidBrush firca = new(renk);

            cizim.DrawRectangle(kalem, alan.X, alan.Y, alan.Width, alan.Height);

            SizeF boyut = cizim.MeasureString(yazi, yaziTipi);
            float yaziY = Math.Max(0, alan.Y - boyut.Height);

            cizim.FillRectangle(Brushes.Black, alan.X, yaziY, boyut.Width, boyut.Height);
            cizim.DrawString(yazi, yaziTipi, firca, alan.X, yaziY);
        }

        private void ResmiGoster(Bitmap resim)
        {
            Image? eski = picGoruntu.Image;
            picGoruntu.Image = resim;
            eski?.Dispose();
        }

        private void numEsik_ValueChanged(object? sender, EventArgs e) => YenidenIsle();

        // ---------- Örnek ekleme ve silme ----------

        private void btnOrnekEkle_Click(object? sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();

            if (!OrnekDeposu.AdGecerliMi(ad))
            {
                Uyar("Geçerli bir kişi adı yazın (en fazla 30 karakter; \\ / : * ? \" < > | kullanılamaz).");
                return;
            }

            if (!chkOnay.Checked)
            {
                Uyar("Örnek eklemek için kişinin gönüllü onayını işaretleyin.");
                return;
            }

            if (_kamera.Acik)
            {
                _toplananAd = ad;
                _kalanOrnek = ToplanacakOrnek;
                _kareSayaci = 0;
                DurumYaz($"{ad} için örnek toplanıyor. Başınızı hafifçe çevirin.");
                ArayuzuGuncelle();
                return;
            }

            if (_sonYuzler.Length != 1)
            {
                Uyar("Örnek eklemek için görüntüde tam olarak bir yüz olmalıdır.");
                return;
            }

            try
            {
                SonYuzuKaydet(ad);
                KisileriYenile();
                ModeliEgit();
                YenidenIsle();
                DurumYaz($"{ad} için 1 örnek eklendi.");
            }
            catch (Exception ex)
            {
                HataGoster("Örnek kaydedilemedi.", ex);
            }

            ArayuzuGuncelle();
        }

        // Kamera açıkken belirli aralıklarla örnek alır.
        private void OrnekTopla()
        {
            if (_kalanOrnek == 0 || ++_kareSayaci % OrnekAraligi != 0) return;

            if (_sonYuzler.Length != 1)
            {
                DurumYaz("Örnek için kamerada tek bir yüz görünmeli.");
                return;
            }

            SonYuzuKaydet(_toplananAd);
            _kalanOrnek--;
            DurumYaz($"{_toplananAd}: {ToplanacakOrnek - _kalanOrnek}/{ToplanacakOrnek} örnek alındı");

            if (_kalanOrnek == 0)
            {
                KisileriYenile();
                ModeliEgit();
                ArayuzuGuncelle();
                DurumYaz($"{_toplananAd} için {ToplanacakOrnek} örnek eklendi.");
            }
        }

        private void SonYuzuKaydet(string ad)
        {
            if (_sonKare == null || _sonYuzler.Length != 1) return;

            using Mat gri = YuzBulucu.GriYap(_sonKare);
            using Mat yuz = YuzBulucu.Hazirla(gri, _sonYuzler[0]);
            _depo.Kaydet(ad, yuz);
        }

        private void btnKisiSil_Click(object? sender, EventArgs e)
        {
            if (lstKisiler.SelectedItem is not KisiBilgisi kisi) return;

            DialogResult cevap = MessageBox.Show($"{kisi.Ad} adlı kişinin tüm örnekleri silinsin mi?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes) return;

            try
            {
                _depo.Sil(kisi.Ad);
                KisileriYenile();
                ModeliEgit();
                YenidenIsle();
                DurumYaz($"{kisi.Ad} silindi.");
            }
            catch (Exception ex)
            {
                HataGoster("Örnekler silinemedi.", ex);
            }

            ArayuzuGuncelle();
        }

        private void btnKlasor_Click(object? sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(_depo.Klasor);
                Process.Start(new ProcessStartInfo { FileName = _depo.Klasor, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                HataGoster("Klasör açılamadı.", ex);
            }
        }

        private void KisileriYenile()
        {
            lstKisiler.Items.Clear();

            foreach (KisiBilgisi kisi in _depo.Kisiler())
                lstKisiler.Items.Add(kisi);
        }

        private void ModeliEgit()
        {
            try
            {
                using EgitimVerisi veri = _depo.Yukle();
                _taniyici.Egit(veri);
            }
            catch (Exception ex)
            {
                HataGoster("Tanıma modeli eğitilemedi.", ex);
            }
        }

        private void lstKisiler_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstKisiler.SelectedItem is KisiBilgisi kisi)
                txtAd.Text = kisi.Ad;

            ArayuzuGuncelle();
        }

        // Ad değişince onay yeniden istenir.
        private void txtAd_TextChanged(object? sender, EventArgs e) => chkOnay.Checked = false;

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _zamanlayici.Dispose();
            _kamera.Dispose();
            _bulucu?.Dispose();
            _taniyici.Dispose();
            _sonKare?.Dispose();
            picGoruntu.Image?.Dispose();
            picGoruntu.Image = null;
        }

        // ---------- Yardımcı metotlar ----------

        private void ArayuzuGuncelle()
        {
            bool hazir = _bulucu != null;
            bool topluyor = _kalanOrnek > 0;

            btnBaslat.Enabled = hazir && !_kamera.Acik;
            btnDurdur.Enabled = _kamera.Acik;
            btnGoruntuSec.Enabled = hazir && !topluyor;
            btnOrnekEkle.Enabled = hazir && !topluyor && _sonKare != null;
            btnKisiSil.Enabled = !topluyor && lstKisiler.SelectedItem != null;
        }

        private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;

        private void Uyar(string mesaj) =>
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void HataGoster(string mesaj, Exception ex) =>
            MessageBox.Show($"{mesaj}\n\nAyrıntı: {ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
