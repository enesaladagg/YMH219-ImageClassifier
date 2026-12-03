namespace ImageClassifier.Models;

/// <summary>ML.NET modeline verilen tek bir görüntü örneği.</summary>
public sealed class ImageInputData
{
    /// <summary>224x224 boyutuna getirilmiş JPEG baytları.</summary>
    public byte[] Image { get; set; } = Array.Empty<byte>();

    /// <summary>Kategori adı (tahmin sırasında boş bırakılır).</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Kaynak dosyanın yolu.</summary>
    public string ImagePath { get; set; } = string.Empty;
}
