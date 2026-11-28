using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;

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
        if (_readOnly)
            return;

        var propertyType = _row.GetType().GetProperty(_property)?.PropertyType;

        if (propertyType == typeof(bool))
        {
            SetValue(GetValue() is not true);
            Refresh();
            return;
        }

        var editor = new TextBox
        {
            Text = GetValue()?.ToString() ?? string.Empty,
            MinHeight = 28,
            Padding = new Thickness(8, 2),
            CornerRadius = new CornerRadius(4),
            FontSize = 14,
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Classes = { "table-editor" }
        };

        // 编辑时收窄单元格内边距，让输入框几乎铺满整格
        var originalPadding = Padding;
        Padding = new Thickness(4, 3);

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
                    Child = _text;
                    args.Handled = true;
                    break;
            }
        };

        editor.LostFocus += (_, _) => Commit();
    }
}
