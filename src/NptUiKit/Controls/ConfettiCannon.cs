using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace Npt.UiKit;

/// <summary>
/// 彩带粒子炮：<c>Fire()</c> 从控件底部（可配）喷出一批受重力下落、旋转、渐隐的小矩形。
///
/// <para>
/// 物理按 60fps 用 <see cref="DispatcherTimer"/> 推进；没有存活的粒子时 timer 会停掉，
/// 控件不再重绘，空闲状态不占 CPU。重复调用 <c>Fire()</c> 会再追加一批粒子。
/// </para>
///
/// <para>
/// 用法：
/// <code>
/// var cannon = new ConfettiCannon { ParticleCount = 120, StartVelocity = 640 };
/// cannon.Fire();
/// </code>
/// 把 <c>ClipToBounds</c> 打开（默认就是 true）后，粒子会限制在卡片/控件范围内。
/// </para>
/// </summary>
public class ConfettiCannon : Control
{
    private static readonly IReadOnlyList<Color> DefaultColors =
    [
        Color.Parse("#60CDFF"),
        Color.Parse("#A25AFD"),
        Color.Parse("#FF5E7E"),
        Color.Parse("#88FF5A"),
        Color.Parse("#FCFF42"),
        Color.Parse("#FFA62D"),
        Color.Parse("#FF36FF")
    ];

    public static readonly StyledProperty<int> ParticleCountProperty =
        AvaloniaProperty.Register<ConfettiCannon, int>(
            nameof(ParticleCount), 80, coerce: static (_, value) => Math.Clamp(value, 1, 300));

    public static readonly StyledProperty<double> StartVelocityProperty =
        AvaloniaProperty.Register<ConfettiCannon, double>(nameof(StartVelocity), 620d);

    /// <summary>喷射方向，90 表示正上方。</summary>
    public static readonly StyledProperty<double> AngleProperty =
        AvaloniaProperty.Register<ConfettiCannon, double>(nameof(Angle), 90d);

    /// <summary>喷射角度的随机扩散范围（度），以 Angle 为中心。</summary>
    public static readonly StyledProperty<double> SpreadProperty =
        AvaloniaProperty.Register<ConfettiCannon, double>(nameof(Spread), 55d);

    public static readonly StyledProperty<double> GravityProperty =
        AvaloniaProperty.Register<ConfettiCannon, double>(nameof(Gravity), 980d);

    /// <summary>粒子基础寿命（秒）；每片会在 0.75~1.25 倍之间随机。</summary>
    public static readonly StyledProperty<double> LifetimeProperty =
        AvaloniaProperty.Register<ConfettiCannon, double>(nameof(Lifetime), 2.4d);

    public static readonly StyledProperty<IReadOnlyList<Color>> ColorsProperty =
        AvaloniaProperty.Register<ConfettiCannon, IReadOnlyList<Color>>(
            nameof(Colors), DefaultColors);

    /// <summary>发射点相对控件的位置（0~1），默认在底部中间。</summary>
    public static readonly StyledProperty<double> OriginXProperty =
        AvaloniaProperty.Register<ConfettiCannon, double>(nameof(OriginX), 0.5d);

    public static readonly StyledProperty<double> OriginYProperty =
        AvaloniaProperty.Register<ConfettiCannon, double>(nameof(OriginY), 0.9d);

    private static readonly Random Random = new();

    private readonly List<Particle> _particles = [];
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = new();
    private TimeSpan _lastTick;

    static ConfettiCannon()
    {
        ClipToBoundsProperty.OverrideDefaultValue<ConfettiCannon>(true);
        IsHitTestVisibleProperty.OverrideDefaultValue<ConfettiCannon>(false);
    }

    public ConfettiCannon()
    {
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += OnTick;
    }

    /// <summary>粒子数量，1~300，默认 80。</summary>
    public int ParticleCount
    {
        get => GetValue(ParticleCountProperty);
        set => SetValue(ParticleCountProperty, value);
    }

    /// <summary>初速度（像素/秒）。</summary>
    public double StartVelocity
    {
        get => GetValue(StartVelocityProperty);
        set => SetValue(StartVelocityProperty, value);
    }

    /// <summary>喷射角度：90 = 正上方，0 = 正右方。</summary>
    public double Angle
    {
        get => GetValue(AngleProperty);
        set => SetValue(AngleProperty, value);
    }

    /// <summary>喷射角度的随机扩散范围（度）。</summary>
    public double Spread
    {
        get => GetValue(SpreadProperty);
        set => SetValue(SpreadProperty, value);
    }

    /// <summary>重力加速度（像素/秒²）。</summary>
    public double Gravity
    {
        get => GetValue(GravityProperty);
        set => SetValue(GravityProperty, value);
    }

    /// <summary>粒子寿命（秒）。</summary>
    public double Lifetime
    {
        get => GetValue(LifetimeProperty);
        set => SetValue(LifetimeProperty, value);
    }

    /// <summary>颜色集合，按顺序轮流使用。</summary>
    public IReadOnlyList<Color> Colors
    {
        get => GetValue(ColorsProperty);
        set => SetValue(ColorsProperty, value);
    }

    /// <summary>发射点 X，相对控件宽度（0~1）。</summary>
    public double OriginX
    {
        get => GetValue(OriginXProperty);
        set => SetValue(OriginXProperty, value);
    }

    /// <summary>发射点 Y，相对控件高度（0~1）。</summary>
    public double OriginY
    {
        get => GetValue(OriginYProperty);
        set => SetValue(OriginYProperty, value);
    }

    /// <summary>发射一批粒子；正在播放时再调用会追加，不会打断上一批。</summary>
    public void Fire()
    {
        if (Bounds.Width <= 0 || Bounds.Height <= 0)
            return;

        var colors = Colors is { Count: > 0 } ? Colors : DefaultColors;
        var origin = new Point(Bounds.Width * OriginX, Bounds.Height * OriginY);
        var count = Math.Clamp(ParticleCount, 1, 300);

        for (var i = 0; i < count; i++)
        {
            // 以 Angle 为中心左右随机抖动，速度也稍微打散，喷出来才自然
            var angle = (Angle + (Random.NextDouble() - 0.5) * Spread) * Math.PI / 180;
            var speed = StartVelocity * (0.7 + Random.NextDouble() * 0.6);
            var size = 4 + Random.NextDouble() * 6;

            _particles.Add(new Particle
            {
                X = origin.X,
                Y = origin.Y,
                VelocityX = Math.Cos(angle) * speed,
                VelocityY = -Math.Sin(angle) * speed,
                Size = size,
                Aspect = 0.55 + Random.NextDouble() * 0.9,
                Rotation = Random.NextDouble() * Math.PI * 2,
                Spin = (Random.NextDouble() - 0.5) * 12,
                Life = Math.Max(0.2, Lifetime * (0.75 + Random.NextDouble() * 0.5)),
                Brush = new SolidColorBrush(colors[i % colors.Count])
            });
        }

        // 连续点很多次时限制总量，避免极端情况下越积越多
        const int maxParticles = 1200;

        if (_particles.Count > maxParticles)
            _particles.RemoveRange(0, _particles.Count - maxParticles);

        if (!_timer.IsEnabled)
        {
            _lastTick = _clock.Elapsed;
            _clock.Restart();
            _timer.Start();
        }

        InvalidateVisual();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopTimer();
        _particles.Clear();
        base.OnDetachedFromVisualTree(e);
    }

    private void OnTick(object? sender, EventArgs e)
    {
        var now = _clock.Elapsed;
        var delta = Math.Clamp((now - _lastTick).TotalSeconds, 0d, 0.05);
        _lastTick = now;

        for (var i = _particles.Count - 1; i >= 0; i--)
        {
            var particle = _particles[i];
            particle.Age += delta;

            if (particle.Age >= particle.Life)
            {
                _particles.RemoveAt(i);
                continue;
            }

            particle.VelocityY += Gravity * delta;
            particle.X += particle.VelocityX * delta;
            particle.Y += particle.VelocityY * delta;
            particle.Rotation += particle.Spin * delta;
        }

        InvalidateVisual();

        // 粒子落完就停：空闲时没有 timer、没有重绘
        if (_particles.Count == 0)
            StopTimer();
    }

    private void StopTimer()
    {
        _timer.Stop();
        _clock.Stop();
        _clock.Reset();
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        foreach (var particle in _particles)
        {
            var progress = particle.Age / particle.Life;
            var opacity = Math.Clamp(1 - progress, 0d, 1d);

            if (opacity <= 0)
                continue;

            var width = particle.Size;
            var height = particle.Size * particle.Aspect;

            // 先把矩形挪到原点，旋转，再挪到粒子位置：绕自身中心转而不是绕控件左上角转
            var matrix =
                Matrix.CreateTranslation(-width / 2, -height / 2) *
                Matrix.CreateRotation(particle.Rotation) *
                Matrix.CreateTranslation(particle.X, particle.Y);

            using (context.PushTransform(matrix))
            using (context.PushOpacity(opacity))
            {
                context.DrawRectangle(particle.Brush, null, new Rect(0, 0, width, height));
            }
        }
    }

    private sealed class Particle
    {
        public double X;
        public double Y;
        public double VelocityX;
        public double VelocityY;
        public double Size;
        public double Aspect;
        public double Rotation;
        public double Spin;
        public double Age;
        public double Life;
        public IBrush Brush = Brushes.White;
    }
}
