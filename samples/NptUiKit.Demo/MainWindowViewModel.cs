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
    public required string Usage { get; init; }
}

/// <summary>侧边栏条目：分类标题（Page 为 null）或具体页面。</summary>
public sealed class NavItem
{
    public string? Header { get; init; }

    public DemoPage? Page { get; init; }

    public bool IsHeader => Page is null;

    public string Text => Header ?? Page!.Title;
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

    [ObservableProperty]
    public partial string Search { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsDark { get; set; } = true;

    partial void OnSelectedChanged(NavItem? value)
    {
        if (value?.Page is not { } page)
            return;

        Page = page;
        Preview = page.CreatePreview();
    }

    partial void OnSearchChanged(string value) => ApplyFilter(value);

    [RelayCommand]
    private void ToggleTheme()
    {
        IsDark = !IsDark;

        if (Avalonia.Application.Current is { } app)
            app.RequestedThemeVariant = IsDark ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
    }

    private void ApplyFilter(string? text)
    {
        var keyword = text?.Trim() ?? string.Empty;
        Items.Clear();

        if (keyword.Length == 0)
        {
            foreach (var item in NavItems)
                Items.Add(item);

            return;
        }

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

        if (Selected is null || !Items.Contains(Selected))
            Selected = Items.FirstOrDefault(item => !item.IsHeader);
    }
}
