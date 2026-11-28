using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// 可编辑单元格：普通状态下显示文本，双击变成 TextBox 编辑（Enter 提交 / Esc 取消），
/// 布尔属性直接切换。配合 <see cref="TableColumns.Editable"/> 使用。
/// </summary>
public sealed class EditableCell : Border
{
    /// <summary>默认行高（单元格固定高度）。</summary>
    public const double RowHeight = 34;

    private readonly object _row;
    private readonly string _property;
    private readonly bool _readOnly;
    private readonly TextBlock _text;

    public EditableCell(object row, string property, bool readOnly = false)
    {
        _row = row;
        _property = property;
        _readOnly = readOnly;

        Classes.Add("table-cell");
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        Focusable = true;

        // 行高由单元格固定高度决定：内容多高行就多高，编辑时输入框同高，不会撑行
        Height = RowHeight;
        MinHeight = RowHeight;

        _text = new TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis,
            Classes = { "table-cell-text" }
        };

        Child = _text;
        Refresh();
        LayoutUpdated += (_, _) => SyncToHostCell();

        DoubleTapped += (_, args) =>
        {
            if (args.Handled)
                return;

            args.Handled = true;
            BeginEdit();
        };

        // 单击：选中这个单元格（Excel 风格的当前单元格），行选中交给 TableView
        PointerPressed += (_, _) =>
        {
            Focus();
            SelectThisCell();
        };

        // 打字即进入编辑（Excel 行为），F2 / Enter 用原值进入编辑
        TextInput += (_, args) =>
        {
            if (_readOnly || !TableViewEdit.CanEdit(this) || Child is TextBox)
                return;

            BeginEdit(args.Text ?? string.Empty);
            args.Handled = true;
        };

        KeyDown += (_, args) =>
        {
            if (Child is TextBox)
                return;

            switch (args.Key)
            {
                case Avalonia.Input.Key.F2:
                case Avalonia.Input.Key.Enter:
                    BeginEdit();
                    args.Handled = true;
                    break;
            }
        };
    }

    private void Refresh() => _text.Text = GetValue()?.ToString() ?? string.Empty;

    /// <summary>让单元格内容铺满宿主 TableViewCell 的可用区域（内置 TableView 默认按内容排版）。</summary>
    private void SyncToHostCell()
    {
        if (Child is TextBox)
            return;

        if (this.FindAncestorOfType<TableViewCell>() is not { } host)
            return;

        var width = host.Bounds.Width - host.Padding.Left - host.Padding.Right;
        var height = host.Bounds.Height - host.Padding.Top - host.Padding.Bottom;

        if (width > 1 && (double.IsNaN(Width) || Math.Abs(Width - width) > 0.5))
            Width = width;

        // 行高由样式里的固定高度决定（Border.table-cell Height=34），这里只同步宽度，
        // 否则会把单元格压回内容高度、编辑框又变矮.
    }

    /// <summary>选中这个单元格（Excel 风格的当前单元格）。</summary>
    public void Select()
    {
        Focus();
        SelectThisCell();
    }

    /// <summary>把当前单元格标记为选中（同表其它单元格取消选中）。</summary>
    private void SelectThisCell()
    {
        if (this.FindAncestorOfType<TableView>() is not { } table)
            return;

        foreach (var cell in table.GetVisualDescendants().OfType<EditableCell>())
        {
            if (ReferenceEquals(cell, this))
                cell.Classes.Add("table-cell-selected");
            else if (cell.Classes.Contains("table-cell-selected"))
                cell.Classes.Remove("table-cell-selected");
        }
    }

    private object? GetValue()
    {
        try
        {
            return _row.GetType().GetProperty(_property)?.GetValue(_row);
        }
        catch
        {
            return null;
        }
    }

    private void SetValue(object? value)
    {
        try
        {
            var property = _row.GetType().GetProperty(_property);
            property?.SetValue(_row, value);
        }
        catch
        {
            // 类型不匹配就保留原值
        }
    }

    /// <summary>进入编辑状态（也可以由外部按钮 / 快捷键调用）。</summary>
    public void BeginEdit(string? seedText = null)
    {
        if (_readOnly || !TableViewEdit.CanEdit(this))
            return;

        var propertyType = _row.GetType().GetProperty(_property)?.PropertyType;

        if (propertyType == typeof(bool))
        {
            SetValue(GetValue() is not true);
            Refresh();
            return;
        }

        var host = this.FindAncestorOfType<TableViewCell>();
        var height = host is not null ? host.Bounds.Height - host.Padding.Top - host.Padding.Bottom : Bounds.Height;
        var width = host is not null ? host.Bounds.Width - host.Padding.Left - host.Padding.Right : Bounds.Width;

        if (height <= 1)
            height = 32;

        if (width <= 1)
            width = Bounds.Width;

        var editor = new TextBox
        {
            Text = seedText ?? GetValue()?.ToString() ?? string.Empty,
            Height = height,
            Width = width,
            MinHeight = 0,
            Padding = new Thickness(8, 0),
            CornerRadius = new CornerRadius(0),
            FontSize = 14,
            VerticalContentAlignment = VerticalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Classes = { "table-editor" }
        };

        // 编辑时去掉单元格内边距，输入框直接铺满单元格
        var originalPadding = Padding;
        Padding = new Thickness(0);

        Child = editor;
        editor.Loaded += (_, _) =>
        {
            editor.Focus();

            if (seedText is null)
                editor.SelectAll();
            else
                editor.CaretIndex = editor.Text?.Length ?? 0;
        };

        var done = false;

        void Commit()
        {
            if (done)
                return;

            done = true;

            if (propertyType is not null)
                SetValue(CellValue.ConvertTo(propertyType, editor.Text ?? string.Empty));

            Padding = originalPadding;
            Child = _text;
            Refresh();
            SyncToHostCell();
        }

        editor.KeyDown += (_, args) =>
        {
            switch (args.Key)
            {
                case Avalonia.Input.Key.Enter:
                    Commit();
                    args.Handled = true;
                    break;
                case Avalonia.Input.Key.Escape:
                    done = true;
                    Padding = originalPadding;
                    Child = _text;
                    SyncToHostCell();
                    args.Handled = true;
                    break;
            }
        };

        editor.LostFocus += (_, _) => Commit();
    }
}
