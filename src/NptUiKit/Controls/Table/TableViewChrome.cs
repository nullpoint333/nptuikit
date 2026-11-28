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
        Dispatcher.UIThread.Post(() =>
        {
            Apply(table);
            AlignHeaders(table);
        }, DispatcherPriority.Render);
        Dispatcher.UIThread.Post(() =>
        {
            Apply(table);
            AlignHeaders(table);
        }, DispatcherPriority.Background);
        table.LayoutUpdated += OnLayoutUpdated;
    }

    /// <summary>
    /// 支持 `Header="名称" Binding="{Binding Name}"` 这种简洁写法：
    /// 把字符串表头自动换成可点击排序的 TableHeaderButton，排序字段取自 Binding 路径。
    /// </summary>
    private static void WrapStringHeaders(TableView table)
    {
        foreach (var column in table.Columns)
        {
            if (column.Header is not string text || string.IsNullOrWhiteSpace(text))
                continue;

            var property = (column.Binding as Avalonia.Data.Binding)?.Path ?? string.Empty;
            column.Header = new TableHeaderButton(text, property);
        }
    }

    /// <summary>
    /// `Header="当前版本" Binding="{Binding Version}"` 这种简洁列：给单元格加 10px 内边距的文本，
    /// 和表头、可编辑列的文字左边缘对齐。
    /// </summary>
    private static void DecorateBindingColumns(TableView table)
    {
        foreach (var column in table.Columns)
        {
            if (column.CellTemplate is not null || column.Binding is not Avalonia.Data.Binding { Path: { Length: > 0 } path })
                continue;

            column.CellTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<object>((_, _) =>
            {
                var text = new TextBlock
                {
                    Margin = new Thickness(10, 0),
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                    TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis,
                    Classes = { "table-cell-text" }
                };

                text.Bind(TextBlock.TextProperty, new Avalonia.Data.Binding(path));
                return text;
            });
        }
    }

    /// <summary>
    /// 把列头单元格宽度对齐到列宽。只在首帧和"我们自己改列宽之后"调用，
    /// 不能每帧都写，否则会和 TableView 的星号列计算互相干扰
    /// （窗口变窄时会把表头/数据挤错位）。
    /// </summary>
    internal static void AlignHeaders(TableView table)
    {
        foreach (var header in table.GetVisualDescendants().OfType<TableViewColumnHeader>())
        {
            var columnWidth = header.Column?.ActualWidth ?? 0;

            if (columnWidth > 1 && Math.Abs(header.Width - columnWidth) > 0.5)
                header.Width = columnWidth;

            // 内置表头的 ContentPresenter 可能按内容宽度排，列头按钮也一起撑满，
            // 居中/靠左对齐才有整格宽度可用。
            if (columnWidth > 1 &&
                header.GetVisualDescendants().OfType<TableHeaderButton>().FirstOrDefault() is { } button &&
                (double.IsNaN(button.Width) || Math.Abs(button.Width - columnWidth) > 0.5))
            {
                button.Width = columnWidth;
            }
        }
    }

    private static void OnLayoutUpdated(object? sender, EventArgs e)
    {
        if (sender is TableView table)
            Apply(table);
    }

    private static void Apply(TableView table)
    {
        WrapStringHeaders(table);
        DecorateBindingColumns(table);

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

        // 1.9) 禁用横向滚动：不支持横向滚动时表头和数据会错开
        ScrollViewer.SetHorizontalScrollBarVisibility(table, ScrollBarVisibility.Disabled);

        foreach (var scrollViewer in table.GetVisualDescendants().OfType<ScrollViewer>())
            ScrollViewer.SetHorizontalScrollBarVisibility(scrollViewer, ScrollBarVisibility.Disabled);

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
