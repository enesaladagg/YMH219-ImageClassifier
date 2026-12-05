using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier.UI.Controls;

/// <summary>Uzun işlemler sırasında sayfayı kaplayan dönen halka ve durum yazısı.</summary>
[DesignerCategory("Code")]
public sealed class BusyOverlay : Control
{
    private readonly Animator _animator;
    private readonly System.Diagnostics.Stopwatch _watch = new();
    private string _title = string.Empty;
    private string _detail = string.Empty;

    public BusyOverlay()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        Visible = false;
        _animator = new Animator(this, () => Visible);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Detail
    {
        get => _detail;
        set
        {
            _detail = value;
            Invalidate();
        }
    }

    public void Begin(string title)
    {
        _title = title;
        _detail = "Hazırlanıyor...";
        _watch.Restart();
        Visible = true;
        BringToFront();
        _animator.Start();
    }

    public void End() => Visible = false;

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Background);

        var angle = (float)(_watch.Elapsed.TotalSeconds * 260 % 360);
        var center = new Point(Width / 2, Height / 2 - 60);
        var ring = new Rectangle(center.X - 46, center.Y - 46, 92, 92);
        using (var track = new Pen(Theme.Control, 9f))
        {
            g.DrawEllipse(track, ring);
        }

        using (var outer = new Pen(Theme.Cyan, 9f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawArc(outer, ring, angle, 110);
        }

        using (var inner = new Pen(Theme.Pink, 5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawArc(inner, Rectangle.Inflate(ring, -16, -16), -angle * 1.4f, 80);
        }

        using var titleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        using var detailFont = new Font("Segoe UI", 9.5F);
        const TextFormatFlags centered = TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        TextRenderer.DrawText(g, _title, titleFont, new Rectangle(20, ring.Bottom + 28, Width - 40, 50), Theme.Text, centered);
        TextRenderer.DrawText(g, _detail, detailFont, new Rectangle(20, ring.Bottom + 82, Width - 40, 30), Theme.Muted, centered);
        TextRenderer.DrawText(g, $"Geçen süre: {_watch.Elapsed.TotalSeconds:F0} sn", detailFont,
            new Rectangle(20, ring.Bottom + 116, Width - 40, 30), Theme.Muted, centered);
    }
}
