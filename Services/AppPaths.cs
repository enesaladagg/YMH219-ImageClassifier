namespace ImageClassifier.Services;

/// <summary>Veri seti ve model yollarını tek yerden yönetir.</summary>
public static class AppPaths
{
    public static string Root { get; } = FindRoot();
    public static string Dataset => Path.Combine(Root, "Dataset");
    public static string ModelFile => Path.Combine(Root, "Models", "image_classifier_model.zip");
    public static string MetadataFile => MetadataFor(ModelFile);

    public static string MetadataFor(string modelPath) =>
        Path.Combine(Path.GetDirectoryName(Path.GetFullPath(modelPath))!, "model_metadata.json");

    // Geliştirme sırasında proje klasörünü (.csproj), yayımlanmış kopyada exe klasörünü kullanır.
    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (dir.EnumerateFiles("*.csproj").Any())
            {
                return dir.FullName;
            }
        }

        return AppContext.BaseDirectory;
    }
}
