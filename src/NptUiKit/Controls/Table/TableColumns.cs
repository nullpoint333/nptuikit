using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;

namespace Npt.UiKit.Table;

/// <summary>
/// 给 Avalonia 内置 <see cref="TableView"/> 造列的小工具：
/// 文本列、可编辑列、模板列，列宽支持像素 / 星号。
/// </summary>
public static class TableColumns
{
    /// <summary>普通文本列（只读）。</summary>
    public static TableViewColumn Text(string header, string property, GridLength width, bool sortable = true)
        => new()
        {
            Header = Header(header, property, sortable),
            Width = width,
            Binding = new Avalonia.Data.Binding(property)
        };

    /// <summary>可编辑列：双击进入编辑，Enter 提交 / Esc 取消，布尔属性直接切换。</summary>
    public static TableViewColumn Editable(string header, string property, GridLength width, bool sortable = true, bool readOnly = false)
        => new()
        {
            Header = Header(header, property, sortable),
            Width = width,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            CellTemplate = new FuncDataTemplate<object>((row, _) => new EditableCell(row, property, readOnly))
        };

    /// <summary>自定义单元格内容（图标 + 文字等）。</summary>
    public static TableViewColumn Template(string header, Func<object, Control> build, GridLength width, string? sortProperty = null)
        => new()
        {
            Header = Header(header, sortProperty, sortProperty is not null),
            Width = width,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            CellTemplate = new FuncDataTemplate<object>((row, _) => build(row))
        };

    public static GridLength Pixels(double value) => new(value);

    public static GridLength Star(double weight = 1) => new(weight, GridUnitType.Star);

    private static Control Header(string header, string? property, bool sortable)
        => property is null || !sortable ? PlainHeader(header) : TableSort.CreateHeader(header, property);

    private static Control PlainHeader(string header) => new TextBlock
    {
        Text = header,
        VerticalAlignment = VerticalAlignment.Center,
        Classes = { "table-header-text" }
    };
}
