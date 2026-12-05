using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier.UI.Controls;

/// <summary>Yuvarlak köşeli, üzerine gelince parlayan ve tıklanınca dalga yayan düğme.</summary>
[DesignerCategory("Code")]
public sealed class NeonButton : Button
{
    private readonly Animator _animator;
    private float _hover;
    private float _ripple = 1f;
    private bool _inside;
    private bool _pressed;
    private Point _rippleCenter;

    /// <summary>Vurgulu (degrade dolgulu) ana eylem düğmesi.</summary>
    [DefaultValue(false)]
    public bool Primary { get; set; }

    /// <summary>Segoe MDL2 Assets simge karakteri.</summary>
    [DefaultValue("")]
    public string Glyph { get; set; } = string.Empty;

    public NeonButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        Cursor = Cursors.Hand;
        ForeColor = Theme.Text;
        Font = new Font("Segoe UI Semibold", 9F);
        _animator = new Animator(this, Step);
    }

    private bool Step()
    {
        var hoverDone = Animator.Approach(ref _hover, _inside && Enabled ? 1f : 0f);
        _ripple = Math.Min(1f, _ripple + 0.06f);
        return !hoverDone || _ripple < 1f;
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var text = TextRenderer.MeasureText(Text, Font);
        var icon = Glyph.Length > 0 ? text.Height + 6 : 0;
        return new Size(text.Width + icon + 28, text.Height + 18);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _inside = true;
        _animator.Start();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _inside = _pressed = false;
        _animator.Start();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        _pressed = true;
        _rippleCenter = e.Location;
        _ripple = 0f;
        _animator.Start();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _pressed = false;
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        _animator.Start();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);

        var area = new RectangleF(1.5f, 1.5f, Width - 3, Height - 3);
        if (_pressed)
        {
            area.Inflate(-1.5f, -1.5f);
        }

        using var path = Theme.Rounded(area, 10);
        if (Primary && Enabled)
        {
            using var fill = new LinearGradientBrush(ClientRectangle,
                Theme.Mix(Theme.Accent, Theme.Pink, _hover * 0.6f),
                Theme.Mix(Color.FromArgb(70, 120, 255), Theme.Cyan, _hover), 15f);
            g.FillPath(fill, path);
        }
        else
        {
            using var fill = new SolidBrush(Enabled ? Theme.Mix(Theme.Control, Theme.ControlHover, _hover) : Theme.SurfaceDeep);
            g.FillPath(fill, path);
        }

        if (_ripple < 1f)
        {
            var radius = _ripple * Width;
            var state = g.Save();
            g.SetClip(path);
            using var wave = new SolidBrush(Color.FromArgb((int)(80 * (1 - _ripple)), Color.White));
            g.FillEllipse(wave, _rippleCenter.X - radius, _rippleCenter.Y - radius, radius * 2, radius * 2);
            g.Restore(state);
        }

        using (var border = new Pen(Enabled ? Theme.Mix(Theme.Border, Theme.Cyan, _hover) : Theme.Control, 1f + _hover * 0.6f))
        {
            g.DrawPath(border, path);
        }

        if (Focused && ShowFocusCues)
        {
            using var focus = new Pen(Theme.Cyan) { DashStyle = DashStyle.Dot };
            using var inner = Theme.Rounded(RectangleF.Inflate(area, -3, -3), 8);
            g.DrawPath(focus, inner);
        }

        var color = !Enabled ? Theme.Muted : Primary ? Color.White : Theme.Text;
        var textSize = TextRenderer.MeasureText(Text, Font);
        var iconWidth = Glyph.Length > 0 ? textSize.Height + 6 : 0;
        var x = Math.Max(4, (Width - textSize.Width - iconWidth) / 2);
        if (Glyph.Length > 0)
        {
            using var iconFont = new Font("Segoe MDL2 Assets", Font.Size + 1);
            TextRenderer.DrawText(g, Glyph, iconFont, new Rectangle(x, 0, iconWidth, Height), color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
        }

        TextRenderer.DrawText(g, Text, Font, new Rectangle(x + iconWidth, 0, Width - x - iconWidth, Height), color,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }
}
