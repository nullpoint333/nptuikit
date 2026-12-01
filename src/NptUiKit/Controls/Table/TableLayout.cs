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

    /// <summary>
    /// 没有数据时在表体区域显示的文字。设了才会显示空态；没设就什么都不画（保持原来的观感）。
    ///
    ///   &lt;TableView TableLayout.EmptyText="没有匹配的记录" /&gt;
    /// </summary>
    public static readonly AttachedProperty<string?> EmptyTextProperty =
        AvaloniaProperty.RegisterAttached<TableView, string?>("EmptyText", typeof(TableLayout), defaultValue: null);

    public static string? GetEmptyText(TableView table) => table.GetValue(EmptyTextProperty);

    public static void SetEmptyText(TableView table, string? value) => table.SetValue(EmptyTextProperty, value);
}
