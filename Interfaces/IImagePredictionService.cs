using ImageClassifier.Models;

namespace ImageClassifier.Interfaces;

public interface IImagePredictionService : IDisposable
{
    bool IsModelLoaded { get; }

    /// <summary>Yüklü modelin tanıdığı sınıf adları.</summary>
    IReadOnlyList<string> Labels { get; }

    /// <summary>Modeli yükler; önceden yüklü motor güvenle bırakılır (hot-reload).</summary>
    Task LoadModelAsync(string modelPath);

    Task<PredictionSummary> PredictAsync(string imagePath, CancellationToken cancellationToken = default);
}
