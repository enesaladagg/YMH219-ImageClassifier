namespace ImageClassifier.Models;

/// <summary>Bir sınıfın adı ve olasılığı (0-1 arası).</summary>
public sealed record ClassProbability(string Label, float Probability);

/// <summary>Arayüzde ve raporlarda kullanılan, yorumlanmış tahmin sonucu.</summary>
public sealed class PredictionSummary
{
    public const float MinimumConfidence = 0.60f;
    public const float MinimumMargin = 0.15f;

    public DateTime Timestamp { get; init; } = DateTime.Now;
    public string FilePath { get; init; } = string.Empty;
    public string FileName => Path.GetFileName(FilePath);

    public string PredictedLabel { get; init; } = string.Empty;
    public float Confidence { get; init; }

    /// <summary>Tüm sınıflar, olasılığa göre büyükten küçüğe.</summary>
    public IReadOnlyList<ClassProbability> Probabilities { get; init; } = Array.Empty<ClassProbability>();

    /// <summary>Piksellerden hesaplanan baskın renk adı.</summary>
    public string DominantColor { get; init; } = string.Empty;

    public int Width { get; init; }
    public int Height { get; init; }
    public long FileSizeBytes { get; init; }
    public string Format { get; init; } = string.Empty;
    public double ElapsedMilliseconds { get; init; }

    /// <summary>Dosya okunamadıysa veya tahmin yapılamadıysa hata iletisi.</summary>
    public string? ErrorMessage { get; init; }

    public bool IsSuccess => ErrorMessage is null;

    /// <summary>Güven %60'ın altındaysa ya da ilk iki sınıf arasındaki fark %15'ten azsa true.</summary>
    public bool IsUncertain =>
        IsSuccess &&
        (Confidence < MinimumConfidence ||
         (Probabilities.Count > 1 && Probabilities[0].Probability - Probabilities[1].Probability < MinimumMargin));
}
