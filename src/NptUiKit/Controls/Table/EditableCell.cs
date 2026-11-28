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

        _text = new TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis,
            Classes = { "table-cell-text" }
        };

        Child = _text;
        Refresh();

        DoubleTapped += (_, args) =>
        {
            if (args.Handled)
                return;

            args.Handled = true;
            BeginEdit();
        };
    }

    private void Refresh() => _text.Text = GetValue()?.ToString() ?? string.Empty;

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
    public void BeginEdit()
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

        // 单元格本身是按内容测量的，真实格子大小要问宿主的 TableViewCell / TableViewRow
        var host = this.FindAncestorOfType<TableViewCell>();
        var row = this.FindAncestorOfType<TableViewRow>();

        var height = row?.Bounds.Height > 1 ? row.Bounds.Height : 34;
        var width = host?.Bounds.Width > 1 ? host.Bounds.Width : Bounds.Width;

        // 单元格也按宿主尺寸撑开，否则输入框会被裁掉
        var originalWidth = Width;
        var originalHeight = Height;
        Width = width > 1 ? width : double.NaN;
        Height = height;

        var editor = new TextBox
        {
            Text = GetValue()?.ToString() ?? string.Empty,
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
            editor.SelectAll();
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
            Width = originalWidth;
            Height = originalHeight;
            Child = _text;
            Refresh();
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
                    Width = originalWidth;
                    Height = originalHeight;
                    Child = _text;
                    args.Handled = true;
                    break;
            }
        };

        editor.LostFocus += (_, _) => Commit();
    }
}
