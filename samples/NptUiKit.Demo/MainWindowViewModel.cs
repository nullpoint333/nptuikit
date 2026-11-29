using System.Collections.ObjectModel;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace NptUiKit.Demo;

/// <summary>一个控件的演示页：效果预览 + 说明 + 用法代码。</summary>
public sealed class DemoPage
{
    public required string Category { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required Func<Control> CreatePreview { get; init; }
    /// <summary>XAML 用法（界面）。</summary>
    public required string UsageXaml { get; init; }

    /// <summary>C# 用法（代码）。</summary>
    public string UsageCsharp { get; init; } = string.Empty;
}

/// <summary>侧边栏条目：分类标题（Page 为 null）或具体页面。</summary>
public sealed partial class NavItem : ObservableObject
{
    public string? Header { get; init; }

    public DemoPage? Page { get; init; }

    public bool IsHeader => Page is null;

    public string Text => Header ?? Page!.Title;

    /// <summary>分组是否展开（只有标题条目有意义）；默认全部展开。</summary>
    [ObservableProperty]
    public partial bool IsExpanded { get; set; } = true;
}

public partial class MainWindowViewModel : ObservableObject
{
    private readonly List<NavItem> _all = [];

    public MainWindowViewModel()
    {
        string? currentCategory = null;

        foreach (var page in DemoPages.All)
        {
            if (!string.Equals(currentCategory, page.Category, StringComparison.Ordinal))
            {
                _all.Add(new NavItem { Header = page.Category });
                currentCategory = page.Category;
            }

            _all.Add(new NavItem { Page = page });
        }

        NavItems = new ObservableCollection<NavItem>(_all);

        // 初始列表 = 全部条目；搜索框为空时的过滤结果也是这一份
        foreach (var item in _all)
            Items.Add(item);

        Selected = Items.FirstOrDefault(item => !item.IsHeader);
    }

    public ObservableCollection<NavItem> Items { get; } = [];

    public ObservableCollection<NavItem> NavItems { get; }

    [ObservableProperty]
    public partial NavItem? Selected { get; set; }

    [ObservableProperty]
    public partial DemoPage? Page { get; set; }

    [ObservableProperty]
    public partial Control? Preview { get; set; }

    /// <summary>「使用方式 → XAML」：包含外层容器，方便对照内边距/外边距来源。</summary>
    [ObservableProperty]
    public partial string UsageXamlText { get; set; } = string.Empty;

    /// <summary>「使用方式 → C#」：控件创建 / 属性设置代码。</summary>
    [ObservableProperty]
    public partial string UsageCsharpText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Search { get; set; } = string.Empty;

    /// <summary>当前过滤结果是否为空（空时侧边栏显示提示，而不是一片空白）。</summary>
    [ObservableProperty]
    public partial bool HasResults { get; set; } = true;

    [ObservableProperty]
    public partial bool IsDark { get; set; } = true;

    private NavItem? _lastPageItem;

    partial void OnSelectedChanged(NavItem? value)
    {
        // 分类标题只是分组标签：被点到（鼠标或方向键）时把选中还原回上一个控件页
        if (value is { IsHeader: true })
        {
            if (_lastPageItem is not null)
                Avalonia.Threading.Dispatcher.UIThread.Post(() => Selected = _lastPageItem);
            return;
        }

        if (value?.Page is not { } page)
            return;

        _lastPageItem = value;
        Page = page;
        Preview = page.CreatePreview();
        UsageXamlText = BuildUsage(page.UsageXaml);
        UsageCsharpText = page.UsageCsharp;
    }

    partial void OnSearchChanged(string value) => ApplyFilter(value);

    /// <summary>
    /// 把页面自己的用法代码包进外层结构里，说明边距到底来自哪里：
    /// 窗口内容区 Margin=32,24，卡片 Border.wui-card 自带 Padding=20 / 圆角 8 / 1px 边框。
    /// </summary>
    private static string BuildUsage(string usage)
    {
        var body = string.Join(Environment.NewLine,
            usage.Replace("\r\n", "\n").Split('\n').Select(line => "      " + line));

        return string.Join(Environment.NewLine,
            "<!-- ① 窗口内容区：Margin=\"32,24\"（页面布局，不是控件自带的） -->",
            "<!-- ② 卡片：Border Classes=\"wui-card\" 自带 Padding=20、CornerRadius=8、1px 边框 -->",
            "<!-- ③ 你的控件：下面对应的 Padding/Margin 才是控件或列样式自带的 -->",
            "<Border Classes=\"wui-card\">",
            "  <StackPanel Spacing=\"14\">",
            "    <!-- 页面控件的用法 -->",
            body,
            "  </StackPanel>",
            "</Border>");
    }

    partial void OnIsDarkChanged(bool value)
    {
        if (Avalonia.Application.Current is { } app)
            app.RequestedThemeVariant = value ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
    }

    /// <summary>点分类标题：折叠 / 展开该分组。</summary>
    public void ToggleGroup(NavItem header)
    {
        if (!header.IsHeader)
            return;

        header.IsExpanded = !header.IsExpanded;
        ApplyFilter(Search);
    }

    private void ApplyFilter(string? text)
    {
        var keyword = text?.Trim() ?? string.Empty;
        Items.Clear();

        if (keyword.Length == 0)
        {
            // 未搜索时按分组折叠状态展开
            foreach (var header in NavItems.Where(item => item.IsHeader))
            {
                Items.Add(header);

                if (!header.IsExpanded)
                    continue;

                foreach (var page in NavItems.Where(item => item.Page?.Category == header.Header))
                    Items.Add(page);
            }

            HasResults = true;
            return;
        }

        // 搜索时忽略折叠状态，命中的页面一律展开

        // 过滤时保留每个命中的分组标题
        foreach (var header in NavItems.Where(item => item.IsHeader))
        {
            var pages = NavItems
                .Where(item => item.Page is not null && item.Page.Category == header.Header)
                .Where(item => item.Page!.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                               item.Page.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (pages.Count == 0)
                continue;

            Items.Add(header);
            foreach (var page in pages)
                Items.Add(page);
        }

        HasResults = Items.Any(item => !item.IsHeader);

        if (Selected is null || !Items.Contains(Selected))
            Selected = Items.FirstOrDefault(item => !item.IsHeader);
    }
}
