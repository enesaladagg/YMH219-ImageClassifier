# YMH219-ImageClassifier

**Öğrenci:** Enes ALADAĞ  ·  **Öğrenci No:** 250541128

ML.NET ile görüntü sınıflandırma yapan Windows Forms uygulaması. Etiketli klasörlerden MobileNetV2 transfer öğrenmesiyle model eğitir, verilen görüntünün kategorisini ve güven skorunu gösterir; uygulama içinden yeni nesne öğretilebilir.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 8.0 Windows Forms (`net8.0-windows`, x64)
- `Microsoft.ML` 4.0.3
- `Microsoft.ML.Vision` 4.0.3
- `SciSharp.TensorFlow.Redist` 2.3.1 (Microsoft.ML.Vision ile uyumlu sürüm)

## Veri Seti ve Eğitim Ortamı

| Bilgi | Değer |
|---|---|
| Kategori sayısı | 33, toplam 1254 görüntü |
| Bölme | `TrainTestSplit` ile yaklaşık %80 eğitim / %20 doğrulama (992 / 262) |
| Mimari | MobileNetV2 (transfer öğrenmesi) |
| Donanım | CPU: Intel Core i7-13700HX (GPU kullanılmadı) |
| Doğrulama başarımı | MicroAccuracy %94,3, MacroAccuracy %95,3 |
| Ayrı test | Eğitimde kullanılmayan 140 görüntüde 134 doğru (28 sınıf, sınıf başına 5) |
| Eğitim süresi | Yaklaşık 40 saniye (ağırlıklar önceden indirilmişken) |

| Grup | Kategoriler | Kaynak |
|---|---|---|
| Meyve | `Elma`, `Muz`, `Cilek` | [Fruits-360](https://github.com/fruits-360/fruits-360-100x100), Mihai Oltean, CC BY-SA 4.0 |
| Sebze | `Domates`, `Salatalik`, `Patates` | Fruits-360 |
| Hayvan | `Fil`, `Kelebek`, `Yunus`, `Panda` | [Caltech-101](https://data.caltech.edu/records/mzrjq-6wc02), CC BY 4.0 |
| Günlük eşya | `Fincan`, `Sandalye`, `Laptop`, `Saat`, `Telefon`, `Makas`, `Semsiye`, `Top` | Caltech-101 |
| Şekil | `Daire`, `Kare`, `Ucgen`, `Yildiz` | Uygulamanın demo veri seti üreticisi |
| Rakam | `Rakam-0` ... `Rakam-9` | Bilgisayardaki yazı tipleriyle üretilen basılı rakamlar |
| Sonradan öğretilen | `Maymun` (7 görüntü) | "Nesne Öğret" ile eklendi |

Veri seti ve eğitilen model depoya eklenmez. Depodan yalnızca 4 şekil sınıfı uygulama içinden yeniden üretilebilir; diğerleri için görüntüleri `Dataset/` altına koymak veya "Nesne Öğret" ile eklemek gerekir. Ekran görüntülerinde yukarıdaki kaynaklardan örnek görüntüler yer alır.

Fruits-360 görüntüleri aynı nesnenin farklı açılardan, düz beyaz zeminde çekimleridir; bu yüzden skorlar günlük hayattaki fotoğraflar için iyimserdir. Doğrulama kümesi eğitim sırasında erken durdurma için de kullanılır. Her eğitimden sonra ayrıntılar `Models/model_metadata.json` dosyasına yazılır.

## Kurulum ve Çalıştırma

Gereksinimler: 64 bit Windows, .NET 8 SDK (veya Visual Studio 2022, ".NET masaüstü geliştirme" iş yükü), ilk eğitim için internet bağlantısı. TensorFlow kütüphanesi büyük olduğu için derlenmiş klasör yaklaşık 800 MB yer kaplar.

1. Depoyu klonlayın ve `YMH219-ImageClassifier.sln` dosyasını Visual Studio ile açıp **F5**'e basın. Komut satırından:

   ```powershell
   dotnet run
   ```

2. **Öğret ve Eğit** sekmesinde **Hazır Demo Veri Seti Oluştur (4 Kategori)**, ardından **Modeli Eğit** düğmesine basın.
3. **Tanı** sekmesinde **Resim Seç...**, sürükle-bırak veya **Ctrl+V** ile bir görüntü verin.

**Yeni nesne öğretmek:** **Nesne Öğret** → ad yazın → fotoğraf ekleyin veya kopyaladığınız resimleri yapıştırın (en az 5, öneri 20+) → **Kaydet ve Eğit**.

Klasörle eğitmek için her kategoriye bir alt klasör açın (en az 3 kategori):

```
Dataset/
  Kedi/   kedi1.jpg ...
  Kopek/  kopek1.jpg ...
  Kus/    kus1.jpg ...
```

## Temel Özellikler

- Kodla eğitim; eğitim/doğrulama bölmesi, MicroAccuracy ve MacroAccuracy hesabı
- Uygulama içinden yeni nesne öğretme (dosyadan veya panodan)
- Tekli tahmin, `PictureBox` önizleme, sürükle-bırak, panodan yapıştırma, `% Güven`
- Son tahminlerin küçük resim şeridi, görüntü bilgisi ve tahmin süresi
- Sınıf olasılıklarını gösteren animasyonlu GDI+ çubuk grafik (ilk 5 veya tümü)
- Görüntünün baskın rengi (modelden bağımsız, piksellerden hesaplanır)
- Güven %60'ın altındaysa veya ilk iki sınıf farkı %15'ten azsa **Düşük Güven / Kararsız Tahmin** uyarısı ve "bunu öğret" önerisi
- İlerleme çubuğu ve iptal destekli klasör toplu taraması; satıra çift tıklayınca büyük görünüm
- CSV / JSON denetim raporu
- Thread-safe tahmin motoru; yeniden eğitimde model uygulama kapanmadan yenilenir
- Bozuk resim, boş veri seti, eksik veya bozuk model için Türkçe uyarılar
- Sekmeli arayüz, açık ve koyu tema (seçim hatırlanır), temaya uyan başlık çubuğu
- Eğitim sırasında durum katmanı ve bitiş bildirimi

## Proje Yapısı

| Klasör | İçerik |
|---|---|
| `Models/` | Veri sınıfları (girdi, çıktı, tahmin özeti, model bilgisi) |
| `Interfaces/` | `IModelTrainerService`, `IImagePredictionService` |
| `Services/` | Eğitim, tahmin, veri seti, demo veri üretimi, toplu tarama, rapor, renk, görüntü okuma |
| `UI/` | `MainForm`, `TeachForm`, grafik, tema |
| `UI/Controls/` | Özel animasyonlu kontroller |

## Ekran Görüntüleri

### Tanı
![Tanı](docs/screenshots/01-tani.png)

### Toplu tarama
![Toplu tarama](docs/screenshots/02-toplu-tarama.png)

### Öğret ve eğit
![Öğret ve eğit](docs/screenshots/03-ogret-egit.png)

### Nesne öğretme
![Nesne öğretme](docs/screenshots/05-nesne-ogret.png)

### Kararsız tahmin uyarısı
![Kararsız tahmin](docs/screenshots/04-kararsiz-tahmin.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca öğrendiği sınıflar arasından seçim yapar; ilgisiz bir görüntüye de yüksek güvenle etiket verebilir.
- Az görüntüyle öğretilen nesneler güvenilir tanınmayabilir.
- Çizim tarzındaki bazı görüntüler karışabilir.
- Rakam tanıma basılı rakamlar içindir; el yazısıyla eğitilmedi.
- Baskın renk, karmaşık arka planlı fotoğraflarda yanıltıcı olabilir.
- Eğitim başladıktan sonra iptal edilemez. Eğitim sırasında işlem önceliği düşürülür.
- İlk eğitimde ML.NET, MobileNetV2 ağırlıklarını internetten indirir.
- Yalnızca 64 bit Windows ve CPU ile denenmiştir.
- Toplu tarama alt klasörlere inmez.
- TensorFlow, Türkçe karakter içeren yollarda sorun çıkarabildiği için geçici eğitim dosyaları gerektiğinde `C:\ProgramData\YMH219ImageClassifier` altında oluşturulur ve eğitim sonunda silinir.

---

**Ders:** YMH 219 – Nesne Tabanlı Programlama  ·  **Öğrenci:** Enes ALADAĞ  ·  **Öğrenci No:** 250541128
