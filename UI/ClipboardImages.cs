using System.Drawing.Imaging;
using System.Security.Cryptography;
using ImageClassifier.Services;

namespace ImageClassifier.UI;

/// <summary>Panodaki dosyaları veya kopyalanmış resmi dosya yoluna çevirir.</summary>
internal static class ClipboardImages
{
    /// <summary>Panoda görüntü yoksa boş liste döner.</summary>
    public static IReadOnlyList<string> Read() => Read(() => Clipboard.GetDataObject());

    internal static IReadOnlyList<string> Read(Func<IDataObject?> source)
    {
        try
        {
            var data = source();
            if (data is null)
            {
                return Array.Empty<string>();
            }

            if (data.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
            {
                return files;
            }

            // Tarayıcılar "PNG" biçimini de koyar; saydam zemin siyaha dönmesin diye önce o denenir.
            if (data.GetData("PNG") is MemoryStream png)
            {
                using var decoded = Image.FromStream(png);
                return new[] { SaveTemporary(decoded) };
            }

            if (data.GetData(DataFormats.Bitmap) is Image image)
            {
                return new[] { SaveTemporary(image) };
            }

            return Array.Empty<string>();
        }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.ExternalException or ArgumentException
                                       or IOException or UnauthorizedAccessException)
        {
            throw new ImageClassifierException("Pano okunamadı: " + ex.Message, ex);
        }
    }

    // Dosya adı içeriğin özetidir; aynı resim iki kez yapıştırılırsa aynı yol döner.
    private static string SaveTemporary(Image image)
    {
        // Saydam alanlar beyaz zemine oturtulur.
        using var flat = new Bitmap(image.Width, image.Height, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(flat))
        {
            g.Clear(Color.White);
            g.DrawImage(image, 0, 0, image.Width, image.Height);
        }

        using var buffer = new MemoryStream();
        flat.Save(buffer, ImageFormat.Png);
        var bytes = buffer.ToArray();

        var directory = Path.Combine(Path.GetTempPath(), "YMH219ImageClassifier");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"pano_{Convert.ToHexString(SHA256.HashData(bytes))[..16]}.png");
        File.WriteAllBytes(path, bytes);
        return path;
    }
}
