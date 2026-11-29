using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace Npt.UiKit;

/// <summary>
/// 分页条：上一页 / 下一页箭头 + 页码按钮，页数多时用「…」折叠。
///
///   · PageIndex 从 1 开始，默认双向绑定；PageCount 变化或赋值越界时会自动夹到有效范围；
///   · 显示规则：始终保留第 1 页和最后一页，当前页前后各 2 页，中间用省略号补齐；
///   · IsLoop=true 时首尾可以循环，否则箭头到边界自动禁用；
///   · 当前页用强调色实心块 + OnAccent 文字，悬停/按下/当前页切换都是 120ms 底色过渡。
///
///   &lt;Pagination PageCount="12" PageIndex="{Binding CurrentPage, Mode=TwoWay}" /&gt;
/// </summary>
public class Pagination : TemplatedControl
{
    public static readonly StyledProperty<int> PageCountProperty =
        AvaloniaProperty.Register<Pagination, int>(
            nameof(PageCount),
            defaultValue: 1,
            coerce: static (_, value) => Math.Max(1, value));

    public static readonly StyledProperty<int> PageIndexProperty =
        AvaloniaProperty.Register<Pagination, int>(
            nameof(PageIndex),
            defaultValue: 1,
            defaultBindingMode: BindingMode.TwoWay,
            coerce: static (instance, value) =>
                Math.Clamp(value, 1, ((Pagination)instance).PageCount));

    public static readonly StyledProperty<bool> IsLoopProperty =
        AvaloniaProperty.Register<Pagination, bool>(nameof(IsLoop));

    private StackPanel? _pagesHost;
    private Button? _previousButton;
    private Button? _nextButton;
    private string _pageSignature = string.Empty;
    private readonly Dictionary<int, Button> _pageButtons = [];

    /// <summary>页码变化。参数是新的页码（从 1 开始）。</summary>
    public event EventHandler<int>? PageChanged;

    /// <summary>总页数，最小为 1。</summary>
    public int PageCount
    {
        get => GetValue(PageCountProperty);
        set => SetValue(PageCountProperty, value);
    }

    /// <summary>当前页码，从 1 开始；支持双向绑定。</summary>
    public int PageIndex
    {
        get => GetValue(PageIndexProperty);
        set => SetValue(PageIndexProperty, value);
    }

    /// <summary>首页/末页循环；关闭时边界箭头禁用。</summary>
    public bool IsLoop
    {
        get => GetValue(IsLoopProperty);
        set => SetValue(IsLoopProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(Pagination);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _pagesHost = e.NameScope.Find<StackPanel>("PART_Pages");
        _previousButton = e.NameScope.Find<Button>("PART_Prev");
        _nextButton = e.NameScope.Find<Button>("PART_Next");

        if (_previousButton is not null)
            _previousButton.Click += OnPreviousClick;

        if (_nextButton is not null)
            _nextButton.Click += OnNextClick;

        // 模板重新应用时页容器是新的，强制重建按钮
        _pageSignature = string.Empty;
        _pageButtons.Clear();
        Refresh();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == PageCountProperty)
        {
            // PageCount 缩小时把当前页夹回范围内；SetCurrentValue 不破坏 TwoWay 绑定
            if (PageIndex > PageCount)
                SetCurrentValue(PageIndexProperty, PageCount);

            Refresh();
        }
        else if (change.Property == PageIndexProperty)
        {
            Refresh();
            PageChanged?.Invoke(this, PageIndex);
        }
        else if (change.Property == IsLoopProperty)
        {
            Refresh();
        }
    }

    private void OnPreviousClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (PageIndex > 1)
            PageIndex--;
        else if (IsLoop && PageCount > 1)
            PageIndex = PageCount;
    }

    private void OnNextClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (PageIndex < PageCount)
            PageIndex++;
        else if (IsLoop && PageCount > 1)
            PageIndex = 1;
    }

    private void OnPageClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button { Tag: int page } && page != PageIndex)
            PageIndex = page;
    }

    /// <summary>按「首尾 + 当前页前后各 2 页」生成页码；null 表示省略号。</summary>
    private List<int?> CreateTokens()
    {
        var pages = new SortedSet<int> { 1, PageCount };
        var first = Math.Max(1, PageIndex - 2);
        var last = Math.Min(PageCount, PageIndex + 2);

        for (var page = first; page <= last; page++)
            pages.Add(page);

        var tokens = new List<int?>(pages.Count + 2);
        var previous = 0;

        foreach (var page in pages)
        {
            if (previous > 0)
            {
                if (page - previous > 2)
                    tokens.Add(null);
                else if (page - previous == 2)
                    tokens.Add(previous + 1);
            }

            tokens.Add(page);
            previous = page;
        }

        return tokens;
    }

    private void Refresh()
    {
        if (_pagesHost is null || _previousButton is null || _nextButton is null)
            return;

        var tokens = CreateTokens();
        var signature = string.Join(
            ",",
            tokens.Select(token => token?.ToString(CultureInfo.InvariantCulture) ?? "…"));

        if (signature != _pageSignature)
        {
            _pageSignature = signature;
            _pagesHost.Children.Clear();
            _pageButtons.Clear();

            foreach (var token in tokens)
            {
                if (token is int page)
                {
                    var button = new Button
                    {
                        Content = page.ToString(CultureInfo.InvariantCulture),
                        Tag = page,
                        Width = 32,
                        Height = 32,
                        Padding = new Thickness(0),
                        HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center
                    };
                    button.Classes.Add("page");
                    button.Click += OnPageClick;

                    _pageButtons[page] = button;
                    _pagesHost.Children.Add(button);
                }
                else
                {
                    var dots = new TextBlock
                    {
                        Text = "…",
                        Width = 24,
                        Height = 32,
                        TextAlignment = Avalonia.Media.TextAlignment.Center,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                    };
                    dots.Classes.Add("page-ellipsis");
                    _pagesHost.Children.Add(dots);
                }
            }
        }

        foreach (var pair in _pageButtons)
            pair.Value.Classes.Set("current", pair.Key == PageIndex);

        var canGoBack = PageIndex > 1 || (IsLoop && PageCount > 1);
        var canGoForward = PageIndex < PageCount || (IsLoop && PageCount > 1);

        _previousButton.IsEnabled = canGoBack;
        _nextButton.IsEnabled = canGoForward;
    }
}
