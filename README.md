# YMH219 Yüz Tanıma Uygulaması

Web kamerasından veya seçilen bir görüntüden yüzleri bulan ve yerel olarak eklenen örneklerle tanıma yapan Windows Forms uygulaması.

## Öğrenci
- Ad Soyad: **(Murat Baycan)**
- Öğrenci No: **(240541022)**

## Kullanılan Teknolojiler / NuGet Paketleri
- C#, .NET 10 (Windows Forms)
- OpenCvSharp4 4.13.0.20260627
- OpenCvSharp4.runtime.win 4.13.0.20260627
- Yüz tespiti: Haar Cascade (`haarcascade_frontalface_default.xml`, OpenCV projesinden; lisans bilgisi dosyanın başındadır)
- Yüz tanıma: LBPH (Local Binary Patterns Histograms)

## Kurulum ve Çalıştırma
1. Depoyu klonlayın.
2. `.slnx` dosyasını Visual Studio ile açın ve `F5` ile çalıştırın (NuGet paketleri internetten indirilir).

Gereksinimler: 64 bit Windows 10/11. Kamera özelliği için web kamerası ve Windows kamera izni gerekir.

## Kullanım
1. **Kamerayı Başlat** veya **Görüntü Seç** ile görüntü alın.
2. Kişi adını yazın, onay kutusunu işaretleyin ve **Örnek Ekle**'ye basın.
   Kamera açıkken 10 örnek alınır; görüntü dosyasında 1 örnek eklenir.
3. Tanınan kişinin adı ve uzaklık değeri yüzün üzerinde gösterilir.

## Temel Özellikler
- Kamera Başlat/Durdur ve görüntü dosyası seçme
- Birden fazla yüzü dikdörtgenle işaretleme
- Kişi ekleme, listeleme ve silme; yüz örneklerini klasöre kaydetme
- Tahmin edilen etiket ve uzaklık (güven) değeri, ayarlanabilir tanıma eşiği
- Kamera veya model dosyası bulunamadığında hata mesajı

## Sınıf Yapısı
- `YuzBulucu`: yüz tespiti ve ön işleme
- `OrnekDeposu`: örneklerin kaydedilmesi, yüklenmesi, silinmesi
- `YuzTaniyici`: modelin eğitilmesi ve tahmin
- `KameraKaynagi`: kamera işlemleri
- `Form1`: arayüz

## Gizlilik
Bu çalışma yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmalıdır. Örnekler
`%AppData%\YMH219-FaceRecognition\Ornekler` klasöründe tutulur; depoya veya ağa gönderilmez.
İzinsiz kimlik takibi, gizli görüntü toplama veya kişileri uzaktan izleme amacıyla kullanılamaz.

## Ekran Görüntüleri
![Yüz tanıma](screenshots/tanima.png)
![Örnek ekleme](screenshots/ornek.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Gösterilen sayı yüzde değil uzaklıktır: küçük değer daha yüksek benzerlik demektir.
- Uygun eşik ışığa, kameraya ve örnek sayısına göre değişir.
- Haar Cascade önden görünen yüzlerde iyi çalışır; yan veya eğik yüzleri kaçırabilir.
- LBPH güvenlik amaçlı kimlik doğrulama için yeterli değildir.
