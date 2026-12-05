using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier.UI.Controls;

/// <summary>
/// Önizleme kutusu: boşken hareketli kesikli çerçeve, tahmin sırasında tarama çizgisi gösterir.
/// </summary>
[DesignerCategory("Code")]
public sealed class DropZoneBox : PictureBox
{
    private readonly Animator _animator;
    private float _phase;
    private float _scan;
    private bool _scanning;

    public DropZoneBox()
    {
        DoubleBuffered = true;
        SizeMode = PictureBoxSizeMode.Zoom;
        BackColor = Theme.SurfaceDeep;
        _animator = new Animator(this, Step);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Scanning
    {
        get => _scanning;
        set
        {
            _scanning = value;
            _scan = 0;
            _animator.Start();
            Invalidate();
        }
    }

    private bool Step()
    {
        _phase = (_phase + 0.35f) % 1000f;
        _scan = (_scan + 0.025f) % 1f;
        return Visible && (_scanning || Image is null);
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        _animator.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var area = new RectangleF(4, 4, Width - 9, Height - 9);

        if (Image is null)
        {
            _animator.Start();
            using var path = Theme.Rounded(area, 16);
            using var dashes = new Pen(Theme.Mix(Theme.Accent, Theme.Cyan, (float)(Math.Sin(_phase / 6) + 1) / 2), 2f)
            {
                DashPattern = new[] { 5f, 4f },
                DashOffset = -_phase
            };
            g.DrawPath(dashes, path);

            var bob = (float)Math.Sin(_phase / 4) * 5f;
            using var iconFont = new Font("Segoe MDL2 Assets", 30F);
            using var textFont = new Font("Segoe UI", 11F);
            var middle = Height / 2;
            TextRenderer.DrawText(g, "", iconFont, new Rectangle(0, middle - 80 + (int)bob, Width, 60), Theme.Cyan,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "Resmi buraya sürükleyin\nveya Ctrl+V ile yapıştırın", textFont,
                new Rectangle(0, middle - 12, Width, 70), Theme.Muted, TextFormatFlags.HorizontalCenter);
            return;
        }

        if (_scanning)
        {
            var y = area.Y + area.Height * _scan;
            using var glow = new LinearGradientBrush(new RectangleF(area.X, y - 41, area.Width, 42),
                Color.Transparent, Color.FromArgb(110, Theme.Cyan), LinearGradientMode.Vertical);
            g.FillRectangle(glow, area.X, y - 40, area.Width, 40);
            using var line = new Pen(Theme.Cyan, 2f);
            g.DrawLine(line, area.X, y, area.Right, y);
        }
    }
}
