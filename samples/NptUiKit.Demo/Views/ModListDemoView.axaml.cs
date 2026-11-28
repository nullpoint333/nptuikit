using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.ComponentModel;

namespace NptUiKit.Demo.Views;

/// <summary>用 WPF GridView 的写法展示 Mod 列表。</summary>
public partial class ModListDemoView : UserControl
{
    public ModListDemoView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ModListDemoViewModel();
    }
}

public partial class ModListDemoViewModel : ObservableObject
{
    [ObservableProperty]
    public partial ObservableCollection<ModItem> ModList { get; set; } =
    [
        new() { ChineseName = "界面美化", Version = "1.4.2", LatestVersion = "1.5.0", DownLoads = "12.4万", Installed = true, Enabled = true },
        new() { ChineseName = "动作扩展", Version = "3.0.1", LatestVersion = "3.0.1", DownLoads = "8.7万", Installed = true, Enabled = false },
        new() { ChineseName = "地图增强", Version = "0.9.8", LatestVersion = "1.0.0", DownLoads = "3.1万", Installed = true, Enabled = true },
        new() { ChineseName = "画质补丁", Version = "2.2.0", LatestVersion = "2.2.0", DownLoads = "21.6万", Installed = false, Enabled = false },
        new() { ChineseName = "音效包", Version = "1.1.5", LatestVersion = "1.2.0", DownLoads = "5.3万", Installed = true, Enabled = false }
    ];

    [ObservableProperty]
    public partial ModItem? SelectModItem { get; set; }
}

public sealed partial class ModItem : ObservableObject
{
    [ObservableProperty]
    public partial string ChineseName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Version { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string LatestVersion { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string DownLoads { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool Installed { get; set; }

    [ObservableProperty]
    public partial bool Enabled { get; set; }
}
