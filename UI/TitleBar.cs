using System.Runtime.InteropServices;

namespace ImageClassifier.UI;

/// <summary>
/// Pencerenin başlık çubuğunu (küçült, büyüt, kapat) temaya uydurur.
/// Windows'un kendi çubuğu boyandığı için pencere davranışları aynen kalır.
/// Renk desteği olmayan eski sürümlerde çağrı etkisizdir.
/// </summary>
internal static class TitleBar
{
    private const int UseDarkMode = 20;
    private const int BorderColor = 34;
    private const int CaptionColor = 35;
    private const int TextColor = 36;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    public static void Apply(Form form)
    {
        if (!form.IsHandleCreated)
        {
            form.HandleCreated += (_, _) => Paint(form);
            return;
        }

        Paint(form);
    }

    private static void Paint(Form form)
    {
        Set(form, UseDarkMode, Theme.IsLight ? 0 : 1);
        Set(form, CaptionColor, ColorTranslator.ToWin32(Theme.SurfaceDeep));
        Set(form, TextColor, ColorTranslator.ToWin32(Theme.Text));
        Set(form, BorderColor, ColorTranslator.ToWin32(Theme.Border));
    }

    private static void Set(Form form, int attribute, int value) =>
        _ = DwmSetWindowAttribute(form.Handle, attribute, ref value, sizeof(int));
}
