using System.Drawing.Drawing2D;
using ImageClassifier.Interfaces;
using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>Toplu taramada tek bir dosyanın sonucu. Thumbnail'i alan taraf serbest bırakır.</summary>
public sealed record BatchItem(PredictionSummary Summary, Bitmap Thumbnail, int Index, int Total);

/// <summary>Bir klasördeki tüm görüntüleri sırayla tahmin eder.</summary>
public sealed class BatchPredictionService
{
    private const int ThumbnailSize = 48;
    private readonly IImagePredictionService _predictor;

    public BatchPredictionService(IImagePredictionService predictor) => _predictor = predictor;

    public static IReadOnlyList<string> FindImages(string directory)
    {
        try
        {
            return Directory.EnumerateFiles(directory)
                .Where(ImageFileLoader.IsSupported)
                .OrderBy(f => f, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ImageClassifierException("Klasör okunamadı: " + ex.Message, ex);
        }
    }

    /// <summary>Bozuk dosyalar taramayı durdurmaz; hata iletisiyle listelenir.</summary>
    public async Task ScanAsync(IReadOnlyList<string> files, IProgress<BatchItem> progress, CancellationToken cancellationToken)
    {
        if (!_predictor.IsModelLoaded)
        {
            throw new ImageClassifierException("Henüz yüklü bir model yok. Önce modeli eğitin.");
        }

        for (var i = 0; i < files.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            PredictionSummary summary;
            try
            {
                summary = await _predictor.PredictAsync(files[i], cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                summary = new PredictionSummary { FilePath = files[i], ErrorMessage = ex.Message };
            }

            progress.Report(new BatchItem(summary, CreateThumbnail(files[i]), i + 1, files.Count));
        }
    }

    private static Bitmap CreateThumbnail(string path)
    {
        var thumbnail = new Bitmap(ThumbnailSize, ThumbnailSize);
        using var g = Graphics.FromImage(thumbnail);
        try
        {
            using var image = ImageFileLoader.Load(path);
            var scale = Math.Min((float)ThumbnailSize / image.Bitmap.Width, (float)ThumbnailSize / image.Bitmap.Height);
            var width = image.Bitmap.Width * scale;
            var height = image.Bitmap.Height * scale;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(image.Bitmap, (ThumbnailSize - width) / 2, (ThumbnailSize - height) / 2, width, height);
        }
        catch (ImageClassifierException)
        {
            using var pen = new Pen(Color.IndianRed, 3);
            g.DrawLine(pen, 10, 10, ThumbnailSize - 10, ThumbnailSize - 10);
            g.DrawLine(pen, ThumbnailSize - 10, 10, 10, ThumbnailSize - 10);
        }

        return thumbnail;
    }
}
