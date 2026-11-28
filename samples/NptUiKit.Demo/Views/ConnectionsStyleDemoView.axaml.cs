using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace NptUiKit.Demo.Views;

/// <summary>ProxyBridge 连接列表风格的演示页。</summary>
public partial class ConnectionsStyleDemoView : UserControl
{
    public ConnectionsStyleDemoView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ConnectionsStyleDemoViewModel();
    }

    private ConnectionsStyleDemoViewModel? ViewModel => DataContext as ConnectionsStyleDemoViewModel;

    private async void CopyProcess(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ViewModel?.SelectedRow is { } row)
            await Npt.UiKit.ClipboardHelper.CopyTextAsync(this, row.Process);
    }

    private async void CopyRow(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ViewModel?.SelectedRow is { } row)
        {
            await Npt.UiKit.ClipboardHelper.CopyTextAsync(
                this,
                $"{row.Time}\t{row.DurationText}\t{row.Process}\t{row.TargetText}\t{row.Protocol}");
        }
    }
}

public partial class ConnectionsStyleDemoViewModel : ObservableObject
{
    [ObservableProperty]
    public partial ObservableCollection<ConnRow> Rows { get; set; } =
    [
        new() { Time = "21:52:27", StartedAt = 2, DurationText = "00:02:14", DurationSeconds = 134, Process = "svchost.exe", ProcessBrush = Brushes.Gray, TargetText = "192.168.0.100:53", Target = "192.168.0.100", Protocol = "TCP", UpText = "1.2 KB", Up = 1228, DownText = "3.4 KB", Down = 3481 },
        new() { Time = "21:52:28", StartedAt = 3, DurationText = "00:01:56", DurationSeconds = 116, Process = "ProxyBridgeUI.exe", ProcessBrush = Brushes.DodgerBlue, TargetText = "198.18.0.95:443", Target = "198.18.0.95", Protocol = "TCP", UpText = "860 B", Up = 860, DownText = "12.1 KB", Down = 12390 },
        new() { Time = "21:52:29", StartedAt = 1, DurationText = "00:03:41", DurationSeconds = 221, Process = "zerotier_one_x64.exe", ProcessBrush = Brushes.MediumPurple, TargetText = "47.121.223.15:9993", Target = "47.121.223.15", Protocol = "UDP", UpText = "24 KB", Up = 24576, DownText = "18 KB", Down = 18432 },
        new() { Time = "21:52:37", StartedAt = 4, DurationText = "00:00:12", DurationSeconds = 12, Process = "zerotier_one_x64.exe", ProcessBrush = Brushes.MediumPurple, TargetText = "115.193.146.4:443", Target = "115.193.146.4", Protocol = "TCP", UpText = "0 B", Up = 0, DownText = "418 B", Down = 418 }
    ];

    [ObservableProperty]
    public partial ConnRow? SelectedRow { get; set; }
}

public partial class ConnRow : ObservableObject
{
    [ObservableProperty] public partial string Time { get; set; } = "";
    [ObservableProperty] public partial long StartedAt { get; set; }
    [ObservableProperty] public partial string DurationText { get; set; } = "";
    [ObservableProperty] public partial int DurationSeconds { get; set; }
    [ObservableProperty] public partial string Process { get; set; } = "";
    [ObservableProperty] public partial IBrush ProcessBrush { get; set; } = Brushes.Gray;
    [ObservableProperty] public partial string TargetText { get; set; } = "";
    [ObservableProperty] public partial string Target { get; set; } = "";
    [ObservableProperty] public partial string Protocol { get; set; } = "";
    [ObservableProperty] public partial string UpText { get; set; } = "";
    [ObservableProperty] public partial long Up { get; set; }
    [ObservableProperty] public partial string DownText { get; set; } = "";
    [ObservableProperty] public partial long Down { get; set; }
}
