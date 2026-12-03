namespace ImageClassifier.Services;

/// <summary>İletisi doğrudan kullanıcıya gösterilebilen, beklenen hatalar.</summary>
public sealed class ImageClassifierException : Exception
{
    public ImageClassifierException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
