using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Npt.UiKit;

namespace NptUiKit.Sample;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var growls = new GrowlService();
        DataContext = new { Items = growls.Items };
        _growls = growls;

        if (Environment.GetEnvironmentVariable("NPT_THEME") is { Length: > 0 } theme)
        {
            RequestedThemeVariant = theme.Equals("light", StringComparison.OrdinalIgnoreCase)
                ? Avalonia.Styling.ThemeVariant.Light
                : Avalonia.Styling.ThemeVariant.Dark;
        }

        Opened += async (_, _) =>
        {
            // 截图模式：渲染窗口后退出，方便文档和回归
            var path = Environment.GetEnvironmentVariable("NPT_SCREENSHOT");

            if (string.IsNullOrWhiteSpace(path))
                return;

            growls.Show("复制完成：3 个文件（12.4 MB）", GrowlKind.Info);
            growls.Show("已保存设置", GrowlKind.Success);
            growls.Show("目标文件夹已存在同名文件，已跳过", GrowlKind.Warning);

            await Task.Delay(700);
            Save(this, path);
            Close();
        };
    }

    private readonly GrowlService _growls;

    private void OnInfo(object? sender, RoutedEventArgs e)
        => _growls.Show("复制完成：3 个文件（12.4 MB）", GrowlKind.Info);

    private void OnSuccess(object? sender, RoutedEventArgs e)
        => _growls.Show("已保存设置", GrowlKind.Success);

    private void OnWarning(object? sender, RoutedEventArgs e)
        => _growls.Show("目标文件夹已存在同名文件，已跳过", GrowlKind.Warning);

    private void OnError(object? sender, RoutedEventArgs e)
        => _growls.Show("访问被拒绝：C:\\Windows\\System32", GrowlKind.Error);

    private async void OnCopy(object? sender, RoutedEventArgs e)
    {
        await ClipboardHelper.CopyTextAsync(this, "Npt.UiKit");
        _growls.Show("已复制到剪贴板", GrowlKind.Success);
    }

    private static void Save(Window window, string path)
    {
        var width = (int)Math.Round(window.Bounds.Width);
        var height = (int)Math.Round(window.Bounds.Height);

        if (width < 2 || height < 2)
            return;

        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        bitmap.Render(window);
        bitmap.Save(path, PngBitmapEncoderOptions.Default);
    }
}
