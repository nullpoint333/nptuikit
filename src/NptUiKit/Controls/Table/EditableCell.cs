using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// 表格单元格：默认就是一个无边框输入框（不需要双击切换）。
///
/// 两种用法：
/// 1) XAML（推荐，表头也写在 XAML 的列定义里）：
///    &lt;kit:EditableCell Property="Name" /&gt;   ← DataContext 就是行数据
/// 2) 代码：new EditableCell(row, "Name")
/// </summary>
public sealed class EditableCell : Border
{
    /// <summary>单元格固定行高。</summary>
    public const double RowHeight = 34;

    public static readonly StyledProperty<string?> PropertyProperty =
        AvaloniaProperty.Register<EditableCell, string?>(nameof(Property));

    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<EditableCell, bool>(nameof(IsReadOnly));

    public static readonly StyledProperty<double> CellFontSizeProperty =
        AvaloniaProperty.Register<EditableCell, double>(nameof(CellFontSize), defaultValue: 14);

    private readonly TextBox _editor;
    private TableView? _table;
    private string _committed = string.Empty;
    private bool _writing;

    public EditableCell()
    {
        Classes.Add("table-cell");
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        Height = RowHeight;
        MinHeight = RowHeight;
        Padding = new Thickness(0);

        _editor = new TextBox
        {
            Height = RowHeight,
            MinHeight = RowHeight,
            ContextMenu = null,
            ContextFlyout = null,
            Classes = { "table-editor-inline" }
        };

        _editor.FontSize = CellFontSize;

        _editor.TextChanged += (_, _) =>
        {
            if (_writing || IsReadOnly)
                return;

            WriteValue(_editor.Text ?? string.Empty);
        };

        _editor.KeyDown += (_, args) =>
        {
            switch (args.Key)
            {
                case Key.Enter:
                    CommitText();
                    args.Handled = true;
                    break;
                case Key.Escape:
                    _writing = true;
                    _editor.Text = _committed;
                    _writing = false;
                    args.Handled = true;
                    break;
            }
        };

        Child = _editor;

        // XAML 用法下 DataContext 就是行对象，随容器回收变化时重新取值
        DataContextChanged += (_, _) => LoadValue();
    }

    public EditableCell(object row, string property, bool readOnly = false)
        : this()
    {
        DataContext = row;
        Property = property;
        IsReadOnly = readOnly;
        LoadValue();
    }

    /// <summary>要读写的属性名（行对象上的属性）。</summary>
    public string? Property
    {
        get => GetValue(PropertyProperty);
        set => SetValue(PropertyProperty, value);
    }

    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>单元格字号。</summary>
    public double CellFontSize
    {
        get => GetValue(CellFontSizeProperty);
        set => SetValue(CellFontSizeProperty, value);
    }

    /// <summary>聚焦并全选（供快捷键 / 外部调用）。</summary>
    public void BeginEdit()
    {
        _editor.Focus();
        _editor.SelectAll();
    }

    public void Select() => BeginEdit();

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == PropertyProperty || change.Property == IsReadOnlyProperty)
        {
            LoadValue();
            ApplyEditability();
        }
        else if (change.Property == CellFontSizeProperty)
        {
            _editor.FontSize = CellFontSize;
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _table = this.FindAncestorOfType<TableView>();

        if (_table is not null)
        {
            _table.PropertyChanged += OnTablePropertyChanged;
            ApplyEditability();
            ApplyLayout();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_table is not null)
            _table.PropertyChanged -= OnTablePropertyChanged;

        _table = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnTablePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TableViewEdit.IsEnabledProperty)
            ApplyEditability();
        else if (e.Property == TableLayout.RowHeightProperty)
            ApplyLayout();
    }

    private void ApplyLayout()
    {
        var rowHeight = _table is null ? RowHeight : TableLayout.GetRowHeight(_table);

        Height = rowHeight;
        MinHeight = rowHeight;
        _editor.Height = rowHeight;
        _editor.MinHeight = rowHeight;
    }

    private void ApplyEditability()
        => _editor.IsReadOnly = IsReadOnly || !TableViewEdit.CanEdit(this);

    // ---------------------------------------------------------------- 取值 / 写回

    private string ReadValue()
    {
        try
        {
            if (DataContext is not { } row || Property is not { Length: > 0 } property)
                return string.Empty;

            return row.GetType().GetProperty(property)?.GetValue(row)?.ToString() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private void LoadValue()
    {
        _writing = true;
        _editor.Text = ReadValue();
        _writing = false;
        _committed = _editor.Text ?? string.Empty;
    }

    private void WriteValue(string text)
    {
        try
        {
            if (DataContext is not { } row || Property is not { Length: > 0 } property)
                return;

            var info = row.GetType().GetProperty(property);
            var type = info?.PropertyType;

            if (info is null || type is null || !info.CanWrite)
                return;

            info.SetValue(row, CellValue.ConvertTo(type, text));
        }
        catch
        {
            // 类型不合法就保留原值，等用户继续输入
        }
    }

    /// <summary>把当前文本正式提交（并规范显示，例如数字去掉多余空格）。</summary>
    private void CommitText()
    {
        if (IsReadOnly)
            return;

        WriteValue(_editor.Text ?? string.Empty);
        _committed = _editor.Text ?? string.Empty;

        _writing = true;
        _editor.Text = ReadValue();
        _writing = false;
    }
}
