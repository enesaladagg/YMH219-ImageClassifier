using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>Tahmin sonuçlarını CSV veya JSON denetim raporu olarak dışa aktarır.</summary>
public sealed class ReportExporterService
{
    /// <summary>Biçim dosya uzantısından seçilir (.json veya .csv).</summary>
    public void Export(IReadOnlyList<PredictionSummary> results, string path)
    {
        if (results.Count == 0)
        {
            throw new ImageClassifierException("Dışa aktarılacak tahmin sonucu yok.");
        }

        var content = Path.GetExtension(path).Equals(".json", StringComparison.OrdinalIgnoreCase)
            ? ToJson(results)
            : ToCsv(results);

        try
        {
            // BOM sayesinde Excel Türkçe karakterleri doğru gösterir.
            File.WriteAllText(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ImageClassifierException("Rapor kaydedilemedi (dosya açık olabilir): " + ex.Message, ex);
        }
    }

    private static string ToJson(IReadOnlyList<PredictionSummary> results)
    {
        var rows = results.Select(r => new
        {
            r.Timestamp,
            r.FilePath,
            r.PredictedLabel,
            r.Confidence,
            r.IsUncertain,
            r.DominantColor,
            Probabilities = r.Probabilities.ToDictionary(p => p.Label, p => p.Probability),
            r.ElapsedMilliseconds,
            Error = r.ErrorMessage
        });

        return JsonSerializer.Serialize(rows, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    private static string ToCsv(IReadOnlyList<PredictionSummary> results)
    {
        var labels = results.SelectMany(r => r.Probabilities).Select(p => p.Label)
            .Distinct().OrderBy(l => l, StringComparer.CurrentCulture).ToList();

        var builder = new StringBuilder();
        var header = new[] { "Zaman", "DosyaYolu", "Tahmin", "Guven", "Kararsiz", "BaskinRenk", "Hata" }
            .Concat(labels.Select(l => "Olasilik_" + l));
        builder.AppendLine(string.Join(",", header.Select(Escape)));

        foreach (var result in results)
        {
            var probabilities = result.Probabilities.ToDictionary(p => p.Label, p => p.Probability);
            var cells = new[]
            {
                result.Timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                result.FilePath,
                result.PredictedLabel,
                result.IsSuccess ? Number(result.Confidence) : string.Empty,
                result.IsUncertain ? "Evet" : "Hayir",
                result.DominantColor,
                result.ErrorMessage ?? string.Empty
            }.Concat(labels.Select(l => probabilities.TryGetValue(l, out var p) ? Number(p) : string.Empty));

            builder.AppendLine(string.Join(",", cells.Select(Escape)));
        }

        return builder.ToString();
    }

    private static string Number(float value) => value.ToString("F6", CultureInfo.InvariantCulture);

    private static string Escape(string value)
    {
        // Hücrenin Excel'de formül olarak çalışmasını engelle.
        if (value.Length > 0 && "=+-@".Contains(value[0]))
        {
            value = "'" + value;
        }

        return value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }
}
