using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// 内置 TableView 的表头模板有一些硬编码几何：
///  - 表头外层 Border 有 Padding=6,9,6,12，会让表头比数据行高；
///  - 列宽拖动的 Thumb 是 -9 高 55，超出表头上下边界。
/// 这里在运行时统一收拾掉，让表头高度 = 行高，拖动改宽交给 TableHeaderButton 自己处理。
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

        var header = headers[0];

        // 1) 表头外层 Padding 清零：表头行高 = 列头高度
        Avalonia.Visual? node = header;

        while (node is not null)
        {
            if (node is Border { Padding: { } padding } border && !padding.Equals(default(Thickness)))
                border.Padding = default;
            else if (node is TableView)
                break;

            node = node.GetVisualParent();
        }

        // 2) 隐藏内置的列宽拖动 Thumb：它高度 55、上下都超出表头，且和自制拖动冲突
        foreach (var columnHeader in headers)
        {
            foreach (var thumb in columnHeader.GetVisualDescendants().OfType<Thumb>())
            {
                if (thumb.IsVisible)
                    thumb.IsVisible = false;
            }
        }
    }
}
