using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Npt.UiKit;

/// <summary>
/// 骨架屏占位块：圆角底色 + 一条半透明渐变扫光，1.6 秒一轮、无限循环。
///
///   · 扫光的位移动画只在主题层（Shimmer.axaml 的 Style.Animations）：TranslateTransform.X
///     从 <see cref="SweepStart"/>（-宽度）推到 <see cref="SweepEnd"/>（+宽度），
///     亮带从画面外扫到画面外，距离跟着 Bounds 走，控件多宽都能扫完；
///   · 控件代码里没有 DispatcherTimer；模板挂上可视树时加 :running 伪类、摘下时去掉，
///     控件或父级不可见时 Avalonia 会自动暂停样式动画；
///   · 圆角用 TemplatedControl 自带的 CornerRadius（默认 4，风格层设置）；
///   · 文本行 / 头像圆 / 卡片块都是同一个 Shimmer，只改 Width、Height、CornerRadius：
///       &lt;Shimmer Height="12" /&gt;
///       &lt;Shimmer Width="48" Height="48" CornerRadius="24" /&gt;
///       &lt;Shimmer Width="160" Height="96" CornerRadius="8" /&gt;
/// </summary>
public class Shimmer : TemplatedControl
{
    public static readonly StyledProperty<IBrush?> BaseColorProperty =
        AvaloniaProperty.Register<Shimmer, IBrush?>(nameof(BaseColor));

    public static readonly StyledProperty<IBrush?> HighlightColorProperty =
        AvaloniaProperty.Register<Shimmer, IBrush?>(nameof(HighlightColor));

    /// <summary>扫光起点（只读）：负的控件宽度，让亮带从画面外开始。</summary>
    public static readonly DirectProperty<Shimmer, double> SweepStartProperty =
        AvaloniaProperty.RegisterDirect<Shimmer, double>(
            nameof(SweepStart), shimmer => shimmer.SweepStart);

    /// <summary>扫光终点（只读）：正的控件宽度，让亮带跑到画面外。</summary>
    public static readonly DirectProperty<Shimmer, double> SweepEndProperty =
        AvaloniaProperty.RegisterDirect<Shimmer, double>(
            nameof(SweepEnd), shimmer => shimmer.SweepEnd);

    private double _sweepStart;
    private double _sweepEnd;

    /// <summary>占位底色，默认跟随主题的 <c>ShimmerFill</c>（深色下等同 ControlFill）。</summary>
    public IBrush? BaseColor
    {
        get => GetValue(BaseColorProperty);
        set => SetValue(BaseColorProperty, value);
    }

    /// <summary>扫光颜色，默认是同色更亮的 <c>ShimmerHighlight</c>。</summary>
    public IBrush? HighlightColor
    {
        get => GetValue(HighlightColorProperty);
        set => SetValue(HighlightColorProperty, value);
    }

    /// <summary>扫光起点（px）：-Bounds.Width，宽度变化时自动更新。</summary>
    public double SweepStart => -Bounds.Width;

    /// <summary>扫光终点（px）：+Bounds.Width，宽度变化时自动更新。</summary>
    public double SweepEnd => Bounds.Width;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == BoundsProperty)
            UpdateSweepValues();
    }

    private void UpdateSweepValues()
    {
        if (Math.Abs(SweepStart - _sweepStart) > double.Epsilon)
        {
            RaisePropertyChanged(SweepStartProperty, _sweepStart, SweepStart);
            _sweepStart = SweepStart;
        }

        if (Math.Abs(SweepEnd - _sweepEnd) > double.Epsilon)
        {
            RaisePropertyChanged(SweepEndProperty, _sweepEnd, SweepEnd);
            _sweepEnd = SweepEnd;
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        // 样式动画的开关：只在可视树里扫，摘下来就停
        PseudoClasses.Set(":running", true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        PseudoClasses.Set(":running", false);
        base.OnDetachedFromVisualTree(e);
    }
}
