# YMH219-ImageClassifier

ML.NET kullanılarak geliştirilmiş, etiketli bir görüntü veri seti üzerinde model eğiten ve seçilen görüntülerin hangi kategoriye ait olduğunu güven skoruyla birlikte tahmin eden bir Windows Forms uygulamasıdır.

## Veri Seti ve Eğitim Ortamı

- **Veri Seti:** Yerel bilgisayarda oluşturulan 2 kategorili etiketli görüntü veri seti (`Kedi` ve `Kopek` sınıfları)
- **Eğitim Ortamı:** Yerel Bilgisayar (Local CPU)
- **Model Mimarisi:** MobileNetV2 Transfer Learning (20 Epoch)

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- NuGet paketleri: **Microsoft.ML**, **Microsoft.ML.Vision**, **Microsoft.ML.ImageAnalytics**, **SciSharp.TensorFlow.Redist**
- Visual Studio, Git ve GitHub

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/amr-mohammed-dev/YMH219-ImageClassifier.git`
2. `YMH219-ImageClassifier.slnx` dosyasını Visual Studio ile açın (NuGet paketleri otomatik geri yüklenir).
3. **Start (▶)** düğmesine basarak uygulamayı çalıştırın.
4. **1. Veri Seti Seç ve Modeli Eğit** düğmesine tıklayarak kategori klasörlerinin bulunduğu ana veri seti klasörünü seçin ve eğitimin tamamlanmasını bekleyin.
5. **2. Görüntü Seç ve Sınıflandır** düğmesine basarak herhangi bir resmi seçin ve tahmin sonucunu görüntüleyin.

## Temel Özellikler

- Seçilen kategori klasörlerine göre ML.NET ile model eğitimi ve eğitilen modelin `.zip` (`imageModel.zip`) formatında yerel diske kaydedilmesi
- Kullanıcının seçtiği görüntünün uygulama arayüzünde (`PictureBox`) gösterilmesi
- Tahmin edilen kategorinin ve en yüksek güven skorunun (%) arayüzde gösterilmesi
- Tüm sınıflara ait olasılık dağılımının liste halinde sunulması
- Eksik model dosyası, yetersiz veri seti veya geçersiz görüntü seçimlerinde kullanıcıya hata bildirimi

## Ekran Görüntüleri

![Kategori 1 sınıflandırma sonucu](screenshot1.png)

![Kategori 2 sınıflandırma sonucu](screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Sınıflandırma doğruluğu, eğitim için kullanılan veri setindeki görüntü sayısına, çeşitliliğine ve görüntü kalitesine bağlıdır.
- Eğitim işlemi yerel CPU üzerinde gerçekleştirildiği için büyük veri setlerinde işlem süresi uzayabilir.

## Öğrenci Bilgileri

**Ad Soyad:** Amr Mohammed

**Öğrenci Numarası:** 240541612
