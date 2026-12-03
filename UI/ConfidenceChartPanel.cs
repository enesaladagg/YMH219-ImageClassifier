using System.ComponentModel;
using System.Drawing.Drawing2D;
using ImageClassifier.Models;

namespace ImageClassifier.UI;

/// <summary>Tüm sınıfların olasılıklarını yatay çubuklarla çizen GDI+ paneli.</summary>
[DesignerCategory("Code")]
public sealed class ConfidenceChartPanel : Panel
{
    private IReadOnlyList<ClassProbability> _values = Array.Empty<ClassProbability>();

    public ConfidenceChartPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        AutoScroll = true;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
    }

    public void SetValues(IReadOnlyList<ClassProbability> values)
    {
        _values = values;
        AutoScrollMinSize = new Size(0, values.Count * RowHeight + 16);
        Invalidate();
    }

    // Font.Height ölçekli ekranlarda GDI yazısından küçük kalıp alt kısmı kırpabiliyor.
    private int TextHeight => TextRenderer.MeasureText("Yg", Font).Height;

    private int RowHeight => TextHeight + 14;

    protected override void OnScroll(ScrollEventArgs se)
    {
        base.OnScroll(se);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (_values.Count == 0)
        {
            TextRenderer.DrawText(g, "Tahmin yapıldığında sınıf olasılıkları burada görünür.", Font, ClientRectangle,
                Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        var labelWidth = Math.Min(
            _values.Max(v => TextRenderer.MeasureText(v.Label, Font).Width) + 12,
            Math.Max(60, ClientSize.Width / 3));
        var percentWidth = TextRenderer.MeasureText("%100,0", Font).Width + 12;
        var barSpace = Math.Max(10, ClientSize.Width - labelWidth - percentWidth - 24);

        g.TranslateTransform(0, AutoScrollPosition.Y);
        var y = 8;
        var first = true;
        foreach (var value in _values)
        {
            var textY = y + (RowHeight - TextHeight) / 2 + AutoScrollPosition.Y;
            TextRenderer.DrawText(g, value.Label, Font, new Rectangle(12, textY, labelWidth - 6, TextHeight),
                Theme.Text, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            var track = new Rectangle(12 + labelWidth, y + 6, barSpace, RowHeight - 12);
            using (var trackBrush = new SolidBrush(Theme.Control))
            {
                g.FillRectangle(trackBrush, track);
            }

            var width = (int)Math.Round(barSpace * Math.Clamp(value.Probability, 0f, 1f));
            if (width > 0)
            {
                using var barBrush = new SolidBrush(first ? Theme.Accent : Theme.Muted);
                g.FillRectangle(barBrush, track.X, track.Y, width, track.Height);
            }

            TextRenderer.DrawText(g, $"%{value.Probability * 100:F1}", Font,
                new Point(track.Right + 8, textY), Theme.Text);

            y += RowHeight;
            first = false;
        }
    }
}
