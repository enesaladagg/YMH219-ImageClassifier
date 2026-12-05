using System.ComponentModel;
using System.Drawing.Drawing2D;
using ImageClassifier.Models;
using ImageClassifier.UI.Controls;

namespace ImageClassifier.UI;

/// <summary>Sınıf olasılıklarını büyüyerek açılan yatay çubuklarla çizen GDI+ paneli.</summary>
[DesignerCategory("Code")]
public sealed class ConfidenceChartPanel : Panel
{
    private const int TopCount = 5;
    private readonly Animator _animator;
    private IReadOnlyList<ClassProbability> _values = Array.Empty<ClassProbability>();
    private bool _showAll;
    private float _grow = 1f;

    /// <summary>Kapalıyken yalnızca en yüksek 5 sınıf çizilir.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowAll
    {
        get => _showAll;
        set
        {
            _showAll = value;
            Restart();
        }
    }

    private int VisibleCount => _showAll ? _values.Count : Math.Min(TopCount, _values.Count);

    public ConfidenceChartPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        AutoScroll = true;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        _animator = new Animator(this, () => !Animator.Approach(ref _grow, 1f, 0.11f));
    }

    public void SetValues(IReadOnlyList<ClassProbability> values)
    {
        _values = values;
        Restart();
    }

    private void Restart()
    {
        AutoScrollPosition = Point.Empty;
        AutoScrollMinSize = new Size(0, VisibleCount * RowHeight + 16);
        _grow = 0f;
        _animator.Start();
        Invalidate();
    }

    // Font.Height ölçekli ekranlarda GDI yazısından küçük kalıp alt kısmı kırpabiliyor.
    private int TextHeight => TextRenderer.MeasureText("Yg", Font).Height;

    private int RowHeight => TextHeight + 16;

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
            _values.Take(VisibleCount).Max(v => TextRenderer.MeasureText(LabelNames.Display(v.Label), Font).Width) + 12,
            Math.Max(60, ClientSize.Width / 3));
        var percentWidth = TextRenderer.MeasureText("%100,0", Font).Width + 12;
        var barSpace = Math.Max(10, ClientSize.Width - labelWidth - percentWidth - 24);

        g.TranslateTransform(0, AutoScrollPosition.Y);
        var y = 8;
        var first = true;
        foreach (var value in _values.Take(VisibleCount))
        {
            var textY = y + (RowHeight - TextHeight) / 2 + AutoScrollPosition.Y;
            TextRenderer.DrawText(g, LabelNames.Display(value.Label), Font, new Rectangle(12, textY, labelWidth - 6, TextHeight),
                first ? Theme.Text : Theme.Muted, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            var track = new RectangleF(12 + labelWidth, y + 7, barSpace, RowHeight - 14);
            using (var trackPath = Theme.Rounded(track, track.Height / 2))
            using (var trackBrush = new SolidBrush(Theme.SurfaceDeep))
            {
                g.FillPath(trackBrush, trackPath);
            }

            var width = barSpace * Math.Clamp(value.Probability, 0f, 1f) * _grow;
            if (width >= 2)
            {
                var bar = new RectangleF(track.X, track.Y, width, track.Height);
                using var barPath = Theme.Rounded(bar, bar.Height / 2);
                using var barBrush = new LinearGradientBrush(new RectangleF(bar.X - 1, bar.Y, bar.Width + 2, bar.Height),
                    first ? Theme.Accent : Theme.Border, first ? Theme.Cyan : Theme.Muted, LinearGradientMode.Horizontal);
                g.FillPath(barBrush, barPath);
            }

            TextRenderer.DrawText(g, $"%{value.Probability * _grow * 100:F1}", Font,
                new Point((int)track.Right + 8, textY), first ? Theme.Text : Theme.Muted);

            y += RowHeight;
            first = false;
        }
    }
}
