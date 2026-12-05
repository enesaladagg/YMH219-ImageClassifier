using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier.UI.Controls;

/// <summary>Üst başlık: degrade yazı, model durumu ve akan renk şeridi.</summary>
[DesignerCategory("Code")]
public sealed class HeaderBar : Control
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 40 };
    private float _offset;
    private string _status = "Model yükleniyor...";

    public HeaderBar()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        // Yalnızca alttaki şerit yeniden çizilir.
        _timer.Tick += (_, _) =>
        {
            // Pencere arkadayken veya küçültülmüşken boşuna çizilmez.
            if (Form.ActiveForm is null)
            {
                return;
            }

            _offset += 4;
            Invalidate(new Rectangle(0, Height - 4, Width, 4));
        };
        _timer.Start();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Status
    {
        get => _status;
        set
        {
            _status = value;
            Invalidate();
        }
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
        g.Clear(Theme.SurfaceDeep);

        using var titleFont = new Font("Segoe UI", 17F, FontStyle.Bold);
        using var subFont = new Font("Segoe UI", 8.5F);
        var title = "VİZYON LAB";
        var titleSize = g.MeasureString(title, titleFont);
        using (var brush = new LinearGradientBrush(new RectangleF(16, 0, titleSize.Width, Height),
                   Theme.Cyan, Theme.Pink, LinearGradientMode.Horizontal))
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.DrawString(title, titleFont, brush, 16, (Height - titleSize.Height) / 2 - 2);
        }

        var left = 28 + (int)titleSize.Width;
        TextRenderer.DrawText(g, "YMH219 · ML.NET görüntü sınıflandırma", subFont,
            new Rectangle(left, 0, Width / 3, Height - 4), Theme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        using var statusFont = new Font("Segoe UI Semibold", 9.5F);
        var statusSize = TextRenderer.MeasureText(_status, statusFont);
        var width = Math.Min(statusSize.Width + 40, Width * 55 / 100);
        var pill = new RectangleF(Width - width - 14, (Height - 4 - statusSize.Height - 12) / 2f, width, statusSize.Height + 12);
        using (var path = Theme.Rounded(pill, pill.Height / 2))
        {
            using var fill = new SolidBrush(Theme.Surface);
            g.FillPath(fill, path);
            using var border = new Pen(Theme.Border);
            g.DrawPath(border, path);
        }

        var ready = _status.StartsWith("Model hazır", StringComparison.Ordinal);
        using (var dot = new SolidBrush(ready ? Theme.Success : Theme.Warning))
        {
            g.FillEllipse(dot, pill.X + 12, pill.Y + pill.Height / 2 - 4, 8, 8);
        }

        TextRenderer.DrawText(g, _status, statusFont,
            new Rectangle((int)pill.X + 26, (int)pill.Y, (int)pill.Width - 30, (int)pill.Height), Theme.Text,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        var span = Math.Max(200, Width / 2);
        using var strip = new LinearGradientBrush(new PointF(_offset % (span * 2), 0), new PointF(_offset % (span * 2) + span, 0),
            Theme.Accent, Theme.Cyan)
        {
            WrapMode = WrapMode.TileFlipX
        };
        g.FillRectangle(strip, 0, Height - 3, Width, 3);
    }
}
