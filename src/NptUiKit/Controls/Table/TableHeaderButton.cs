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

        // 表头固定行高，和单元格一致；点击区域整块铺满
        Height = EditableCell.RowHeight;
        MinHeight = EditableCell.RowHeight;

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

        var width = host.Bounds.Width - host.Padding.Left - host.Padding.Right;

        // 高度用固定行高（不跟随内容高度），否则点击区域只有文字那么高
        if (width > 1 && (double.IsNaN(Width) || Math.Abs(Width - width) > 0.5))
            Width = width;
    }
}
