using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Npt.UiKit.Table;

/// <summary>
/// 整表级别的表头右键菜单：所有列共用一个自定义菜单（列级 TableColumn.HeaderFlyout 优先）。
/// 菜单里可以直接绑定命令（DataContext 继承自 TableView）。
/// </summary>
public static class TableContextMenu
{
    public static readonly AttachedProperty<FlyoutBase?> HeaderFlyoutProperty =
        AvaloniaProperty.RegisterAttached<TableView, FlyoutBase?>("HeaderFlyout", typeof(TableContextMenu));

    public static FlyoutBase? GetHeaderFlyout(TableView table) => table.GetValue(HeaderFlyoutProperty);

    public static void SetHeaderFlyout(TableView table, FlyoutBase? value) => table.SetValue(HeaderFlyoutProperty, value);
}
