using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier.UI.Controls;

/// <summary>Tahmini, güven halkasını, uyarıyı ve baskın rengi gösterir.</summary>
[DesignerCategory("Code")]
public sealed class ResultCard : Control
{
    private readonly Animator _animator;
    private float _shown;
    private float _target;
    private bool _uncertain;
    private string _title = "Tahmin bekleniyor";
    private string _colorName = string.Empty;

    public ResultCard()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        _animator = new Animator(this, () => !Animator.Approach(ref _shown, _target, 0.12f));
    }

    /// <summary>Ekranda görünen özet metin (erişilebilirlik ve testler için).</summary>
    public string Summary => _target > 0 ? $"{_title}  —  % Güven: {_target * 100:F1}" : _title;

    public bool IsUncertain => _uncertain;

    public void ShowResult(string title, float confidence, bool uncertain, string colorName)
    {
        _title = title;
        _target = confidence;
        _shown = 0;
        _uncertain = uncertain;
        _colorName = colorName;
        AccessibleName = Summary;
        _animator.Start();
        Invalidate();
    }

    public void Reset()
    {
        _title = "Tahmin bekleniyor";
        _target = _shown = 0;
        _uncertain = false;
        _colorName = string.Empty;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);

        var tint = _target <= 0 ? Theme.Border : _uncertain ? Theme.Warning : Theme.Success;
        using (var card = Theme.Rounded(new RectangleF(1, 1, Width - 3, Height - 3), 14))
        {
            using var fill = new SolidBrush(Theme.SurfaceDeep);
            g.FillPath(fill, card);
            using var border = new Pen(Color.FromArgb(150, tint), 1.4f);
            g.DrawPath(border, card);
        }

        var size = Height - 22;
        var ring = new RectangleF(14, 11, size, size);
        using (var track = new Pen(Theme.Control, 7f))
        {
            g.DrawEllipse(track, ring);
        }

        if (_shown > 0.001f)
        {
            using var arc = new Pen(tint, 7f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(arc, ring, -90, 360 * Math.Min(1f, _shown));
        }

        using var percentFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        TextRenderer.DrawText(g, _target > 0 ? $"%{Math.Floor(_shown * 100):F0}" : "?", percentFont, Rectangle.Round(ring), Theme.Text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        var left = (int)ring.Right + 18;
        using var titleFont = new Font("Segoe UI", 15F, FontStyle.Bold);
        using var detailFont = new Font("Segoe UI", 9F);
        var right = Width - 8 - DrawColorChip(g);
        var titleHeight = TextRenderer.MeasureText("Yg", titleFont).Height;
        var detailHeight = TextRenderer.MeasureText("Yg", detailFont).Height;
        // Dar pencerede uyarı yazısı kesilmesin diye iki satıra bölünür.
        var detailBox = _uncertain ? detailHeight * 2 : detailHeight;
        var top = (Height - titleHeight - detailBox - 4) / 2;
        TextRenderer.DrawText(g, _title, titleFont, new Rectangle(left, top, right - left, titleHeight), Theme.Text,
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        var detail = _target <= 0 ? "Bir görüntü verin"
            : _uncertain ? "⚠ Düşük Güven / Kararsız Tahmin"
            : $"% Güven: {_target * 100:F1}";
        TextRenderer.DrawText(g, detail, detailFont, new Rectangle(left, top + titleHeight + 4, right - left, detailBox),
            _target <= 0 ? Theme.Muted : tint, TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
    }

    // Sağ tarafa renk örneği ve adını çizer; kapladığı genişliği döndürür.
    private int DrawColorChip(Graphics g)
    {
        if (_colorName.Length == 0)
        {
            return 0;
        }

        using var captionFont = new Font("Segoe UI", 8F);
        using var nameFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        var caption = TextRenderer.MeasureText("Baskın renk", captionFont);
        var name = TextRenderer.MeasureText(_colorName, nameFont);
        var swatch = Math.Min(44, Height - 30);
        var textWidth = Math.Max(caption.Width, name.Width);
        var width = swatch + textWidth + 24;
        var x = Width - width - 6;

        var circle = new Rectangle(x, (Height - swatch) / 2, swatch, swatch);
        using (var fill = new SolidBrush(Swatch(_colorName)))
        {
            g.FillEllipse(fill, circle);
        }

        // Siyah gibi koyu renkler de zeminden ayrılsın.
        using (var ring = new Pen(Color.White, 2f))
        {
            g.DrawEllipse(ring, circle);
        }

        var top = (Height - caption.Height - name.Height) / 2;
        TextRenderer.DrawText(g, "Baskın renk", captionFont, new Point(circle.Right + 10, top), Theme.Muted);
        TextRenderer.DrawText(g, _colorName, nameFont, new Point(circle.Right + 10, top + caption.Height), Theme.Text);
        return width + 8;
    }

    private static Color Swatch(string name) => name switch
    {
        "Kırmızı" => Color.FromArgb(230, 50, 60),
        "Turuncu" => Color.FromArgb(250, 140, 30),
        "Sarı" => Color.FromArgb(250, 215, 40),
        "Yeşil" => Color.FromArgb(50, 190, 90),
        "Mavi" => Color.FromArgb(50, 120, 240),
        "Mor" => Color.FromArgb(150, 80, 220),
        "Pembe" => Color.FromArgb(245, 120, 180),
        "Kahverengi" => Color.FromArgb(140, 90, 50),
        "Siyah" => Color.Black,
        "Beyaz" => Color.WhiteSmoke,
        _ => Color.Gray
    };
}
