namespace ImageClassifier.UI.Controls;

/// <summary>
/// Bir kontrol için kare zamanlayıcısı. Adım metodu false döndürünce durur;
/// böylece boşta işlemci harcanmaz.
/// </summary>
internal sealed class Animator : IDisposable
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 16 };

    public Animator(Control owner, Func<bool> step)
    {
        _timer.Tick += (_, _) =>
        {
            if (owner.IsDisposed || !step())
            {
                _timer.Stop();
            }

            if (!owner.IsDisposed)
            {
                owner.Invalidate();
            }
        };
        owner.Disposed += (_, _) => Dispose();
    }

    public void Start() => _timer.Start();

    /// <summary>Değeri hedefe yumuşakça yaklaştırır; hedefe ulaşınca true döner.</summary>
    public static bool Approach(ref float value, float target, float speed = 0.18f)
    {
        value += (target - value) * speed;
        if (Math.Abs(target - value) < 0.004f)
        {
            value = target;
            return true;
        }

        return false;
    }

    public void Dispose() => _timer.Dispose();
}
