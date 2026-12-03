using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ImageClassifier.Interfaces;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;
using Microsoft.Win32;

namespace ImageClassifier.Services;

/// <summary>MobileNetV2 transfer öğrenmesiyle kod tabanlı model eğitimi.</summary>
public sealed class ModelTrainerService : IModelTrainerService
{
    public const int MinimumCategories = 3;
    public const int MinimumImagesPerCategory = 5;
    private const string LabelKeyColumn = "LabelKey";

    public Task<ModelMetadata> TrainAsync(string datasetDirectory, string modelPath, IProgress<string>? progress = null) =>
        Task.Run(() => Train(datasetDirectory, modelPath, progress));

    private static ModelMetadata Train(string datasetDirectory, string modelPath, IProgress<string>? progress)
    {
        var watch = Stopwatch.StartNew();

        progress?.Report("Veri seti taranıyor...");
        var samples = LoadSamples(datasetDirectory, out var counts, out var skipped);
        progress?.Report($"{samples.Count} görüntü, {counts.Count} kategori okundu. Atlanan dosya: {skipped}.");

        var mlContext = new MLContext(seed: 1);
        var data = mlContext.Data.ShuffleRows(mlContext.Data.LoadFromEnumerable(samples), seed: 1);

        // Etiket anahtarları tüm veriden çıkarılır ki hiçbir kategori eksik kalmasın.
        var keyModel = mlContext.Transforms.Conversion
            .MapValueToKey(LabelKeyColumn, nameof(ImageInputData.Label))
            .Fit(data);
        var split = mlContext.Data.TrainTestSplit(keyModel.Transform(data), testFraction: 0.2, seed: 1);

        var trainCount = CountRows(split.TrainSet);
        var validationCount = CountRows(split.TestSet);

        var workspace = CreateWorkspace();
        try
        {
            var options = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = nameof(ImageInputData.Image),
                LabelColumnName = LabelKeyColumn,
                Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                ValidationSet = split.TestSet,
                Epoch = 100,
                BatchSize = 10,
                LearningRate = 0.01f,
                WorkspacePath = workspace,
                MetricsCallback = metrics => progress?.Report(metrics.ToString())
            };

            progress?.Report($"Eğitim başlıyor: {trainCount} eğitim, {validationCount} doğrulama örneği (CPU, MobileNetV2).");
            progress?.Report("İlk eğitimde hazır MobileNetV2 ağırlıkları internetten indirilir.");

            var classifier = mlContext.MulticlassClassification.Trainers
                .ImageClassification(options)
                .Fit(split.TrainSet);

            progress?.Report("Doğrulama başarımı hesaplanıyor...");
            var scored = classifier.Transform(split.TestSet);
            var evaluation = mlContext.MulticlassClassification.Evaluate(scored, labelColumnName: LabelKeyColumn);

            var toText = mlContext.Transforms.Conversion
                .MapKeyToValue(nameof(ImagePredictionResult.PredictedLabel))
                .Fit(scored);

            var model = new TransformerChain<ITransformer>(keyModel, classifier, toText);
            SaveModel(mlContext, model, data.Schema, modelPath);

            var metadata = new ModelMetadata
            {
                TrainedAt = DateTime.Now,
                Cpu = ReadCpuName(),
                LogicalProcessors = Environment.ProcessorCount,
                OperatingSystem = RuntimeInformation.OSDescription,
                Runtime = RuntimeInformation.FrameworkDescription,
                Categories = counts.Keys.ToList(),
                SamplesPerCategory = counts,
                TrainingSampleCount = trainCount,
                ValidationSampleCount = validationCount,
                MicroAccuracy = evaluation.MicroAccuracy,
                MacroAccuracy = evaluation.MacroAccuracy,
                LogLoss = evaluation.LogLoss,
                TrainingSeconds = Math.Round(watch.Elapsed.TotalSeconds, 1),
                SkippedFileCount = skipped
            };
            SaveMetadata(metadata, AppPaths.MetadataFor(modelPath));

            progress?.Report($"Eğitim tamamlandı ({metadata.TrainingSeconds} sn). " +
                             $"Micro: %{metadata.MicroAccuracy * 100:F1}, Macro: %{metadata.MacroAccuracy * 100:F1}");
            return metadata;
        }
        catch (Exception ex) when (ex is not ImageClassifierException)
        {
            throw new ImageClassifierException(
                "Model eğitilemedi. İlk eğitim için internet bağlantısı gerekir.\nAyrıntı: " + ex.GetBaseException().Message, ex);
        }
        finally
        {
            TryDelete(workspace);
        }
    }

    private static List<ImageInputData> LoadSamples(string datasetDirectory, out Dictionary<string, int> counts, out int skipped)
    {
        if (!Directory.Exists(datasetDirectory))
        {
            throw new ImageClassifierException(
                $"Veri seti klasörü bulunamadı:\n{datasetDirectory}\n\nÖnce demo veri seti oluşturun veya bir klasör seçin.");
        }

        var samples = new List<ImageInputData>();
        counts = new Dictionary<string, int>();
        skipped = 0;

        foreach (var directory in Directory.EnumerateDirectories(datasetDirectory).OrderBy(d => d, StringComparer.OrdinalIgnoreCase))
        {
            var label = Path.GetFileName(directory);
            var before = samples.Count;

            foreach (var file in Directory.EnumerateFiles(directory).Where(ImageFileLoader.IsSupported))
            {
                try
                {
                    using var image = ImageFileLoader.Load(file);
                    samples.Add(new ImageInputData
                    {
                        Image = ImageFileLoader.ToModelBytes(image.Bitmap),
                        Label = label,
                        ImagePath = file
                    });
                }
                catch (ImageClassifierException)
                {
                    skipped++;
                }
            }

            if (samples.Count > before)
            {
                counts[label] = samples.Count - before;
            }
        }

        if (counts.Count < MinimumCategories)
        {
            throw new ImageClassifierException(
                $"Eğitim için en az {MinimumCategories} dolu kategori klasörü gerekir; bulunan: {counts.Count}.\n" +
                "Beklenen yapı: Dataset/{KategoriAdi}/resim.jpg");
        }

        var small = counts.Where(c => c.Value < MinimumImagesPerCategory).Select(c => $"{c.Key} ({c.Value})").ToList();
        if (small.Count > 0)
        {
            throw new ImageClassifierException(
                $"Her kategoride en az {MinimumImagesPerCategory} geçerli görüntü olmalı. Yetersiz: {string.Join(", ", small)}");
        }

        return samples;
    }

    private static int CountRows(IDataView view)
    {
        var count = 0;
        using var cursor = view.GetRowCursor(Enumerable.Empty<DataViewSchema.Column>());
        while (cursor.MoveNext())
        {
            count++;
        }

        return count;
    }

    // TensorFlow'un yerel kodu Türkçe karakterli yollarda (ör. "WİN11") hata verebildiği için
    // geçici çalışma alanı ASCII bir klasörde açılır.
    private static string CreateWorkspace()
    {
        var root = Path.GetTempPath();
        if (!Ascii.IsValid(root))
        {
            root = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
        }

        var workspace = Path.Combine(root, "YMH219ImageClassifier", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workspace);
        return workspace;
    }

    private static void TryDelete(string directory)
    {
        try
        {
            Directory.Delete(directory, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Geçici dosyalar kilitliyse bırakılır; eğitim sonucu etkilenmez.
        }
    }

    // Önce geçici dosyaya yazılır; yarım kalan kayıt eski modeli bozmaz.
    private static void SaveModel(MLContext mlContext, ITransformer model, DataViewSchema schema, string modelPath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(modelPath))!);
        var temporary = modelPath + ".tmp";
        using (var stream = File.Create(temporary))
        {
            mlContext.Model.Save(model, schema, stream);
        }

        File.Move(temporary, modelPath, overwrite: true);
    }

    private static void SaveMetadata(ModelMetadata metadata, string path)
    {
        var options = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        File.WriteAllText(path, JsonSerializer.Serialize(metadata, options));
    }

    private static string ReadCpuName()
    {
        using var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
        return (key?.GetValue("ProcessorNameString") as string)?.Trim() ?? "Bilinmiyor";
    }
}
