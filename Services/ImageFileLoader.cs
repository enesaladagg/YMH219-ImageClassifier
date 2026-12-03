using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ImageClassifier.Services;

/// <summary>Belleğe alınmış görüntü ve dosyaya ait bilgiler.</summary>
public sealed record LoadedImage(Bitmap Bitmap, long FileSizeBytes, string Format) : IDisposable
{
    public void Dispose() => Bitmap.Dispose();
}

/// <summary>Görüntü dosyalarını doğrulayarak okur ve modele uygun hâle getirir.</summary>
public static class ImageFileLoader
{
    public const int ModelInputSize = 224;
    private const long MaxFileBytes = 50L * 1024 * 1024;
    private const int ExifOrientationId = 0x0112;

    public static readonly IReadOnlyList<string> SupportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp" };

    public static bool IsSupported(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    /// <summary>Dosyayı kilitlemeden okur. Bozuk veya desteklenmeyen dosyada ImageClassifierException atar.</summary>
    public static LoadedImage Load(string path)
    {
        var name = Path.GetFileName(path);

        if (!File.Exists(path))
        {
            throw new ImageClassifierException($"Dosya bulunamadı: {path}");
        }

        if (!IsSupported(path))
        {
            throw new ImageClassifierException($"Desteklenmeyen dosya türü: {name}\nYalnızca JPG, JPEG, PNG ve BMP açılabilir.");
        }

        try
        {
            var size = new FileInfo(path).Length;
            if (size == 0 || size > MaxFileBytes)
            {
                throw new ImageClassifierException($"Dosya boş veya 50 MB'tan büyük: {name}");
            }

            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using var source = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);

            var format = FormatName(source.RawFormat);
            ApplyExifOrientation(source);

            // Akıştan bağımsız bir kopya oluştur.
            return new LoadedImage(new Bitmap(source), size, format);
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException or System.Runtime.InteropServices.ExternalException)
        {
            throw new ImageClassifierException($"Görüntü bozuk veya geçersiz: {name}", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ImageClassifierException($"Dosya okunamadı: {name}\n{ex.Message}", ex);
        }
    }

    /// <summary>Görüntüyü 224x224 JPEG baytlarına çevirir (BMP ve saydam PNG de desteklenir).</summary>
    public static byte[] ToModelBytes(Bitmap bitmap)
    {
        using var resized = new Bitmap(ModelInputSize, ModelInputSize, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(resized))
        {
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(bitmap, 0, 0, ModelInputSize, ModelInputSize);
        }

        using var output = new MemoryStream();
        resized.Save(output, ImageFormat.Jpeg);
        return output.ToArray();
    }

    private static string FormatName(ImageFormat format) =>
        format.Equals(ImageFormat.Jpeg) ? "JPEG" :
        format.Equals(ImageFormat.Png) ? "PNG" :
        format.Equals(ImageFormat.Bmp) ? "BMP" :
        format.Equals(ImageFormat.Gif) ? "GIF" : "Bilinmiyor";

    // Telefon fotoğrafları yan yatık görünmesin.
    private static void ApplyExifOrientation(Image image)
    {
        if (!image.PropertyIdList.Contains(ExifOrientationId))
        {
            return;
        }

        var value = image.GetPropertyItem(ExifOrientationId)?.Value;
        var flip = value is { Length: > 0 }
            ? value[0] switch
            {
                2 => RotateFlipType.RotateNoneFlipX,
                3 => RotateFlipType.Rotate180FlipNone,
                4 => RotateFlipType.Rotate180FlipX,
                5 => RotateFlipType.Rotate90FlipX,
                6 => RotateFlipType.Rotate90FlipNone,
                7 => RotateFlipType.Rotate270FlipX,
                8 => RotateFlipType.Rotate270FlipNone,
                _ => RotateFlipType.RotateNoneFlipNone
            }
            : RotateFlipType.RotateNoneFlipNone;

        image.RotateFlip(flip);
    }
}
