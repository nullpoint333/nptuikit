using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// 表格列头按钮：铺满整个列头单元格，支持靠左/居中、点击排序、右侧拖动改列宽。
/// 分隔线由模板画在格子内部（不会超出表头高度），最后一列不画收尾线。
/// </summary>
public sealed class TableHeaderButton : Button
{
    /// <summary>表头行高：和数据行保持一致。</summary>
    public const double HeaderHeight = EditableCell.RowHeight;

    /// <summary>右边缘拉伸热区宽度（宽一点更好抓）。</summary>
    private const double GripWidth = 12;

    public static readonly StyledProperty<string> HeaderTextProperty =
        AvaloniaProperty.Register<TableHeaderButton, string>(nameof(HeaderText), string.Empty);

    public static readonly StyledProperty<string?> PropertyNameProperty =
        AvaloniaProperty.Register<TableHeaderButton, string?>(nameof(PropertyName));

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

    private TableViewColumnHeader? _hostHeader;
    private TableView? _table;
    private bool _isLast;
    private bool _resizing;
    private TableViewColumn? _leftColumn;
    private TableViewColumn? _rightColumn;
    private double _leftStartWidth;
    private double _rightStartWidth;
    private double _resizeStartX;

    public TableHeaderButton(string header, string property)
        : this()
    {
        HeaderText = header;
        PropertyName = property;
    }

    public TableHeaderButton()
    {
        _text = new TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center,
            Classes = { "table-header-text" }
        };

        _panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        _panel.Children.Add(_text);
        _panel.Children.Add(_glyph);

        Content = _panel;
        Classes.Add("table-header-cell");

        // 表头行高跟随 TableLayout.RowHeight（默认 34）；宽度跟随列头单元格拉伸
        Height = HeaderHeight;
        MinHeight = HeaderHeight;
        HorizontalAlignment = HorizontalAlignment.Stretch;

        LayoutUpdated += (_, _) =>
        {
            SyncToHostHeader();
            UpdateIsLast();
            SyncHeight();
        };
    }

    /// <summary>列头显示的文字。</summary>
    public string HeaderText
    {
        get => GetValue(HeaderTextProperty);
        set => SetValue(HeaderTextProperty, value);
    }

    /// <summary>排序用的属性名。</summary>
    public string? PropertyName
    {
        get => GetValue(PropertyNameProperty);
        set => SetValue(PropertyNameProperty, value);
    }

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

    // ---------------------------------------------------------------- 布局同步

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (this.FindAncestorOfType<TableView>() is { } table)
            TableViewChrome.EnsureCompact(table);

        if (this.FindAncestorOfType<TableViewColumnHeader>() is { } host && !ReferenceEquals(host, _hostHeader))
        {
            _hostHeader = host;

            // Tunnel：整块表头（文字两侧 / 内边距 / 空白处）都能点击排序
            host.AddHandler(PointerPressedEvent, OnHeaderPointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
            host.AddHandler(PointerMovedEvent, OnHeaderPointerMoved, RoutingStrategies.Bubble, handledEventsToo: true);
            host.AddHandler(PointerReleasedEvent, OnHeaderPointerReleased, RoutingStrategies.Bubble, handledEventsToo: true);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_hostHeader is not null)
        {
            _hostHeader.RemoveHandler(PointerPressedEvent, OnHeaderPointerPressed);
            _hostHeader.RemoveHandler(PointerMovedEvent, OnHeaderPointerMoved);
            _hostHeader.RemoveHandler(PointerReleasedEvent, OnHeaderPointerReleased);
        }

        _hostHeader = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void SyncHeight()
    {
        var rowHeight = this.FindAncestorOfType<TableView>() is { } table
            ? TableLayout.GetRowHeight(table)
            : HeaderHeight;

        if (Math.Abs(Height - rowHeight) > 0.5)
        {
            Height = rowHeight;
            MinHeight = rowHeight;
        }
    }

    private void SyncToHostHeader()
    {
        // 宽度交给布局：列头单元格拉伸，表头按钮跟着铺满。
        // 之前在这里按容器宽度反写 Width，首帧容器宽度还是"内容宽度"，
        // 会把表头锁成错位状态（切页签重排后才正常）。
    }

    /// <summary>判定是不是最后一列（同一行只保留最后一个，不画收尾分隔线）。</summary>
    private void UpdateIsLast()
    {
        if (_hostHeader?.GetVisualParent() is not { } parent)
            return;

        var siblings = parent.GetVisualChildren()
            .OfType<TableViewColumnHeader>()
            .ToList();

        var isLast = siblings.Count == 0 || siblings.MaxBy(header => header.Bounds.X) == _hostHeader;

        if (isLast == _isLast)
            return;

        _isLast = isLast;

        if (isLast)
            Classes.Add("table-header-last");
        else
            Classes.Remove("table-header-last");
    }

    // ---------------------------------------------------------------- 点击：排序 / 拖动列宽

    private void OnHeaderPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_hostHeader is null)
            return;

        // 内置的列宽拖动手柄（已被隐藏）或其它 Thumb 上的操作不触发排序
        if (e.Source is Visual source && source.FindAncestorOfType<Thumb>() is not null)
            return;

        var point = e.GetCurrentPoint(_hostHeader);

        if (!point.Properties.IsLeftButtonPressed)
        {
            if (point.Properties.IsRightButtonPressed)
            {
                ShowColumnMenu();
                e.Handled = true;
            }

            return;
        }

        var position = e.GetPosition(_hostHeader);

        if (_hostHeader.Column is { } column && position.X >= _hostHeader.Bounds.Width - GripWidth)
        {
            BeginResize(column, e);
            e.Pointer.Capture(_hostHeader);
            e.Handled = true;
            return;
        }

        if (PropertyName is { Length: > 0 } sortProperty && this.FindAncestorOfType<TableView>() is { } table)
            TableSort.SortBy(table, sortProperty);
    }

    private void BeginResize(TableViewColumn column, PointerPressedEventArgs e)
    {
        _table ??= this.FindAncestorOfType<TableView>();
        _resizing = true;
        _leftColumn = column;
        _rightColumn = null;
        _leftStartWidth = column.ActualWidth > 1 ? column.ActualWidth : _hostHeader?.Bounds.Width ?? 100;
        _rightStartWidth = 0;

        if (_table is not null)
        {
            var visible = _table.Columns.Where(item => item.IsVisible).ToList();
            var index = visible.IndexOf(column);

            if (index >= 0 && index + 1 < visible.Count)
            {
                _rightColumn = visible[index + 1];
                _rightStartWidth = _rightColumn.ActualWidth;
            }

            _resizeStartX = e.GetPosition(_table).X;
        }
        else
        {
            _resizeStartX = e.GetPosition(this).X;
        }
    }

    /// <summary>表头右键菜单：排序 / 对齐 / 隐藏 / 重置列宽。</summary>
    private void ShowColumnMenu()
    {
        var column = _hostHeader?.Column;

        // 列级 / 整表自定义菜单优先（可绑定命令）
        var custom = (column as TableColumn)?.HeaderFlyout;

        if (custom is null && this.FindAncestorOfType<TableView>() is { } owner)
            custom = TableContextMenu.GetHeaderFlyout(owner);

        if (custom is not null)
        {
            custom.ShowAt(this);
            return;
        }

        var flyout = new MenuFlyout();

        if (PropertyName is { Length: > 0 } property && this.FindAncestorOfType<TableView>() is { } table)
        {
            flyout.Items.Add(Menu("升序", () => TableSort.Sort(table, property, descending: false)));
            flyout.Items.Add(Menu("降序", () => TableSort.Sort(table, property, descending: true)));
            flyout.Items.Add(new Separator());
        }

        flyout.Items.Add(Menu("表头靠左", () => HeaderAlignment = HorizontalAlignment.Left));
        flyout.Items.Add(Menu("表头居中", () => HeaderAlignment = HorizontalAlignment.Center));

        if (column is not null)
        {
            flyout.Items.Add(new Separator());
            flyout.Items.Add(Menu("隐藏此列", () => column.IsVisible = false));
            flyout.Items.Add(Menu("重置列宽", () => column.Width = new GridLength(120)));
        }

        flyout.ShowAt(this);
    }

    private static MenuItem Menu(string header, Action action)
    {
        var item = new MenuItem { Header = header };
        item.Click += (_, _) => action();
        return item;
    }

    private void OnHeaderPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_hostHeader is null)
            return;

        if (_resizing)
        {
            ApplyResize(e);
            e.Handled = true;
            return;
        }

        // 靠近右边缘时光标提示可以拖列宽
        var position = e.GetPosition(_hostHeader);
        var nearGrip = _hostHeader.Column is not null && position.X >= _hostHeader.Bounds.Width - GripWidth;
        _hostHeader.Cursor = nearGrip ? new Cursor(StandardCursorType.SizeWestEast) : null;
    }

    /// <summary>
    /// 拖动分隔条：左边的列跟着指针变宽/变窄，宽度由**右边相邻列**补偿（而不是让星号列去吸收），
    /// 两边都受各自的 MinWidth 限制。
    /// </summary>
    private void ApplyResize(PointerEventArgs e)
    {
        if (_leftColumn is null)
            return;

        var current = _table is not null ? e.GetPosition(_table).X : e.GetPosition(this).X;
        var delta = current - _resizeStartX;

        var minLeft = Math.Max(32, _leftColumn.MinWidth);
        var newLeft = Math.Max(minLeft, _leftStartWidth + delta);

        if (_rightColumn is null)
        {
            _leftColumn.Width = new GridLength(newLeft);
            return;
        }

        var minRight = Math.Max(32, _rightColumn.MinWidth);
        var maxLeft = _leftStartWidth + Math.Max(0, _rightStartWidth - minRight);
        newLeft = Math.Clamp(newLeft, minLeft, Math.Max(minLeft, maxLeft));

        var applied = newLeft - _leftStartWidth;
        _leftColumn.Width = new GridLength(newLeft);
        _rightColumn.Width = new GridLength(Math.Max(minRight, _rightStartWidth - applied));
        SyncHeaderWidths();
    }

    /// <summary>列宽被我们改掉后，手动把列头宽度同步一次（不依赖每帧反写）。</summary>
    private void SyncHeaderWidths()
    {
        if (_table is not null)
            TableViewChrome.AlignHeaders(_table);
    }

    private void OnHeaderPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_resizing)
            return;

        _resizing = false;
        _leftColumn = null;
        _rightColumn = null;
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    // ---------------------------------------------------------------- 对齐

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == HeaderTextProperty)
            _text.Text = HeaderText;
        else if (change.Property == HeaderAlignmentProperty)
            ApplyAlignment();
    }

    private void ApplyAlignment()
    {
        var centered = HeaderAlignment == HorizontalAlignment.Center;

        _panel.HorizontalAlignment = centered ? HorizontalAlignment.Center : HorizontalAlignment.Left;
        HorizontalContentAlignment = centered ? HorizontalAlignment.Center : HorizontalAlignment.Left;

        // 靠左时和列内容保持一致（单元格内容左右内边距 10）
        Padding = centered ? new Thickness(0) : new Thickness(10, 0);
    }
}
