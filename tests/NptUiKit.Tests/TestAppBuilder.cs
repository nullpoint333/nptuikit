using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(Npt.UiKit.Tests.TestAppBuilder))]

namespace Npt.UiKit.Tests;

/// <summary>
/// 无头测试宿主：Avalonia.Headless.XUnit 的 [AvaloniaFact] 需要一个 Application 才能建控件树。
/// </summary>
public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<HeadlessApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
}

public sealed class HeadlessApp : Application
{
}
