using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ImageClassifier.Services;

/// <summary>GDI+ ile dört şekil sınıfından oluşan, çeşitlendirilmiş demo veri seti üretir.</summary>
public sealed class SyntheticDatasetGenerator
{
    public const int ImagesPerCategory = 35;

    public static readonly IReadOnlyList<string> Categories = new[] { "Daire", "Kare", "Ucgen", "Yildiz" };

    private const int Size = ImageFileLoader.ModelInputSize;

    public Task<int> GenerateAsync(string datasetDirectory, IProgress<string>? progress = null) =>
        Task.Run(() => Generate(datasetDirectory, progress));

    /// <summary>Yalnızca kendi "demo_*.jpg" dosyalarını yazar; kullanıcının fotoğraflarına dokunmaz.</summary>
    private static int Generate(string datasetDirectory, IProgress<string>? progress)
    {
        var random = new Random(219);
        var count = 0;

        foreach (var category in Categories)
        {
            var directory = Path.Combine(datasetDirectory, category);
            Directory.CreateDirectory(directory);

            for (var i = 1; i <= ImagesPerCategory; i++)
            {
                using var bitmap = Draw(category, random);
                bitmap.Save(Path.Combine(directory, $"demo_{i:D3}.jpg"), ImageFormat.Jpeg);
                count++;
            }

            progress?.Report($"{category}: {ImagesPerCategory} görüntü üretildi.");
        }

        return count;
    }

    private static Bitmap Draw(string category, Random random)
    {
        var bitmap = new Bitmap(Size, Size, PixelFormat.Format24bppRgb);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Arka plan ve şekil rengi: biri açık, diğeri koyu olacak şekilde zıtlık korunur.
        var lightBackground = random.Next(2) == 0;
        var background = RandomColor(random, lightBackground ? 170 : 10, lightBackground ? 245 : 90);
        var foreground = RandomColor(random, lightBackground ? 10 : 150, lightBackground ? 120 : 255);

        // Işık varyasyonu: açılı renk geçişi.
        using (var brush = new LinearGradientBrush(
                   new Rectangle(0, 0, Size, Size), background, Shade(background, random.Next(-45, 46)), random.Next(360)))
        {
            g.FillRectangle(brush, 0, 0, Size, Size);
        }

        // Konum, ölçek ve açı varyasyonu.
        var radius = random.Next(50, 92);
        g.TranslateTransform(Size / 2 + random.Next(-22, 23), Size / 2 + random.Next(-22, 23));
        g.RotateTransform(random.Next(360));

        using (var fill = new SolidBrush(foreground))
        {
            switch (category)
            {
                case "Daire":
                    g.FillEllipse(fill, -radius, -radius, radius * 2, radius * 2);
                    break;
                case "Kare":
                    var half = radius * 0.8f;
                    g.FillRectangle(fill, -half, -half, half * 2, half * 2);
                    break;
                case "Ucgen":
                    g.FillPolygon(fill, Polygon(3, radius, radius));
                    break;
                default:
                    g.FillPolygon(fill, Polygon(10, radius, radius * 0.45f));
                    break;
            }
        }

        g.ResetTransform();
        AddNoise(g, random);
        return bitmap;
    }

    // Köşeleri dönüşümlü olarak dış ve iç yarıçapa yerleştirir (yıldız için farklı, üçgen için aynı).
    private static PointF[] Polygon(int points, float outer, float inner)
    {
        var result = new PointF[points];
        for (var i = 0; i < points; i++)
        {
            var angle = -Math.PI / 2 + i * 2 * Math.PI / points;
            var r = i % 2 == 0 ? outer : inner;
            result[i] = new PointF((float)(r * Math.Cos(angle)), (float)(r * Math.Sin(angle)));
        }

        return result;
    }

    private static void AddNoise(Graphics g, Random random)
    {
        var dots = random.Next(300, 1200);
        for (var i = 0; i < dots; i++)
        {
            var gray = random.Next(256);
            using var brush = new SolidBrush(Color.FromArgb(random.Next(30, 110), gray, gray, gray));
            g.FillRectangle(brush, random.Next(Size), random.Next(Size), 2, 2);
        }
    }

    private static Color RandomColor(Random random, int min, int max) =>
        Color.FromArgb(random.Next(min, max + 1), random.Next(min, max + 1), random.Next(min, max + 1));

    private static Color Shade(Color color, int delta) =>
        Color.FromArgb(
            Math.Clamp(color.R + delta, 0, 255),
            Math.Clamp(color.G + delta, 0, 255),
            Math.Clamp(color.B + delta, 0, 255));
}
