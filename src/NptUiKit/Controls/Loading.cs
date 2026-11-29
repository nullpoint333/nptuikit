using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Npt.UiKit;

/// <summary>
/// 不确定进度转圈：一段 3/4 圆弧 + 匀速旋转。
///
///   · <see cref="Size"/> 限制在 12–48，默认 24；线宽按尺寸自适应（Size / 8，夹在 1.5–4）；
///   · 旋转动画写在主题层（Style.Animations + IterationCount="INFINITE" 的 RotateTransform），
///     控件代码里没有 timer，也不推动画；
///   · 模板挂上时加 :running 伪类启动样式动画，离开可视树时摘掉；
///     控件被隐藏（包括父级隐藏）时 Avalonia 会自动暂停样式动画，不再消耗。
///
///   &lt;Loading Size="24" /&gt;
/// </summary>
public class Loading : TemplatedControl
{
    /// <summary>最小直径（px）。</summary>
    public const double MinSize = 12;

    /// <summary>最大直径（px）。</summary>
    public const double MaxSize = 48;

    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<Loading, double>(
            nameof(Size), 24d,
            coerce: static (_, value) => Math.Clamp(value, MinSize, MaxSize));

    public static readonly DirectProperty<Loading, double> StrokeThicknessProperty =
        AvaloniaProperty.RegisterDirect<Loading, double>(
            nameof(StrokeThickness), loading => loading.StrokeThickness);

    private double _lastStrokeThickness = 3d;

    static Loading()
    {
        AffectsMeasure<Loading>(SizeProperty);

        SizeProperty.Changed.AddClassHandler<Loading>((loading, _) => loading.OnSizeChanged());
    }

    /// <summary>直径（px），限制在 12–48，默认 24。</summary>
    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>线宽（px），由 <see cref="Size"/> 自适应：Size / 8，夹在 1.5–4 之间。</summary>
    public double StrokeThickness => Math.Clamp(Size / 8d, 1.5d, 4d);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // 样式动画的开关：只在可视树里转，摘下来就停
        PseudoClasses.Set(":running", true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        PseudoClasses.Set(":running", false);
        base.OnDetachedFromVisualTree(e);
    }

    private void OnSizeChanged()
    {
        var thickness = StrokeThickness;
        RaisePropertyChanged(StrokeThicknessProperty, _lastStrokeThickness, thickness);
        _lastStrokeThickness = thickness;
    }
}
