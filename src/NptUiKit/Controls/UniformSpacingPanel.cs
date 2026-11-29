using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Npt.UiKit;

/// <summary>
/// 等间距布局面板：子元素按自身 <see cref="Layoutable.DesiredSize"/> 沿一个方向排开，
/// 相邻元素间距固定，放不下时自动换行；只有布局、没有样式文件。
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Orientation"/> 为 <see cref="Orientation.Horizontal"/> 时从左到右排、一行放不下换到下一行；
/// 为 <see cref="Orientation.Vertical"/> 时从上到下排、一列放不下换到下一列。
/// </para>
/// <para>
/// <see cref="ItemSpacing"/> 是同一行（列）里相邻元素的间距，<see cref="LineSpacing"/> 是行（列）之间的间距。
/// 子元素保留自己的尺寸，不同宽高的块可以混排。
/// </para>
/// <para>
/// <see cref="Wrap"/> 默认 <c>true</c>；关闭后只排一行（列），超出的部分由 <c>ClipToBounds</c>
/// （默认 <c>true</c>）裁掉，不会抛异常。
/// </para>
/// </remarks>
public class UniformSpacingPanel : Panel
{
    /// <summary>排布方向，默认 <see cref="Orientation.Horizontal"/>。</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<UniformSpacingPanel, Orientation>(
            nameof(Orientation),
            Orientation.Horizontal);

    /// <summary>同一行（列）里相邻元素的间距，默认 8。</summary>
    public static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<UniformSpacingPanel, double>(
            nameof(ItemSpacing),
            8d,
            coerce: static (_, value) => CoerceSpacing(value));

    /// <summary>行与行（列与列）之间的间距，默认 8。</summary>
    public static readonly StyledProperty<double> LineSpacingProperty =
        AvaloniaProperty.Register<UniformSpacingPanel, double>(
            nameof(LineSpacing),
            8d,
            coerce: static (_, value) => CoerceSpacing(value));

    /// <summary>是否自动换行，默认 true；关闭时只排一行（列）。</summary>
    public static readonly StyledProperty<bool> WrapProperty =
        AvaloniaProperty.Register<UniformSpacingPanel, bool>(nameof(Wrap), true);

    /// <summary>换行判断的浮点容差：正好铺满一行时不要因为误差多折一行。</summary>
    private const double WrapTolerance = 0.01;

    static UniformSpacingPanel()
    {
        AffectsMeasure<UniformSpacingPanel>(
            OrientationProperty,
            ItemSpacingProperty,
            LineSpacingProperty,
            WrapProperty);

        AffectsArrange<UniformSpacingPanel>(
            OrientationProperty,
            ItemSpacingProperty,
            LineSpacingProperty,
            WrapProperty);
    }

    public UniformSpacingPanel()
    {
        ClipToBounds = true;
    }

    /// <summary>排布方向，默认 <see cref="Orientation.Horizontal"/>。</summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>同一行（列）里相邻元素的间距，负值按 0 处理。</summary>
    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>行与行（列与列）之间的间距，负值按 0 处理。</summary>
    public double LineSpacing
    {
        get => GetValue(LineSpacingProperty);
        set => SetValue(LineSpacingProperty, value);
    }

    /// <summary>是否自动换行，默认 true。</summary>
    public bool Wrap
    {
        get => GetValue(WrapProperty);
        set => SetValue(WrapProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 0)
            return default;

        foreach (var child in Children)
            child.Measure(availableSize);

        // 水平方向按可用宽度分行，垂直方向按可用高度分列
        var limit = Orientation == Orientation.Horizontal ? availableSize.Width : availableSize.Height;
        var (_, size) = BuildLayout(limit);

        return size;
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count == 0)
            return finalSize;

        var limit = Orientation == Orientation.Horizontal ? finalSize.Width : finalSize.Height;
        var (bounds, _) = BuildLayout(limit);

        for (var i = 0; i < bounds.Count; i++)
            Children[i].Arrange(bounds[i]);

        return finalSize;
    }

    /// <summary>
    /// 按主方向的可用长度算一遍排布，测量和排布共用：
    /// 返回每个子元素的矩形，以及排布本身的自然尺寸。
    /// </summary>
    private (List<Rect> Bounds, Size Size) BuildLayout(double primaryLimit)
    {
        var horizontal = Orientation == Orientation.Horizontal;
        var wrap = Wrap && double.IsFinite(primaryLimit);
        var bounds = new List<Rect>(Children.Count);

        // 当前行（列）已用长度（下一个元素的起点）、当前行（列）的交叉尺寸、下一行（列）的起点
        var used = 0d;
        var lineCross = 0d;
        var lineStart = 0d;
        var lineCount = 0;
        var maxLine = 0d;

        foreach (var child in Children)
        {
            var desired = child.DesiredSize;
            var mainSize = horizontal ? desired.Width : desired.Height;
            var crossSize = horizontal ? desired.Height : desired.Width;

            // 换行：这一行已经有元素，再放一个就超了。宽度再小也至少放一个。
            if (wrap && lineCount > 0 && used + mainSize > primaryLimit + WrapTolerance)
            {
                maxLine = Math.Max(maxLine, used - ItemSpacing);
                lineStart += lineCross + LineSpacing;
                used = 0;
                lineCross = 0;
                lineCount = 0;
            }

            bounds.Add(horizontal
                ? new Rect(used, lineStart, desired.Width, desired.Height)
                : new Rect(lineStart, used, desired.Width, desired.Height));

            used += mainSize + ItemSpacing;
            lineCross = Math.Max(lineCross, crossSize);
            lineCount++;
        }

        // 最后一行（列）也要计入自然尺寸
        maxLine = Math.Max(maxLine, used - ItemSpacing);

        var natural = horizontal
            ? new Size(maxLine, lineStart + lineCross)
            : new Size(lineStart + lineCross, maxLine);

        return (bounds, natural);
    }

    private static double CoerceSpacing(double value) => double.IsFinite(value) ? Math.Max(0d, value) : 0d;
}
