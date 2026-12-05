using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ImageClassifier.UI.Controls;

/// <summary>Degrade dolgulu ilerleme çubuğu; belirsiz süreli işlerde kayan ışık gösterir.</summary>
[DesignerCategory("Code")]
public sealed class GlowProgressBar : Control
{
    private readonly Animator _animator;
    private int _value;
    private int _maximum = 100;
    private float _shown;
    private float _slide;
    private bool _marquee;

    public GlowProgressBar()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);
        _animator = new Animator(this, Step);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Maximum
    {
        get => _maximum;
        set
        {
            _maximum = Math.Max(1, value);
            Value = _value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Value
    {
        get => _value;
        set
        {
            _value = Math.Clamp(value, 0, _maximum);
            if (_value == 0)
            {
                _shown = 0;
            }

            _animator.Start();
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Marquee
    {
        get => _marquee;
        set
        {
            _marquee = value;
            _animator.Start();
            Invalidate();
        }
    }

    private bool Step()
    {
        _slide = (_slide + 0.012f) % 1f;
        var settled = Animator.Approach(ref _shown, (float)_value / _maximum);
        return _marquee || !settled;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Surface);

        var track = new RectangleF(0, (Height - 8) / 2f, Width - 1, 8);
        using var trackPath = Theme.Rounded(track, 4);
        using (var back = new SolidBrush(Theme.Control))
        {
            g.FillPath(back, trackPath);
        }

        var bar = _marquee
            ? new RectangleF(track.Width * (_slide * 1.35f - 0.35f), track.Y, track.Width * 0.35f, track.Height)
            : new RectangleF(0, track.Y, track.Width * _shown, track.Height);
        if (bar.Width < 2)
        {
            return;
        }

        g.SetClip(trackPath);
        using var fill = new LinearGradientBrush(new RectangleF(bar.X - 1, bar.Y, bar.Width + 2, bar.Height),
            Theme.Accent, Theme.Cyan, LinearGradientMode.Horizontal);
        using var barPath = Theme.Rounded(bar, 4);
        g.FillPath(fill, barPath);
    }
}
