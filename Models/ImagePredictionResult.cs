namespace ImageClassifier.Models;

/// <summary>ML.NET tahmin motorunun ham çıktısı.</summary>
public sealed class ImagePredictionResult
{
    public string PredictedLabel { get; set; } = string.Empty;

    /// <summary>Her sınıf için olasılık; sıra, eğitimdeki etiket anahtarlarıyla aynıdır.</summary>
    public float[] Score { get; set; } = Array.Empty<float>();
}
