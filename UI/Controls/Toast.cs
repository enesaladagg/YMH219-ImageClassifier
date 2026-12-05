using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier.UI.Controls;

/// <summary>Alt köşede kayarak açılan ve kendiliğinden kapanan kısa bildirim.</summary>
[DesignerCategory("Code")]
public sealed class Toast : Control
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };
    private int _ticks;

    public Toast()
    {
        DoubleBuffered = true;
        Visible = false;
        _timer.Tick += (_, _) =>
        {
            _ticks++;
            if (Parent is { } parent)
            {
                // Aşağıdan yukarı kayar.
                var target = parent.ClientSize.Height - Height - 18;
                Top += (int)Math.Ceiling((target - Top) * 0.2);
            }

            if (_ticks > 220)
            {
                _timer.Stop();
                Visible = false;
            }
        };
    }

    public void Pop(string message)
    {
        if (Parent is not { } parent)
        {
            return;
        }

        Text = message;
        using var font = new Font("Segoe UI Semibold", 10F);
        var size = TextRenderer.MeasureText(message, font);
        Size = new Size(size.Width + 48, size.Height + 26);
        Location = new Point(parent.ClientSize.Width - Width - 18, parent.ClientSize.Height);
        using (var path = Theme.Rounded(new RectangleF(0, 0, Width, Height), 12))
        {
            Region = new Region(path);
        }

        _ticks = 0;
        Visible = true;
        BringToFront();
        _timer.Start();
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Control);
        using (var stripe = new SolidBrush(Theme.Success))
        {
            g.FillRectangle(stripe, 0, 0, 6, Height);
        }

        using var font = new Font("Segoe UI Semibold", 10F);
        TextRenderer.DrawText(g, Text, font, new Rectangle(12, 0, Width - 16, Height), Theme.Text,
            TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
    }
}
