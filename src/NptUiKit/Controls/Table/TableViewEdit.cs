using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// TableView 的编辑开关（附加属性）。默认允许编辑，列级还可以用
/// <see cref="TableColumns.Editable"/> 的 readOnly 参数单独关掉某一列。
///
/// XAML： &lt;TableView kit:TableViewEdit.IsEnabled="False" /&gt;
/// 代码： TableViewEdit.SetIsEnabled(table, false);
/// </summary>
public static class TableViewEdit
{
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<TableView, bool>("IsEnabled", typeof(TableViewEdit), defaultValue: true);

    public static bool GetIsEnabled(TableView table) => table.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(TableView table, bool value) => table.SetValue(IsEnabledProperty, value);

    /// <summary>整表是否允许编辑（供单元格在双击时查询）。</summary>
    public static bool CanEdit(Control? cell)
    {
        var table = cell?.FindAncestorOfType<TableView>();
        return table is null || GetIsEnabled(table);
    }
}
