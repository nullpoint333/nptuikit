using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Npt.UiKit;
using Xunit;

namespace Npt.UiKit.Tests;

/// <summary>UniformSpacingPanel 与 WaterfallPanel 的排布断言。</summary>
public class SpacingAndWaterfallTests
{
    private static Border Box(double width, double height) => new() { Width = width, Height = height };

    [AvaloniaFact]
    public void UniformSpacingPanel_按间距换行且行距正确()
    {
        var panel = new UniformSpacingPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            ItemSpacing = 10,
            LineSpacing = 12,
            Wrap = true
        };

        for (var i = 0; i < 4; i++)
            panel.Children.Add(Box(100, 40));

        // 300 宽放得下 2 个（100 + 10 + 100 = 210，第三个要到 320）
        panel.Measure(new Size(300, 400));
        panel.Arrange(new Rect(0, 0, 300, 400));

        var first = panel.Children[0].Bounds;
        var second = panel.Children[1].Bounds;
        var third = panel.Children[2].Bounds;

        Assert.Equal(110, second.X - first.X, 1);      // 100 + ItemSpacing
        Assert.Equal(first.Y, second.Y, 1);            // 同一行
        Assert.Equal(52, third.Y - first.Y, 1);        // 行高 40 + LineSpacing 12
        Assert.Equal(first.X, third.X, 1);             // 换行回到行首
    }

    [AvaloniaFact]
    public void WaterfallPanel_三列等高且按最短列填充()
    {
        var panel = new WaterfallPanel
        {
            Columns = 3,
            ColumnSpacing = 12,
            RowSpacing = 10
        };

        // 高度递减，瀑布流会把后续块放进当前最短列
        double[] heights = [120, 100, 80, 90, 70, 60, 50, 40, 30];
        foreach (var h in heights)
            panel.Children.Add(Box(100, h));

        panel.Measure(new Size(336, 600));
        panel.Arrange(new Rect(0, 0, 336, 600));

        // 列宽 = (336 - 12*2) / 3 = 104
        var xs = panel.Children.Select(c => Math.Round(c.Bounds.X)).Distinct().OrderBy(v => v).ToList();
        Assert.Equal(3, xs.Count);
        // 子元素在列内居中（列宽 104、块宽 100，所以整体偏移 2），只看列间距
        Assert.Equal(116, xs[1] - xs[0], 1);   // 列宽 104 + 列间距 12
        Assert.Equal(116, xs[2] - xs[1], 1);

        // 每一列内部纵向间距 = RowSpacing
        foreach (var column in panel.Children.GroupBy(c => Math.Round(c.Bounds.X)))
        {
            var ordered = column.OrderBy(c => c.Bounds.Y).ToList();
            for (var i = 1; i < ordered.Count; i++)
            {
                var previousBottom = ordered[i - 1].Bounds.Y + ordered[i - 1].Bounds.Height;
                Assert.Equal(10, ordered[i].Bounds.Y - previousBottom, 1);
            }
        }

        // 瀑布流的核心性质：各列高度差不超过最高的一个块
        var columnHeights = panel.Children
            .GroupBy(c => Math.Round(c.Bounds.X))
            .Select(g => g.Max(c => c.Bounds.Y + c.Bounds.Height))
            .ToList();

        Assert.True(columnHeights.Max() - columnHeights.Min() <= heights.Max());
    }
}
