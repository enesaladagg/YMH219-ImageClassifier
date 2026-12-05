using System.Drawing.Imaging;

namespace ImageClassifier.Services;

/// <summary>Kullanıcının tanıttığı yeni nesnenin görüntülerini veri setine ekler.</summary>
public sealed class DatasetService
{
    /// <summary>Kategori adı klasör adı olacağı için doğrulanır.</summary>
    public static string ValidateName(string name)
    {
        name = name.Trim();
        if (name.Length is 0 or > 40 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.EndsWith('.'))
        {
            throw new ImageClassifierException(
                "Geçerli bir nesne adı yazın (1-40 karakter; \\ / : * ? \" < > | kullanılamaz, nokta ile bitemez).");
        }

        return name;
    }

    public static int CountImages(string datasetDirectory, string name)
    {
        var directory = Path.Combine(datasetDirectory, name.Trim());
        return name.Trim().Length > 0 && Directory.Exists(directory)
            ? Directory.EnumerateFiles(directory).Count(ImageFileLoader.IsSupported)
            : 0;
    }

    /// <summary>Görüntüleri JPG kopyası olarak ekler; asıl dosyalar değişmez. Eklenen sayıyı döndürür.</summary>
    public int AddImages(string datasetDirectory, string name, IReadOnlyList<string> files)
    {
        var directory = Path.Combine(datasetDirectory, ValidateName(name));
        try
        {
            Directory.CreateDirectory(directory);
            var added = 0;
            var stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            foreach (var file in files)
            {
                using var image = ImageFileLoader.Load(file);
                image.Bitmap.Save(Path.Combine(directory, $"ogret_{stamp}_{++added:D3}.jpg"), ImageFormat.Jpeg);
            }

            return added;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ImageClassifierException("Görüntüler veri setine eklenemedi: " + ex.Message, ex);
        }
    }
}
