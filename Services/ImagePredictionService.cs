using System.Diagnostics;
using ImageClassifier.Interfaces;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Services;

/// <summary>
/// Thread-safe olmayan PredictionEngine'i kilit ve IDisposable ile kapsüller.
/// Tüm ağır işler Task.Run üzerinde çalışır.
/// </summary>
public sealed class ImagePredictionService : IImagePredictionService
{
    private readonly object _gate = new();
    private PredictionEngine<ImageInputData, ImagePredictionResult>? _engine;
    private ITransformer? _model;
    private string[] _labels = Array.Empty<string>();
    private bool _disposed;

    public bool IsModelLoaded
    {
        get { lock (_gate) { return _engine is not null; } }
    }

    public IReadOnlyList<string> Labels
    {
        get { lock (_gate) { return _labels; } }
    }

    public Task LoadModelAsync(string modelPath) => Task.Run(() => LoadModel(modelPath));

    public Task<PredictionSummary> PredictAsync(string imagePath, CancellationToken cancellationToken = default) =>
        Task.Run(() => Predict(imagePath, cancellationToken), cancellationToken);

    private void LoadModel(string modelPath)
    {
        if (!File.Exists(modelPath))
        {
            throw new ImageClassifierException($"Model dosyası bulunamadı:\n{modelPath}\n\nÖnce modeli eğitin.");
        }

        ITransformer model;
        PredictionEngine<ImageInputData, ImagePredictionResult> engine;
        string[] labels;
        try
        {
            var mlContext = new MLContext(seed: 1);
            using (var stream = File.OpenRead(modelPath))
            {
                model = mlContext.Model.Load(stream, out _);
            }

            engine = mlContext.Model.CreatePredictionEngine<ImageInputData, ImagePredictionResult>(model);
            labels = ReadLabels(engine.OutputSchema);
        }
        catch (Exception ex)
        {
            throw new ImageClassifierException(
                "Model dosyası bozuk veya bu uygulamayla uyumsuz. Modeli yeniden eğitin.\nAyrıntı: " + ex.GetBaseException().Message, ex);
        }

        lock (_gate)
        {
            if (_disposed)
            {
                engine.Dispose();
                (model as IDisposable)?.Dispose();
                throw new ObjectDisposedException(nameof(ImagePredictionService));
            }

            ReleaseEngine();
            _model = model;
            _engine = engine;
            _labels = labels;
        }
    }

    private PredictionSummary Predict(string imagePath, CancellationToken cancellationToken)
    {
        using var image = ImageFileLoader.Load(imagePath);
        var input = new ImageInputData { Image = ImageFileLoader.ToModelBytes(image.Bitmap), ImagePath = imagePath };
        cancellationToken.ThrowIfCancellationRequested();

        ImagePredictionResult output;
        string[] labels;
        var watch = new Stopwatch();
        lock (_gate)
        {
            if (_engine is null)
            {
                throw new ImageClassifierException("Henüz yüklü bir model yok. Önce modeli eğitin.");
            }

            watch.Start();
            output = _engine.Predict(input);
            watch.Stop();
            labels = _labels;
        }

        var probabilities = labels
            .Zip(output.Score, (label, score) => new ClassProbability(label, score))
            .OrderByDescending(p => p.Probability)
            .ToList();

        return new PredictionSummary
        {
            FilePath = imagePath,
            PredictedLabel = output.PredictedLabel,
            Confidence = probabilities.Count > 0 ? probabilities[0].Probability : 0f,
            Probabilities = probabilities,
            DominantColor = DominantColorAnalyzer.Analyze(image.Bitmap),
            Width = image.Bitmap.Width,
            Height = image.Bitmap.Height,
            FileSizeBytes = image.FileSizeBytes,
            Format = image.Format,
            ElapsedMilliseconds = watch.Elapsed.TotalMilliseconds
        };
    }

    // Score dizisinin sırası, etiket anahtar sütunundaki değerlerle aynıdır.
    private static string[] ReadLabels(DataViewSchema schema)
    {
        VBuffer<ReadOnlyMemory<char>> keys = default;
        schema["LabelKey"].GetKeyValues(ref keys);
        return keys.DenseValues().Select(k => k.ToString()).ToArray();
    }

    private void ReleaseEngine()
    {
        _engine?.Dispose();
        (_model as IDisposable)?.Dispose();
        _engine = null;
        _model = null;
        _labels = Array.Empty<string>();
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            ReleaseEngine();
            _disposed = true;
        }
    }
}
