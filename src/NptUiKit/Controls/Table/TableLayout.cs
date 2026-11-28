using Avalonia;
using Avalonia.Controls;

namespace Npt.UiKit.Table;

/// <summary>
/// TableView 的布局开关（附加属性）。
///
///   &lt;TableView TableLayout.RowHeight="28" /&gt;
///
/// 行高同时作用于数据行、表头行和单元格。
/// </summary>
public static class TableLayout
{
    public static readonly AttachedProperty<double> RowHeightProperty =
        AvaloniaProperty.RegisterAttached<TableView, double>("RowHeight", typeof(TableLayout), defaultValue: 34);

    public static double GetRowHeight(TableView table) => table.GetValue(RowHeightProperty);

    public static void SetRowHeight(TableView table, double value) => table.SetValue(RowHeightProperty, value);
}
