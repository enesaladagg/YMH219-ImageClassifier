namespace ImageClassifier.UI;

/// <summary>
/// Klasör adlarını ekranda Türkçe gösterir. Model ve raporlar özgün adları kullanmaya devam eder.
/// </summary>
internal static class LabelNames
{
    private static readonly Dictionary<string, string> Names = new(StringComparer.Ordinal)
    {
        ["Cilek"] = "Çilek",
        ["Salatalik"] = "Salatalık",
        ["Ucgen"] = "Üçgen",
        ["Yildiz"] = "Yıldız",
        ["Kopek"] = "Köpek",
        ["Kus"] = "Kuş",
        ["Semsiye"] = "Şemsiye"
    };

    public static string Display(string label) =>
        Names.TryGetValue(label, out var name) ? name :
        label.StartsWith("Rakam-", StringComparison.Ordinal) ? "Rakam " + label["Rakam-".Length..] :
        label;
}
