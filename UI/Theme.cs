using System.Drawing.Drawing2D;

namespace ImageClassifier.UI;

/// <summary>Koyu "neon" tema renkleri ve ortak çizim yardımcıları.</summary>
internal static class Theme
{
    public static readonly Color Background = Color.FromArgb(11, 13, 26);
    public static readonly Color Surface = Color.FromArgb(21, 24, 44);
    public static readonly Color SurfaceDeep = Color.FromArgb(15, 17, 33);
    public static readonly Color Control = Color.FromArgb(34, 38, 66);
    public static readonly Color Border = Color.FromArgb(52, 58, 96);
    public static readonly Color Text = Color.FromArgb(236, 238, 250);
    public static readonly Color Muted = Color.FromArgb(142, 148, 184);
    public static readonly Color Accent = Color.FromArgb(124, 92, 255);
    public static readonly Color Cyan = Color.FromArgb(34, 211, 238);
    public static readonly Color Pink = Color.FromArgb(244, 80, 170);
    public static readonly Color Success = Color.FromArgb(52, 224, 161);
    public static readonly Color Warning = Color.FromArgb(255, 196, 61);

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
