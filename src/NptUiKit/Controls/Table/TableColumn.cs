using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace Npt.UiKit.Table;

/// <summary>
/// 简洁列定义：一行搞定表头、排序、单元格（含编辑）。
///
///   &lt;kit:TableColumn Header="名称" Property="Name" Width="*" /&gt;
///   &lt;kit:TableColumn Header="备注" Property="Note" Width="200" IsReadOnly="True" /&gt;
///
/// 也可以只给 Header + CellTemplate 做自定义单元格（不传 Property 即不排序、不编辑）。
/// </summary>
public class TableColumn : TableViewColumn
{
    public static readonly StyledProperty<string?> PropertyProperty =
        AvaloniaProperty.Register<TableColumn, string?>(nameof(Property));

    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<TableColumn, bool>(nameof(IsReadOnly));

    public static readonly StyledProperty<HorizontalAlignment> HeaderAlignmentProperty =
        AvaloniaProperty.Register<TableColumn, HorizontalAlignment>(nameof(HeaderAlignment), HorizontalAlignment.Left);

    /// <summary>行对象上要显示/编辑的属性名。</summary>
    public string? Property
    {
        get => GetValue(PropertyProperty);
        set => SetValue(PropertyProperty, value);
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

    public TableColumn()
    {
        Apply();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == HeaderProperty ||
            change.Property == PropertyProperty ||
            change.Property == IsReadOnlyProperty ||
            change.Property == HeaderAlignmentProperty)
        {
            Apply();
        }
    }

    private void Apply()
    {
        if (string.IsNullOrEmpty(Property))
            return;

        // 表头：自动换成可点击排序的列头控件
        if (Header is string text && !string.IsNullOrWhiteSpace(text))
        {
            Header = new TableHeaderButton(text, Property) { HeaderAlignment = HeaderAlignment };
        }
        else if (Header is TableHeaderButton button)
        {
            button.HeaderAlignment = HeaderAlignment;
        }

        // 单元格：默认就是"输入框"样式的可编辑单元格，只读列则不可编辑
        CellTemplate ??= new FuncDataTemplate<object>((row, _) => new EditableCell(row, Property, IsReadOnly));
    }
}
