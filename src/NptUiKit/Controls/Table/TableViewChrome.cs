using System.Runtime.CompilerServices;
using Avalonia.Media;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// 内置 TableView 的表头外层模板里写死了 Padding=6,9,6,12，
/// 会让表头看起来比数据行高一圈。这里在运行时把它清零，让表头行高 = 列头高度。
/// </summary>
internal static class TableViewChrome
{
    private static readonly ConditionalWeakTable<TableView, object> Done = new();

    internal static void EnsureCompact(TableView table)
    {
        if (Done.TryGetValue(table, out _))
            return;

        Done.Add(table, new object());

        // 等模板/布局完成后再改，避免表头还没生成
        Dispatcher.UIThread.Post(() => Apply(table), DispatcherPriority.Loaded);
        table.LayoutUpdated += OnLayoutUpdated;
    }

    private static void OnLayoutUpdated(object? sender, EventArgs e)
    {
        if (sender is TableView table)
            Apply(table);
    }

    private static void Apply(TableView table)
    {
        var headers = table.GetVisualDescendants().OfType<TableViewColumnHeader>().ToList();

        if (headers.Count == 0)
            return;

        // 最后一列：隐藏它右边缘的分隔线（表格最右侧不需要收尾分隔符）
        var last = headers.MaxBy(header => header.Bounds.X);

        if (last is not null)
        {
            foreach (var thumb in last.GetVisualDescendants().OfType<Thumb>())
            {
                foreach (var border in thumb.GetVisualDescendants().OfType<Border>())
                {
                    // 保留 Thumb 命中区域（点击拖列宽），只把分隔线画刷去掉
                    border.Background = Brushes.Transparent;
                }
            }
        }

        var header = headers[0];

        Avalonia.Visual? node = header;

        while (node is not null)
        {
            if (node is Border { Padding: { } padding } border && !padding.Equals(default(Thickness)))
                border.Padding = default;
            else if (node is TableView)
                break;

            node = node.GetVisualParent();
        }
    }
}
