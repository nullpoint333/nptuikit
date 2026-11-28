using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// 表格单元格：默认就是一个输入框（没有"显示/编辑"两种状态，也不需要双击切换）。
/// 直接点击即可输入，输入内容实时写回行对象；整表或单列可设为只读。
/// </summary>
public sealed class EditableCell : Border
{
    /// <summary>单元格固定行高。</summary>
    public const double RowHeight = 34;

    private readonly object _row;
    private readonly string _property;
    private readonly bool _readOnly;
    private readonly TextBox _editor;
    private TableView? _table;
    private string _committed = string.Empty;
    private bool _writing;

    public EditableCell(object row, string property, bool readOnly = false)
    {
        _row = row;
        _property = property;
        _readOnly = readOnly;

        Classes.Add("table-cell");
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        Height = RowHeight;
        MinHeight = RowHeight;
        Padding = new Thickness(0);

        _editor = new TextBox
        {
            Text = ReadValue(),
            IsReadOnly = readOnly,
            Height = RowHeight,
            MinHeight = RowHeight,
            ContextMenu = null,
            ContextFlyout = null,
            Classes = { "table-editor-inline" }
        };

        _committed = _editor.Text ?? string.Empty;

        _editor.TextChanged += (_, _) =>
        {
            if (_writing || _readOnly)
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
    }

    /// <summary>聚焦并全选（供快捷键 / 外部调用）。</summary>
    public void BeginEdit()
    {
        _editor.Focus();
        _editor.SelectAll();
    }

    public void Select() => BeginEdit();

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _table = this.FindAncestorOfType<TableView>();

        if (_table is not null)
        {
            _table.PropertyChanged += OnTablePropertyChanged;
            ApplyEditability();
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
    }

    private void ApplyEditability()
        => _editor.IsReadOnly = _readOnly || !TableViewEdit.CanEdit(this);

    private string ReadValue()
    {
        try
        {
            return _row.GetType().GetProperty(_property)?.GetValue(_row)?.ToString() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private void WriteValue(string text)
    {
        try
        {
            var property = _row.GetType().GetProperty(_property);
            var type = property?.PropertyType;

            if (property is null || type is null || !property.CanWrite)
                return;

            property.SetValue(_row, CellValue.ConvertTo(type, text));
        }
        catch
        {
            // 类型不合法就保留原值，等用户继续输入
        }
    }

    /// <summary>把当前文本正式提交（并规范显示，例如数字去掉多余空格）。</summary>
    private void CommitText()
    {
        if (_readOnly)
            return;

        WriteValue(_editor.Text ?? string.Empty);
        _committed = _editor.Text ?? string.Empty;

        _writing = true;
        _editor.Text = ReadValue();
        _writing = false;
    }
}
