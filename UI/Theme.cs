using System.Drawing.Drawing2D;

namespace ImageClassifier.UI;

/// <summary>Koyu ve açık tema renkleri ile ortak çizim yardımcıları.</summary>
internal static class Theme
{
    private static readonly string SettingsFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219ImageClassifier", "tema.txt");

    /// <summary>Son seçim hatırlanır; varsayılan koyu temadır.</summary>
    public static bool IsLight { get; private set; } = ReadSetting();

    public static Color Background => Pick(Color.FromArgb(11, 13, 26), Color.FromArgb(232, 235, 245));
    public static Color Surface => Pick(Color.FromArgb(21, 24, 44), Color.FromArgb(255, 255, 255));
    public static Color SurfaceDeep => Pick(Color.FromArgb(15, 17, 33), Color.FromArgb(244, 246, 252));
    public static Color Control => Pick(Color.FromArgb(34, 38, 66), Color.FromArgb(228, 231, 244));
    public static Color ControlHover => Pick(Color.FromArgb(55, 52, 108), Color.FromArgb(213, 208, 250));
    public static Color Border => Pick(Color.FromArgb(52, 58, 96), Color.FromArgb(194, 199, 222));
    public static Color Text => Pick(Color.FromArgb(236, 238, 250), Color.FromArgb(24, 27, 48));
    public static Color Muted => Pick(Color.FromArgb(142, 148, 184), Color.FromArgb(94, 100, 132));
    public static Color Accent => Color.FromArgb(124, 92, 255);

    // Açık zeminde okunabilmesi için koyulaştırılmış vurgu renkleri.
    public static Color Cyan => Pick(Color.FromArgb(34, 211, 238), Color.FromArgb(8, 145, 178));
    public static Color Pink => Pick(Color.FromArgb(244, 80, 170), Color.FromArgb(205, 45, 135));
    public static Color Success => Pick(Color.FromArgb(52, 224, 161), Color.FromArgb(4, 135, 90));
    public static Color Warning => Pick(Color.FromArgb(255, 196, 61), Color.FromArgb(170, 100, 0));
    public static Color Danger => Pick(Color.Salmon, Color.FromArgb(190, 40, 40));

    public static void Toggle()
    {
        IsLight = !IsLight;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
            File.WriteAllText(SettingsFile, IsLight ? "acik" : "koyu");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Seçim kaydedilemezse yalnızca bu oturumda geçerli olur.
        }
    }

    private static bool ReadSetting()
    {
        try
        {
            return File.Exists(SettingsFile) && File.ReadAllText(SettingsFile).Trim() == "acik";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static Color Pick(Color dark, Color light) => IsLight ? light : dark;

    public static GraphicsPath Rounded(RectangleF area, float radius)
    {
        var path = new GraphicsPath();
        var d = Math.Max(1f, Math.Min(radius * 2, Math.Min(area.Width, area.Height)));
        path.AddArc(area.X, area.Y, d, d, 180, 90);
        path.AddArc(area.Right - d, area.Y, d, d, 270, 90);
        path.AddArc(area.Right - d, area.Bottom - d, d, d, 0, 90);
        path.AddArc(area.X, area.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Color Mix(Color a, Color b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return Color.FromArgb(
            (int)(a.A + (b.A - a.A) * t), (int)(a.R + (b.R - a.R) * t),
            (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }
}
