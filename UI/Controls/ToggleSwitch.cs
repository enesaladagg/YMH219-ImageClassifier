using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier.UI.Controls;

/// <summary>Kayan düğmeli açma/kapama anahtarı.</summary>
[DesignerCategory("Code")]
public sealed class ToggleSwitch : CheckBox
{
    private readonly Animator _animator;
    private float _position;

    public ToggleSwitch()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        _animator = new Animator(this, () => !Animator.Approach(ref _position, Checked ? 1f : 0f, 0.25f));
    }

    protected override void OnCheckedChanged(EventArgs e)
    {
        base.OnCheckedChanged(e);
        _animator.Start();
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var text = TextRenderer.MeasureText(Text, Font);
        return new Size(text.Width + 56, text.Height + 10);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Background);

        var track = new RectangleF(1, (Height - 20) / 2f, 38, 20);
        using (var path = Theme.Rounded(track, 10))
        using (var fill = new SolidBrush(Theme.Mix(Theme.Control, Theme.Accent, _position)))
        {
            g.FillPath(fill, path);
        }

        g.FillEllipse(Brushes.White, track.X + 3 + _position * 18, track.Y + 3, 14, 14);
        using (var edge = new Pen(Theme.Border))
        {
            g.DrawEllipse(edge, track.X + 3 + _position * 18, track.Y + 3, 14, 14);
        }

        TextRenderer.DrawText(g, Text, Font, new Rectangle(48, 0, Width - 48, Height), Theme.Text,
            TextFormatFlags.VerticalCenter);
    }
}
