using Avalonia;
using Avalonia.Controls;

namespace Npt.UiKit;

/// <summary>
/// 蜂窝布局面板：按六边形网格交错排布子元素，奇数行整体水平偏移半个单元，
/// 行距为 0.75 × 单元高度；宽度不够时自动换行。
/// </summary>
/// <remarks>
/// <para>水平步距 = <see cref="ItemWidth"/> + <see cref="HorizontalSpacing"/>。</para>
/// <para>行步距 = 0.75 × <see cref="ItemHeight"/> + <see cref="VerticalSpacing"/>。</para>
/// <para>
/// 子元素先按单元大小 <see cref="ItemWidth"/> × <see cref="ItemHeight"/> 测量，
/// 再按自身的 DesiredSize 居中放进单元；比单元更大的子元素会溢出单元，
/// 面板的 DesiredSize 会把溢出部分算进去。
/// </para>
/// </remarks>
public class HoneycombPanel : Panel
{
    /// <summary>单元宽度，默认 64。</summary>
    public static readonly StyledProperty<double> ItemWidthProperty =
        AvaloniaProperty.Register<HoneycombPanel, double>(
            nameof(ItemWidth), 64d, coerce: static (_, value) => CoerceSize(value));

    /// <summary>单元高度，默认 72；相邻行按 0.75 倍高度错开。</summary>
    public static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<HoneycombPanel, double>(
            nameof(ItemHeight), 72d, coerce: static (_, value) => CoerceSize(value));

    /// <summary>同一行相邻单元的水平间距，默认 0。</summary>
    public static readonly StyledProperty<double> HorizontalSpacingProperty =
        AvaloniaProperty.Register<HoneycombPanel, double>(
            nameof(HorizontalSpacing), 0d, coerce: static (_, value) => CoerceSpacing(value));

    /// <summary>相邻两行之间的额外垂直间距，默认 0。</summary>
    public static readonly StyledProperty<double> VerticalSpacingProperty =
        AvaloniaProperty.Register<HoneycombPanel, double>(
            nameof(VerticalSpacing), 0d, coerce: static (_, value) => CoerceSpacing(value));

    static HoneycombPanel()
    {
        AffectsMeasure<HoneycombPanel>(
            ItemWidthProperty,
            ItemHeightProperty,
            HorizontalSpacingProperty,
            VerticalSpacingProperty);

        AffectsArrange<HoneycombPanel>(
            ItemWidthProperty,
            ItemHeightProperty,
            HorizontalSpacingProperty,
            VerticalSpacingProperty);
    }

    public HoneycombPanel()
    {
        ClipToBounds = true;
    }

    /// <summary>单元宽度，默认 64；小于等于 0 的值按 1 处理。</summary>
    public double ItemWidth
    {
        get => GetValue(ItemWidthProperty);
        set => SetValue(ItemWidthProperty, value);
    }

    /// <summary>单元高度，默认 72；小于等于 0 的值按 1 处理。</summary>
    public double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }

    /// <summary>同一行相邻单元的水平间距，负值按 0 处理。</summary>
    public double HorizontalSpacing
    {
        get => GetValue(HorizontalSpacingProperty);
        set => SetValue(HorizontalSpacingProperty, value);
    }

    /// <summary>相邻两行之间的额外垂直间距，负值按 0 处理。</summary>
    public double VerticalSpacing
    {
        get => GetValue(VerticalSpacingProperty);
        set => SetValue(VerticalSpacingProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var cell = new Size(ItemWidth, ItemHeight);

        foreach (var child in Children)
            child.Measure(cell);

        var (slots, grid) = BuildLayout(availableSize.Width);
        var width = grid.Width;
        var height = grid.Height;

        foreach (var slot in slots)
        {
            width = Math.Max(width, slot.Bounds.Right);
            height = Math.Max(height, slot.Bounds.Bottom);
        }

        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var (slots, _) = BuildLayout(finalSize.Width);

        foreach (var slot in slots)
            slot.Child.Arrange(slot.Bounds);

        return finalSize;
    }

    /// <summary>
    /// 按给定宽度把子元素排成蜂窝网格：偶数行不偏移，奇数行右移半个水平步距。
    /// 返回每个子元素的矩形，以及网格本身（不含子元素溢出）的尺寸。
    /// </summary>
    private (List<Slot> Slots, Size Grid) BuildLayout(double width)
    {
        var slots = new List<Slot>(Children.Count);
        var cellWidth = ItemWidth;
        var cellHeight = ItemHeight;
        var hPitch = cellWidth + HorizontalSpacing;
        var vPitch = cellHeight * 0.75 + VerticalSpacing;
        var count = Children.Count;
        var gridWidth = 0d;
        var gridHeight = 0d;
        var index = 0;

        for (var row = 0; index < count; row++)
        {
            // 奇数行整体右移半个单元，正好嵌进上一行的空隙
            var offset = row % 2 == 1 ? hPitch / 2 : 0;
            var capacity = GetRowCapacity(width, offset, hPitch, count);
            var take = Math.Min(capacity, count - index);

            for (var column = 0; column < take; column++)
            {
                var child = Children[index + column];
                var desired = child.DesiredSize;

                // 单元左上角 + 在单元内居中
                var x = offset + column * hPitch + (cellWidth - desired.Width) / 2;
                var y = row * vPitch + (cellHeight - desired.Height) / 2;
                slots.Add(new Slot(child, new Rect(x, y, desired.Width, desired.Height)));
            }

            gridWidth = Math.Max(gridWidth, offset + take * hPitch - HorizontalSpacing);
            gridHeight = Math.Max(gridHeight, row * vPitch + cellHeight);
            index += take;
        }

        return (slots, new Size(gridWidth, gridHeight));
    }

    /// <summary>这一行能放下几个单元：宽度无限时不换行；宽度再小也至少放一个。</summary>
    private int GetRowCapacity(double width, double offset, double hPitch, int count)
    {
        if (!double.IsFinite(width))
            return count;

        var capacity = (int)Math.Floor((width + HorizontalSpacing - offset) / hPitch);
        return Math.Clamp(capacity, 1, count);
    }

    private static double CoerceSize(double value) => double.IsFinite(value) ? Math.Max(1d, value) : 1d;

    private static double CoerceSpacing(double value) => double.IsFinite(value) ? Math.Max(0d, value) : 0d;

    private readonly record struct Slot(Control Child, Rect Bounds);
}
