using ImageClassifier.Models;

namespace ImageClassifier.Interfaces;

public interface IModelTrainerService
{
    /// <summary>Alt klasörleri kategori kabul ederek modeli eğitir ve diske kaydeder.</summary>
    Task<ModelMetadata> TrainAsync(string datasetDirectory, string modelPath, IProgress<string>? progress = null);
}
