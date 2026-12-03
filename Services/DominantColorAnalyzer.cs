using System.Drawing.Drawing2D;

namespace ImageClassifier.Services;

/// <summary>
/// Görüntünün baskın rengini piksellerden bulur (makine öğrenmesi kullanmaz).
/// Kenar renginden arka plan tahmin edilir ve ortadaki piksellere daha çok ağırlık verilir.
/// </summary>
public static class DominantColorAnalyzer
{
    private const int Size = 64;
    private const int BackgroundDistance = 45;
    private const double MinimumForegroundShare = 0.05;

    public static string Analyze(Bitmap image)
    {
        using var small = new Bitmap(Size, Size);
        using (var g = Graphics.FromImage(small))
        {
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(image, 0, 0, Size, Size);
        }

        var background = BorderColor(small);
        var foreground = new Dictionary<string, double>();
        var all = new Dictionary<string, double>();
        var foregroundCount = 0;

        for (var y = 0; y < Size; y++)
        {
            for (var x = 0; x < Size; x++)
            {
                var color = small.GetPixel(x, y);
                var name = Name(color);
                var distanceToCenter = Math.Sqrt(Math.Pow(x - Size / 2.0, 2) + Math.Pow(y - Size / 2.0, 2));
                var weight = Math.Max(0.2, 1 - distanceToCenter / (Size / 1.5));

                all[name] = all.GetValueOrDefault(name) + weight;
                if (Distance(color, background) > BackgroundDistance)
                {
                    foreground[name] = foreground.GetValueOrDefault(name) + weight;
                    foregroundCount++;
                }
            }
        }

        // Tek renkli görüntüde nesne ayrılamaz; tüm pikseller kullanılır.
        var source = foregroundCount >= Size * Size * MinimumForegroundShare ? foreground : all;
        return source.MaxBy(p => p.Value).Key;
    }

    private static Color BorderColor(Bitmap bitmap)
    {
        var pixels = new List<Color>();
        for (var i = 0; i < Size; i++)
        {
            pixels.Add(bitmap.GetPixel(i, 0));
            pixels.Add(bitmap.GetPixel(i, Size - 1));
            pixels.Add(bitmap.GetPixel(0, i));
            pixels.Add(bitmap.GetPixel(Size - 1, i));
        }

        // Ortanca değer, kenara taşan nesne parçalarından etkilenmez.
        int Median(Func<Color, byte> channel) => pixels.Select(channel).OrderBy(v => v).ElementAt(pixels.Count / 2);
        return Color.FromArgb(Median(c => c.R), Median(c => c.G), Median(c => c.B));
    }

    private static int Distance(Color a, Color b) =>
        Math.Max(Math.Abs(a.R - b.R), Math.Max(Math.Abs(a.G - b.G), Math.Abs(a.B - b.B)));

    private static string Name(Color color)
    {
        var max = Math.Max(color.R, Math.Max(color.G, color.B)) / 255f;
        var min = Math.Min(color.R, Math.Min(color.G, color.B)) / 255f;
        var saturation = max == 0 ? 0 : (max - min) / max;
        var hue = color.GetHue();

        if (max < 0.18f) return "Siyah";
        if (saturation < 0.18f) return max > 0.8f ? "Beyaz" : "Gri";
        if (hue is >= 10 and < 45 && max < 0.65f) return "Kahverengi";

        return hue switch
        {
            < 15 => max > 0.8f && saturation < 0.55f ? "Pembe" : "Kırmızı",
            < 42 => "Turuncu",
            < 70 => "Sarı",
            < 170 => "Yeşil",
            < 255 => "Mavi",
            < 295 => "Mor",
            < 345 => "Pembe",
            _ => "Kırmızı"
        };
    }
}
