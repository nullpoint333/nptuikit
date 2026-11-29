using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Npt.UiKit;
using Xunit;

namespace Npt.UiKit.Tests;

/// <summary>
/// 布局面板的排布断言：这是纯几何逻辑，最容易在重构时悄悄坏掉，
/// 用真实 Measure/Arrange 跑一遍比截图可靠。
/// </summary>
public class PanelLayoutTests
{
    private static Border Box(double width = 20, double height = 20) => new() { Width = width, Height = height };

    [AvaloniaFact]
    public void CirclePanel_四等分落在上右下左()
    {
        var panel = new CirclePanel { Radius = 100, StartAngle = -90, IsClockwise = true };

        for (var i = 0; i < 4; i++)
            panel.Children.Add(Box());

        panel.Measure(new Size(400, 400));
        panel.Arrange(new Rect(0, 0, 400, 400));

        // 面板中心 (200,200)，半径 100：上 (200,100)、右 (300,200)、下 (200,300)、左 (100,200)
        Assert.Equal(200, CenterX(panel, 0), 1);
        Assert.Equal(100, CenterY(panel, 0), 1);

        Assert.Equal(300, CenterX(panel, 1), 1);
        Assert.Equal(200, CenterY(panel, 1), 1);

        Assert.Equal(200, CenterX(panel, 2), 1);
        Assert.Equal(300, CenterY(panel, 2), 1);

        Assert.Equal(100, CenterX(panel, 3), 1);
        Assert.Equal(200, CenterY(panel, 3), 1);
    }

    [AvaloniaFact]
    public void CirclePanel_逆时针时方向相反()
    {
        var panel = new CirclePanel { Radius = 100, StartAngle = -90, IsClockwise = false };

        for (var i = 0; i < 4; i++)
            panel.Children.Add(Box());

        panel.Measure(new Size(400, 400));
        panel.Arrange(new Rect(0, 0, 400, 400));

        Assert.Equal(100, CenterX(panel, 1), 1);
        Assert.Equal(200, CenterY(panel, 1), 1);
    }

    [AvaloniaFact]
    public void HoneycombPanel_奇数行右移半个单元()
    {
        var panel = new HoneycombPanel { ItemWidth = 100, ItemHeight = 100, HorizontalSpacing = 0 };

        for (var i = 0; i < 5; i++)
            panel.Children.Add(Box(20, 20));

        panel.Measure(new Size(300, 400));
        panel.Arrange(new Rect(0, 0, 300, 400));

        // 第一行三个：单元步距 100（子元素在单元内居中，所以只看相邻差）
        var x0 = panel.Children[0].Bounds.X;
        Assert.Equal(100, panel.Children[1].Bounds.X - x0, 1);
        Assert.Equal(200, panel.Children[2].Bounds.X - x0, 1);

        // 第二行：水平偏移 hPitch/2 = 50，垂直偏移 0.75 × ItemHeight = 75
        Assert.Equal(50, panel.Children[3].Bounds.X - x0, 1);
        Assert.Equal(75, panel.Children[3].Bounds.Y - panel.Children[0].Bounds.Y, 1);
    }

    [AvaloniaFact]
    public void HoneycombPanel_每行放不下就换行()
    {
        var panel = new HoneycombPanel { ItemWidth = 120, ItemHeight = 100 };

        for (var i = 0; i < 4; i++)
            panel.Children.Add(Box(20, 20));

        // 可用宽度 300：第一行 2 个（240），第三个换到第二行
        panel.Measure(new Size(300, 400));
        panel.Arrange(new Rect(0, 0, 300, 400));

        Assert.True(panel.Children[2].Bounds.Y > panel.Children[1].Bounds.Y);
    }

    private static double CenterX(Panel panel, int index)
        => panel.Children[index].Bounds.X + panel.Children[index].Bounds.Width / 2;

    private static double CenterY(Panel panel, int index)
        => panel.Children[index].Bounds.Y + panel.Children[index].Bounds.Height / 2;
}
