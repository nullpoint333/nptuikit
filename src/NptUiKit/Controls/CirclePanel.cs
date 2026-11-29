using Avalonia;
using Avalonia.Controls;

namespace Npt.UiKit;

/// <summary>
/// 环形布局面板：把子元素按顺序均匀摆在圆周上，每个子元素按自身的 DesiredSize 居中放在圆周点上。
/// </summary>
/// <remarks>
/// <para>
/// 排布从 <see cref="StartAngle"/> 开始，默认 -90 度（正上方）；<see cref="IsClockwise"/> 为 true 时顺时针。
/// </para>
/// <para>
/// <see cref="Radius"/> 默认是 <see cref="double.NaN"/>，此时半径自动取面板宽高较小值的一半。
/// 子元素中心落在圆周上，超出面板的部分由 <c>ClipToBounds</c>（默认 true）裁掉，不会抛异常。
/// </para>
/// </remarks>
public class CirclePanel : Panel
{
    /// <summary>圆周半径；<see cref="double.NaN"/>（默认）表示自动取面板宽高较小值的一半。</summary>
    public static readonly StyledProperty<double> RadiusProperty =
        AvaloniaProperty.Register<CirclePanel, double>(
            nameof(Radius),
            double.NaN,
            coerce: static (_, value) => double.IsFinite(value) ? Math.Max(0, value) : double.NaN);

    /// <summary>第一个子元素的角度（度）。-90 = 正上方，0 = 正右方；非有限值按 -90 处理。</summary>
    public static readonly StyledProperty<double> StartAngleProperty =
        AvaloniaProperty.Register<CirclePanel, double>(nameof(StartAngle), -90d);

    /// <summary>是否顺时针排布，默认 true。</summary>
    public static readonly StyledProperty<bool> IsClockwiseProperty =
        AvaloniaProperty.Register<CirclePanel, bool>(nameof(IsClockwise), true);

    static CirclePanel()
    {
        AffectsMeasure<CirclePanel>(RadiusProperty);
        AffectsArrange<CirclePanel>(RadiusProperty, StartAngleProperty, IsClockwiseProperty);
    }

    public CirclePanel()
    {
        ClipToBounds = true;
    }

    /// <summary>圆周半径；NaN 表示按面板尺寸自动计算。</summary>
    public double Radius
    {
        get => GetValue(RadiusProperty);
        set => SetValue(RadiusProperty, value);
    }

    /// <summary>第一个子元素的角度（度），默认 -90（正上方）。</summary>
    public double StartAngle
    {
        get => GetValue(StartAngleProperty);
        set => SetValue(StartAngleProperty, value);
    }

    /// <summary>是否顺时针排布，默认 true。</summary>
    public bool IsClockwise
    {
        get => GetValue(IsClockwiseProperty);
        set => SetValue(IsClockwiseProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 0)
            return double.IsNaN(Radius) ? default : new Size(Radius * 2, Radius * 2);

        var childMax = default(Size);

        foreach (var child in Children)
        {
            child.Measure(availableSize);
            childMax = new Size(
                Math.Max(childMax.Width, child.DesiredSize.Width),
                Math.Max(childMax.Height, child.DesiredSize.Height));
        }

        var radius = ResolveRadius(availableSize, childMax);
        var diameter = radius * 2;

        // 子元素比圆还大时也要报出能放下它的尺寸，避免放在 StackPanel 里被压成 0
        return new Size(
            Math.Max(diameter, childMax.Width),
            Math.Max(diameter, childMax.Height));
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var count = Children.Count;

        if (count == 0)
            return finalSize;

        var radius = ResolveRadius(finalSize, default);
        var centerX = finalSize.Width / 2;
        var centerY = finalSize.Height / 2;
        var start = double.IsFinite(StartAngle) ? StartAngle : -90d;
        var step = 360d / count * (IsClockwise ? 1d : -1d);
        var radians = Math.PI / 180d;

        for (var i = 0; i < count; i++)
        {
            var child = Children[i];
            var angle = (start + step * i) * radians;
            var size = child.DesiredSize;

            // 圆周点 = 子元素中心；超出面板的部分交给 ClipToBounds 裁掉，而不是报错
            var x = centerX + radius * Math.Cos(angle) - size.Width / 2;
            var y = centerY + radius * Math.Sin(angle) - size.Height / 2;
            child.Arrange(new Rect(x, y, size.Width, size.Height));
        }

        return finalSize;
    }

    /// <summary>解析实际半径：显式 Radius 优先；NaN 时取面板宽高较小值的一半。</summary>
    private double ResolveRadius(Size size, Size childMax)
    {
        if (!double.IsNaN(Radius))
            return Radius;

        if (double.IsFinite(size.Width) && double.IsFinite(size.Height))
            return Math.Max(0, Math.Min(size.Width, size.Height) / 2);

        // 父容器不限制尺寸（例如放在 StackPanel 里）：按子元素数量和大小估一个自然的圆
        var extent = Math.Max(childMax.Width, childMax.Height);

        if (extent <= 0)
            return 0;

        var count = Children.Count;
        var circumference = count > 1 ? count * extent / (2 * Math.PI) : 0;
        return circumference + extent / 2;
    }
}
