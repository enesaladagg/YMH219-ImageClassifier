# YMH219-ImageClassifier

**Öğrenci:** Enes ALADAĞ  ·  **Öğrenci No:** 250541128

ML.NET ile görüntü sınıflandırma yapan Windows Forms uygulaması. Etiketli klasörlerden MobileNetV2 transfer öğrenmesiyle model eğitir, seçilen veya sürüklenen görüntünün kategorisini ve güven skorunu gösterir.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 8.0 Windows Forms (`net8.0-windows`, x64)
- `Microsoft.ML` 4.0.3
- `Microsoft.ML.Vision` 4.0.3
- `SciSharp.TensorFlow.Redist` 2.3.1 (Microsoft.ML.Vision ile uyumlu sürüm)

## Veri Seti ve Eğitim Ortamı

| Bilgi | Değer |
|---|---|
| Kategori sayısı | 24, toplam 933 görüntü (kategori başına 33-40) |
| Bölme | `TrainTestSplit` ile yaklaşık %80 eğitim / %20 doğrulama (736 / 197) |
| Mimari | MobileNetV2 (transfer öğrenmesi) |
| Donanım | CPU: Intel Core i7-13700HX (GPU kullanılmadı) |
| Doğrulama başarımı | MicroAccuracy %98,5, MacroAccuracy %97,2 |
| Ayrı test | Eğitimde kullanılmayan 100 görüntüde 97 doğru (şekiller hariç 20 sınıf, sınıf başına 5) |
| Eğitim süresi | Yaklaşık 30 saniye (12 iş parçacığıyla; ağırlıklar önceden indirilmişken) |

| Grup | Kategoriler | Kaynak |
|---|---|---|
| Meyve | `Elma`, `Muz`, `Cilek` | [Fruits-360](https://github.com/fruits-360/fruits-360-100x100), Mihai Oltean, CC BY-SA 4.0 |
| Sebze | `Domates`, `Salatalik`, `Patates` | Fruits-360 |
| Hayvan | `Fil`, `Kelebek`, `Yunus`, `Panda` | [Caltech-101](https://data.caltech.edu/records/mzrjq-6wc02), CC BY 4.0 |
| Şekil | `Daire`, `Kare`, `Ucgen`, `Yildiz` | Uygulamanın demo veri seti üreticisi |
| Rakam | `Rakam-0` ... `Rakam-9` | Bilgisayardaki yazı tipleriyle üretilen basılı rakamlar |

Veri seti depoya eklenmez. Depodan yalnızca 4 şekil sınıfı uygulama içinden yeniden üretilebilir; diğer sınıflar için görüntüleri yukarıdaki kaynaklardan `Dataset/` altına koymak gerekir. Ekran görüntülerinde bu kaynaklardan örnek görüntüler yer alır.

Fruits-360 görüntüleri aynı nesnenin farklı açılardan, düz beyaz zeminde çekimleridir; bu yüzden skorlar günlük hayattaki fotoğraflar için iyimserdir. Doğrulama kümesi eğitim sırasında erken durdurma için de kullanılır. Her eğitimden sonra ayrıntılar `Models/model_metadata.json` dosyasına yazılır.

## Kurulum ve Çalıştırma

Gereksinimler: 64 bit Windows, .NET 8 SDK (veya Visual Studio 2022, ".NET masaüstü geliştirme" iş yükü), ilk eğitim için internet bağlantısı.

1. Depoyu klonlayın ve `YMH219-ImageClassifier.csproj` dosyasını Visual Studio ile açıp **F5**'e basın. Komut satırından:

   ```powershell
   dotnet run
   ```

2. **Hazır Demo Veri Seti Oluştur (4 Kategori)** düğmesine basın.
3. **Modeli Eğit** düğmesine basın.
4. **Resim Seç...** ile bir görüntü açın veya önizleme alanına sürükleyip bırakın.

Kendi verinizle eğitmek için her kategoriye bir alt klasör açın (en az 3 kategori, her birinde en az 5 görüntü; iyi sonuç için onlarca önerilir) ve **Veri Seti Klasörü Seç...** ile ana klasörü gösterin:

```
Dataset/
  Kedi/   kedi1.jpg ...
  Kopek/  kopek1.jpg ...
  Kus/    kus1.jpg ...
```

Demo veri seti ile kendi klasörleriniz aynı `Dataset/` altında durursa hepsi birlikte eğitilir.

## Temel Özellikler

- Kodla eğitim; eğitim/doğrulama bölmesi, MicroAccuracy ve MacroAccuracy hesabı
- Tekli tahmin, `PictureBox` önizleme, sürükle-bırak, `% Güven`
- Görüntü bilgisi: çözünürlük, dosya boyutu, biçim, tahmin süresi (ms)
- Tüm sınıfların olasılıklarını gösteren GDI+ çubuk grafik
- Görüntünün baskın rengi (modelden bağımsız, piksellerden hesaplanır)
- Güven %60'ın altındaysa veya ilk iki sınıf farkı %15'ten azsa **Düşük Güven / Kararsız Tahmin** uyarısı
- İlerleme çubuğu ve iptal destekli klasör toplu taraması (küçük önizlemeli tablo)
- CSV / JSON denetim raporu
- Thread-safe tahmin motoru; yeniden eğitimde model uygulama kapanmadan yenilenir
- Bozuk resim, boş veri seti, eksik veya bozuk model için Türkçe uyarılar

## Proje Yapısı

| Klasör | İçerik |
|---|---|
| `Models/` | Veri sınıfları (girdi, çıktı, tahmin özeti, model bilgisi) |
| `Interfaces/` | `IModelTrainerService`, `IImagePredictionService` |
| `Services/` | Eğitim, tahmin, demo veri üretimi, toplu tarama, rapor, görüntü okuma |
| `UI/` | `MainForm`, `ConfidenceChartPanel`, tema |

## Ekran Görüntüleri

### Tekli tahmin
![Tekli tahmin](docs/screenshots/01-tekli-tahmin.png)

### Klasör toplu tarama
![Toplu tarama](docs/screenshots/02-toplu-tarama.png)

### Kararsız tahmin uyarısı
![Kararsız tahmin](docs/screenshots/03-kararsiz.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca öğrendiği sınıflar arasından seçim yapar; ilgisiz bir görüntüye de yüksek güvenle etiket verebilir.
- Çizim tarzındaki bazı görüntüler karışabilir (testte bir kelebek çizimi `Rakam-8` olarak tanındı).
- Rakam tanıma basılı rakamlar içindir; el yazısıyla eğitilmedi.
- Baskın renk, karmaşık arka planlı fotoğraflarda yanıltıcı olabilir.
- Eğitim başladıktan sonra iptal edilemez.
- İlk eğitimde ML.NET, MobileNetV2 ağırlıklarını internetten indirir.
- Yalnızca 64 bit Windows ve CPU ile denenmiştir.
- Toplu tarama alt klasörlere inmez.
- TensorFlow, Türkçe karakter içeren yollarda sorun çıkarabildiği için geçici eğitim dosyaları gerektiğinde `C:\ProgramData\YMH219ImageClassifier` altında oluşturulur ve eğitim sonunda silinir.
- `Dataset/` ve eğitilen model depoya eklenmez; uygulamadan yeniden üretilir.

---

**Ders:** YMH 219 – Nesne Tabanlı Programlama  ·  **Öğrenci:** Enes ALADAĞ  ·  **Öğrenci No:** 250541128
