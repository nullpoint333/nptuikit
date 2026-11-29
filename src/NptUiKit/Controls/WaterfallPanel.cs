using Avalonia;
using Avalonia.Controls;

namespace Npt.UiKit;

/// <summary>
/// 瀑布流布局面板：多列排布，按顺序把每个子元素放进当前最矮的一列，
/// 列宽平均分配、面板高度自动撑开；只有布局、没有样式文件。
/// </summary>
/// <remarks>
/// <para>
/// 列数由 <see cref="Columns"/> 决定；为 0 时按
/// <c>floor((可用宽度 + ColumnSpacing) / (MinColumnWidth + ColumnSpacing))</c> 自动计算，至少一列。
/// </para>
/// <para>
/// 列宽 = <c>(可用宽度 - ColumnSpacing × (列数 - 1)) / 列数</c>；子元素按列宽、无限高度测量，
/// 文字和内容会在列宽内自然换行，卡片高度由内容（或显式 Height）决定。
/// </para>
/// <para>
/// <see cref="Avalonia.Layout.Layoutable.DesiredSize"/> 的高度取最高一列，宽度取可用宽度；可用宽度无限时按
/// <see cref="MinColumnWidth"/> 宽排一列。超出面板的内容由 <c>ClipToBounds</c>（默认 <c>true</c>）裁掉。
/// </para>
/// </remarks>
public class WaterfallPanel : Panel
{
    /// <summary>列数，默认 0（按 <see cref="MinColumnWidth"/> 自动计算）。</summary>
    public static readonly StyledProperty<int> ColumnsProperty =
        AvaloniaProperty.Register<WaterfallPanel, int>(
            nameof(Columns),
            0,
            coerce: static (_, value) => Math.Max(0, value));

    /// <summary>自动列数时的最小列宽，默认 180；小于 1 按 1 处理。</summary>
    public static readonly StyledProperty<double> MinColumnWidthProperty =
        AvaloniaProperty.Register<WaterfallPanel, double>(
            nameof(MinColumnWidth),
            180d,
            coerce: static (_, value) => CoerceSize(value));

    /// <summary>列与列之间的间距，默认 12；负值按 0 处理。</summary>
    public static readonly StyledProperty<double> ColumnSpacingProperty =
        AvaloniaProperty.Register<WaterfallPanel, double>(
            nameof(ColumnSpacing),
            12d,
            coerce: static (_, value) => CoerceSpacing(value));

    /// <summary>同一列内相邻卡片的间距，默认 12；负值按 0 处理。</summary>
    public static readonly StyledProperty<double> RowSpacingProperty =
        AvaloniaProperty.Register<WaterfallPanel, double>(
            nameof(RowSpacing),
            12d,
            coerce: static (_, value) => CoerceSpacing(value));

    static WaterfallPanel()
    {
        AffectsMeasure<WaterfallPanel>(
            ColumnsProperty,
            MinColumnWidthProperty,
            ColumnSpacingProperty,
            RowSpacingProperty);

        AffectsArrange<WaterfallPanel>(
            ColumnsProperty,
            MinColumnWidthProperty,
            ColumnSpacingProperty,
            RowSpacingProperty);
    }

    public WaterfallPanel()
    {
        ClipToBounds = true;
    }

    /// <summary>列数，0 表示按最小列宽自动计算；负值按 0 处理。</summary>
    public int Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    /// <summary>自动列数时的最小列宽，默认 180。</summary>
    public double MinColumnWidth
    {
        get => GetValue(MinColumnWidthProperty);
        set => SetValue(MinColumnWidthProperty, value);
    }

    /// <summary>列与列之间的间距，默认 12。</summary>
    public double ColumnSpacing
    {
        get => GetValue(ColumnSpacingProperty);
        set => SetValue(ColumnSpacingProperty, value);
    }

    /// <summary>同一列内相邻卡片的间距，默认 12。</summary>
    public double RowSpacing
    {
        get => GetValue(RowSpacingProperty);
        set => SetValue(RowSpacingProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 0)
            return default;

        var columns = ResolveColumnCount(availableSize.Width);
        var columnWidth = ResolveColumnWidth(columns, availableSize.Width);

        // 按列宽、无限高度量：卡片高度由内容在列宽内的自然换行结果决定
        var childSize = new Size(columnWidth, double.PositiveInfinity);

        foreach (var child in Children)
            child.Measure(childSize);

        var (_, height, naturalWidth) = BuildLayout(availableSize.Width);
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : naturalWidth;

        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var (placements, _, _) = BuildLayout(finalSize.Width);

        foreach (var placement in placements)
            placement.Child.Arrange(placement.Bounds);

        return finalSize;
    }

    /// <summary>
    /// 按给定宽度算一遍排布，测量和排布共用：按顺序把每个子元素放进当前最矮的列，
    /// 同高时取最左列。返回每个子元素的矩形、最高列高度和自然宽度。
    /// </summary>
    private (List<Placement> Placements, double Height, double NaturalWidth) BuildLayout(double width)
    {
        var columns = ResolveColumnCount(width);
        var columnWidth = ResolveColumnWidth(columns, width);

        // 每列下一个可用位置的 y（已含 RowSpacing）
        var columnBottoms = new double[columns];
        var placements = new List<Placement>(Children.Count);
        var height = 0d;

        foreach (var child in Children)
        {
            var target = 0;

            for (var i = 1; i < columns; i++)
            {
                if (columnBottoms[i] < columnBottoms[target])
                    target = i;
            }

            var itemHeight = child.DesiredSize.Height;
            var x = target * (columnWidth + ColumnSpacing);
            var y = columnBottoms[target];

            placements.Add(new Placement(child, new Rect(x, y, columnWidth, itemHeight)));

            columnBottoms[target] = y + itemHeight + RowSpacing;
            height = Math.Max(height, y + itemHeight);
        }

        var naturalWidth = columns * columnWidth + ColumnSpacing * (columns - 1);

        return (placements, height, naturalWidth);
    }

    /// <summary>列数：显式 Columns 优先；0 时按最小列宽和可用宽度自动算，至少一列。</summary>
    private int ResolveColumnCount(double width)
    {
        if (Columns > 0)
            return Columns;

        if (!double.IsFinite(width) || width <= 0)
            return 1;

        var count = (int)Math.Floor((width + ColumnSpacing) / (MinColumnWidth + ColumnSpacing));

        return Math.Max(1, count);
    }

    /// <summary>列宽 = (可用宽度 - 列间距 × (列数 - 1)) / 列数；宽度无限时用最小列宽。</summary>
    private double ResolveColumnWidth(int columns, double width)
    {
        if (!double.IsFinite(width))
            return MinColumnWidth;

        return Math.Max(0d, (width - ColumnSpacing * (columns - 1)) / columns);
    }

    private static double CoerceSize(double value) => double.IsFinite(value) ? Math.Max(1d, value) : 1d;

    private static double CoerceSpacing(double value) => double.IsFinite(value) ? Math.Max(0d, value) : 0d;

    private readonly record struct Placement(Control Child, Rect Bounds);
}
