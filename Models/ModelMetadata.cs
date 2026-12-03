namespace ImageClassifier.Models;

/// <summary>model_metadata.json dosyasına yazılan eğitim bilgileri.</summary>
public sealed class ModelMetadata
{
    public DateTime TrainedAt { get; set; }
    public string Cpu { get; set; } = string.Empty;
    public int LogicalProcessors { get; set; }
    public string OperatingSystem { get; set; } = string.Empty;
    public string Runtime { get; set; } = string.Empty;
    public string Device { get; set; } = "CPU";
    public string Architecture { get; set; } = "MobileNetV2";
    public List<string> Categories { get; set; } = new();
    public Dictionary<string, int> SamplesPerCategory { get; set; } = new();
    public int TrainingSampleCount { get; set; }
    public int ValidationSampleCount { get; set; }
    public double MicroAccuracy { get; set; }
    public double MacroAccuracy { get; set; }
    public double LogLoss { get; set; }
    public double TrainingSeconds { get; set; }
    public int SkippedFileCount { get; set; }
}
