using Avalonia;
using Avalonia.X11;

namespace NptUiKit.Demo;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
        => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            // X11 下把弹层画进窗口内：PopupRoot 默认白底会露出圆角/阴影外的白框，
            // 叠加层里 Wui.CardShadow 与圆角 8 才能正常显示（Windows 走原生弹窗，不受影响）。
            .With(new X11PlatformOptions { OverlayPopups = true })
            .LogToTrace();
}
