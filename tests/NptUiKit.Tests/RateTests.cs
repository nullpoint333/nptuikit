using Avalonia.Headless.XUnit;
using Npt.UiKit;
using Xunit;

namespace Npt.UiKit.Tests;

public class RateTests
{
    [AvaloniaFact]
    public void Value_超出范围会被夹回()
    {
        var rate = new Rate { Count = 5, AllowHalf = true };

        rate.Value = 99;
        Assert.Equal(5, rate.Value, 3);

        rate.Value = -3;
        Assert.Equal(0, rate.Value, 3);
    }

    [AvaloniaFact]
    public void Value_半星模式按半步取整()
    {
        var rate = new Rate { Count = 5, AllowHalf = true };

        rate.Value = 3.7;
        Assert.Equal(3.5, rate.Value, 3);

        rate.Value = 2.9;
        Assert.Equal(3, rate.Value, 3);
    }

    [AvaloniaFact]
    public void Value_整星模式按整数取整()
    {
        var rate = new Rate { Count = 5, AllowHalf = false };

        rate.Value = 3.4;
        Assert.Equal(3, rate.Value, 3);
    }
}
