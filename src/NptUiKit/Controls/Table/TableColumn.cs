using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;

namespace Npt.UiKit.Table;

/// <summary>
/// 简洁列定义：一行搞定表头、排序、单元格。
///
///   &lt;TableColumn Header="名称" Property="Name" Width="*" /&gt;
///   &lt;TableColumn Header="时间" Property="Time" SortMemberPath="StartedAt" /&gt;
///   &lt;TableColumn Header="备注" Property="Note" Width="200" IsReadOnly="True" /&gt;
///
/// 只读列渲染成纯文本单元格（更轻、右键菜单能正常弹出）；可编辑列用 EditableCell。
/// </summary>
public class TableColumn : TableViewColumn
{
    public static readonly StyledProperty<string?> PropertyProperty =
        AvaloniaProperty.Register<TableColumn, string?>(nameof(Property));

    public static readonly StyledProperty<string?> SortMemberPathProperty =
        AvaloniaProperty.Register<TableColumn, string?>(nameof(SortMemberPath));

    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<TableColumn, bool>(nameof(IsReadOnly));

    public static readonly StyledProperty<HorizontalAlignment> HeaderAlignmentProperty =
        AvaloniaProperty.Register<TableColumn, HorizontalAlignment>(nameof(HeaderAlignment), HorizontalAlignment.Left);

    public static readonly StyledProperty<FlyoutBase?> HeaderFlyoutProperty =
        AvaloniaProperty.Register<TableColumn, FlyoutBase?>(nameof(HeaderFlyout));

    public static readonly StyledProperty<FlyoutBase?> CellFlyoutProperty =
        AvaloniaProperty.Register<TableColumn, FlyoutBase?>(nameof(CellFlyout));

    public static readonly StyledProperty<double> CellFontSizeProperty =
        AvaloniaProperty.Register<TableColumn, double>(nameof(CellFontSize), defaultValue: double.NaN);

    public static readonly StyledProperty<HorizontalAlignment> CellTextAlignmentProperty =
        AvaloniaProperty.Register<TableColumn, HorizontalAlignment>(nameof(CellTextAlignment), HorizontalAlignment.Left);

    /// <summary>行对象上要显示/编辑的属性名。</summary>
    public string? Property
    {
        get => GetValue(PropertyProperty);
        set => SetValue(PropertyProperty, value);
    }

    /// <summary>排序字段（可以和显示字段不同，例如显示 Time、排序 StartedAt）。</summary>
    public string? SortMemberPath
    {
        get => GetValue(SortMemberPathProperty);
        set => SetValue(SortMemberPathProperty, value);
    }

    /// <summary>是否只读（只影响单元格，表头照常排序）。</summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    public HorizontalAlignment HeaderAlignment
    {
        get => GetValue(HeaderAlignmentProperty);
        set => SetValue(HeaderAlignmentProperty, value);
    }

    /// <summary>只读单元格文字对齐（数字列用 Right + 等宽数字）。</summary>
    public HorizontalAlignment CellTextAlignment
    {
        get => GetValue(CellTextAlignmentProperty);
        set => SetValue(CellTextAlignmentProperty, value);
    }

    /// <summary>该列表头的右键菜单（不设则用默认的排序/对齐/隐藏菜单，或整表 HeaderFlyout）。</summary>
    public FlyoutBase? HeaderFlyout
    {
        get => GetValue(HeaderFlyoutProperty);
        set => SetValue(HeaderFlyoutProperty, value);
    }

    /// <summary>该列单元格的右键菜单（不设则用 TableView 的 ContextFlyout）。</summary>
    public FlyoutBase? CellFlyout
    {
        get => GetValue(CellFlyoutProperty);
        set => SetValue(CellFlyoutProperty, value);
    }

    /// <summary>单元格字号（NaN = 跟随默认 14）。</summary>
    public double CellFontSize
    {
        get => GetValue(CellFontSizeProperty);
        set => SetValue(CellFontSizeProperty, value);
    }

    public TableColumn()
    {
        Apply();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == HeaderProperty ||
            change.Property == PropertyProperty ||
            change.Property == SortMemberPathProperty ||
            change.Property == IsReadOnlyProperty ||
            change.Property == HeaderAlignmentProperty ||
            change.Property == CellFontSizeProperty ||
            change.Property == CellTextAlignmentProperty)
        {
            Apply();
        }
    }

    private void Apply()
    {
        var sortPath = SortMemberPath is { Length: > 0 } sort ? sort : Property;

        // 表头：自动换成可点击排序的列头控件
        if (Header is string text && !string.IsNullOrWhiteSpace(text))
        {
            // sortPath 可能为空（列只显示不排序），TableHeaderButton 要求非 null
            Header = new TableHeaderButton(text, sortPath ?? string.Empty) { HeaderAlignment = HeaderAlignment };
        }
        else if (Header is TableHeaderButton button && sortPath is { Length: > 0 })
        {
            button.HeaderAlignment = HeaderAlignment;
            button.PropertyName = sortPath;
        }

        if (Property is not { Length: > 0 } property)
            return;

        // 单元格：只读 → 纯文本；否则 → 可编辑输入框
        CellTemplate ??= IsReadOnly
            ? BuildTextTemplate(property, CellFontSize, CellTextAlignment)
            : new FuncDataTemplate<object>((row, _) =>
                new EditableCell(row, property) { CellFontSize = ResolveFontSize(CellFontSize) });
    }

    private static double ResolveFontSize(double configured) => double.IsNaN(configured) ? 14 : configured;

    private static IDataTemplate BuildTextTemplate(string property, double fontSize, HorizontalAlignment alignment)
        => new FuncDataTemplate<object>((_, _) =>
        {
            var text = new TextBlock
            {
                Margin = new Thickness(10, 0),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                TextAlignment = alignment switch
                {
                    HorizontalAlignment.Right => TextAlignment.Right,
                    HorizontalAlignment.Center => TextAlignment.Center,
                    _ => TextAlignment.Left
                },
                TextTrimming = TextTrimming.CharacterEllipsis,
                Classes = { "table-cell-text" }
            };

            if (!double.IsNaN(fontSize))
                text.FontSize = fontSize;

            text.Bind(TextBlock.TextProperty, new Avalonia.Data.Binding(property));
            return text;
        });
}
