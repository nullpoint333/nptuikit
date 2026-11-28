using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// 表格列头按钮：铺满整个列头单元格（点击区域不再只有文字大小），
/// 支持靠左 / 居中两种对齐，点击触发排序。
/// </summary>
public sealed class TableHeaderButton : Button
{
    public static readonly StyledProperty<HorizontalAlignment> HeaderAlignmentProperty =
        AvaloniaProperty.Register<TableHeaderButton, HorizontalAlignment>(nameof(HeaderAlignment), HorizontalAlignment.Left);

    /// <summary>表头行高（比数据行的 34 略矮）。</summary>
    public const double HeaderHeight = 30;

    private readonly StackPanel _panel;
    private readonly TextBlock _text;
    private readonly TextBlock _glyph = new()
    {
        IsVisible = false,
        VerticalAlignment = VerticalAlignment.Center,
        Classes = { "table-sort-glyph" }
    };

    public TableHeaderButton(string header, string property)
    {
        PropertyName = property;

        _text = new TextBlock
        {
            Text = header,
            VerticalAlignment = VerticalAlignment.Center,
            Classes = { "table-header-text" }
        };

        _panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        _panel.Children.Add(_text);
        _panel.Children.Add(_glyph);

        Content = _panel;
        Classes.Add("table-header-cell");

        // 表头固定行高；点击区域铺满整个列头单元格（含内边距）
        Height = HeaderHeight;
        MinHeight = HeaderHeight;

        Click += (_, _) =>
        {
            if (this.FindAncestorOfType<TableView>() is { } table)
                TableSort.SortBy(table, PropertyName);
        };

        LayoutUpdated += (_, _) => SyncToHostHeader();
    }

    /// <summary>排序用的属性名。</summary>
    public string PropertyName { get; }

    public HorizontalAlignment HeaderAlignment
    {
        get => GetValue(HeaderAlignmentProperty);
        set => SetValue(HeaderAlignmentProperty, value);
    }

    public void SetGlyph(string? text)
    {
        _glyph.Text = text ?? string.Empty;
        _glyph.IsVisible = text is { Length: > 0 };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == HeaderAlignmentProperty)
            ApplyAlignment();
    }

    private void ApplyAlignment()
    {
        var centered = HeaderAlignment == HorizontalAlignment.Center;

        _panel.HorizontalAlignment = centered ? HorizontalAlignment.Center : HorizontalAlignment.Left;
        HorizontalContentAlignment = centered ? HorizontalAlignment.Center : HorizontalAlignment.Left;
        Padding = centered ? new Thickness(0) : new Thickness(12, 0);
    }

    /// <summary>
    /// 内置 TableView 的表头内容按自然尺寸排版，这里主动撑满宿主列头单元格，
    /// 保证整块列头都可以点击。
    /// </summary>
    private void SyncToHostHeader()
    {
        if (this.FindAncestorOfType<TableViewColumnHeader>() is not { } host)
            return;

        // 直接用整个宿主的宽度（列头内边距在样式里已清零），点击区域 = 整个表头格子
        var width = host.Bounds.Width;

        if (width > 1 && (double.IsNaN(Width) || Math.Abs(Width - width) > 0.5))
            Width = width;
    }
}
