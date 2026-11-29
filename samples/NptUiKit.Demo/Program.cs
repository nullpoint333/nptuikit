using Avalonia;
using Avalonia.X11;

namespace NptUiKit.Demo;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // demo 统一用中文区域设置：日期选择器的月份/星期、数字格式才会一致，
        // 否则在英文环境的机器上会出现 November / Su Mo Tu 这类中英混排。
        var culture = new System.Globalization.CultureInfo("zh-CN");
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = culture;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;
        System.Globalization.CultureInfo.CurrentCulture = culture;
        System.Globalization.CultureInfo.CurrentUICulture = culture;

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            // X11 下把弹层画进窗口内：PopupRoot 默认白底会露出圆角/阴影外的白框，
            // 叠加层里 Wui.CardShadow 与圆角 8 才能正常显示（Windows 走原生弹窗，不受影响）。
            .With(new X11PlatformOptions { OverlayPopups = true })
            .LogToTrace();
}
