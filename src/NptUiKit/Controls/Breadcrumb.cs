using System.Collections;
using System.Collections.Specialized;
using System.Reflection;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Threading;

namespace Npt.UiKit;

/// <summary>
/// 面包屑某一项被点击时的事件参数。
/// </summary>
public sealed class BreadcrumbItemClickEventArgs : EventArgs
{
    public BreadcrumbItemClickEventArgs(int index, string text, object? item)
    {
        Index = index;
        Text = text;
        Item = item;
    }

    /// <summary>该面包屑项在列表里的下标。</summary>
    public int Index { get; }

    /// <summary>该面包屑项显示的文本。</summary>
    public string Text { get; }

    /// <summary>该面包屑项对应的原始数据（字符串项就是字符串本身）。</summary>
    public object? Item { get; }
}

/// <summary>
/// WinUI 3 风格的面包屑：最后一项是当前页（加粗、不可点），前面的项可点击；
/// 宽度不够时把中间项折叠成「…」，点「…」展开全部。
/// </summary>
public class Breadcrumb : TemplatedControl
{
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<Breadcrumb, IEnumerable?>(nameof(ItemsSource));

    public static readonly StyledProperty<string?> DisplayMemberPathProperty =
        AvaloniaProperty.Register<Breadcrumb, string?>(nameof(DisplayMemberPath));

    public static readonly StyledProperty<string> SeparatorProperty =
        AvaloniaProperty.Register<Breadcrumb, string>(nameof(Separator), "›");

    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<Breadcrumb, bool>(nameof(IsExpanded));

    private static readonly DirectProperty<Breadcrumb, AvaloniaList<object>> ItemsProperty =
        AvaloniaProperty.RegisterDirect<Breadcrumb, AvaloniaList<object>>(nameof(Items), o => o.Items);

    private readonly AvaloniaList<object> _items = new();
    private readonly List<StackPanel> _segments = new();
    private INotifyCollectionChanged? _sourceNotify;
    private StackPanel? _itemsPanel;
    private ScrollViewer? _scrollViewer;
    private StackPanel? _ellipsisSegment;
    private bool _updatingOverflow;

    public Breadcrumb()
    {
        ((INotifyCollectionChanged)_items).CollectionChanged += (_, _) => Rebuild();
    }

    /// <summary>数据源；可以是字符串，也可以是任意对象（默认用 ToString，可用 DisplayMemberPath 指定属性）。</summary>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>对象项的显示属性名；为空时用 ToString()。</summary>
    public string? DisplayMemberPath
    {
        get => GetValue(DisplayMemberPathProperty);
        set => SetValue(DisplayMemberPathProperty, value);
    }

    /// <summary>分隔符，默认「›」。</summary>
    public string Separator
    {
        get => GetValue(SeparatorProperty);
        set => SetValue(SeparatorProperty, value);
    }

    /// <summary>是否展开全部（点「…」后为 true；折叠状态由宽度自动决定）。默认 two-way。</summary>
    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>简单列表；和 ItemsSource 二选一，ItemsSource 优先。</summary>
    public AvaloniaList<object> Items => _items;

    /// <summary>点击前面某一项时触发（带下标、文本和原始数据）。</summary>
    public event EventHandler<BreadcrumbItemClickEventArgs>? ItemClicked;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_scrollViewer is not null)
        {
            _scrollViewer.SizeChanged -= OnViewportSizeChanged;
        }

        _itemsPanel = e.NameScope.Find<StackPanel>("PART_Items");
        _scrollViewer = e.NameScope.Find<ScrollViewer>("PART_Scroll");
        if (_scrollViewer is not null)
        {
            _scrollViewer.SizeChanged += OnViewportSizeChanged;
        }

        Rebuild();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsExpandedProperty)
        {
            UpdateOverflow();
        }
        else if (change.Property == ItemsSourceProperty)
        {
            SubscribeSource();
            IsExpanded = false;
            Rebuild();
        }
        else if (change.Property == SeparatorProperty || change.Property == DisplayMemberPathProperty)
        {
            Rebuild();
        }
    }

    private void SubscribeSource()
    {
        if (_sourceNotify is not null)
        {
            _sourceNotify.CollectionChanged -= OnSourceCollectionChanged;
        }

        _sourceNotify = ItemsSource as INotifyCollectionChanged;
        if (_sourceNotify is not null)
        {
            _sourceNotify.CollectionChanged += OnSourceCollectionChanged;
        }
    }

    private void OnSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Rebuild();

    private void OnViewportSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateOverflow();

    private List<object?> GetItems()
    {
        if (ItemsSource is IEnumerable source)
        {
            var list = new List<object?>();
            foreach (var item in source)
            {
                list.Add(item);
            }

            return list;
        }

        return _items.Cast<object?>().ToList();
    }

    private void Rebuild()
    {
        if (_itemsPanel is null)
        {
            return;
        }

        _itemsPanel.Children.Clear();
        _segments.Clear();
        _ellipsisSegment = null;

        var items = GetItems();

        for (var i = 0; i < items.Count; i++)
        {
            var segment = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
            };

            if (i > 0)
            {
                segment.Children.Add(CreateSeparator());
            }

            var text = GetText(items[i]);
            if (i == items.Count - 1)
            {
                // 最后一项是当前页：加粗、不可点
                var current = new TextBlock
                {
                    Text = text,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                current.Classes.Add("bc-current");
                segment.Children.Add(current);
            }
            else
            {
                var index = i;
                var link = new Button
                {
                    Content = text,
                    VerticalContentAlignment = VerticalAlignment.Center,
                };
                link.Classes.Add("bc-link");
                link.Click += (_, _) => RaiseItemClicked(index);
                segment.Children.Add(link);
            }

            _segments.Add(segment);
        }

        if (items.Count > 1)
        {
            var ellipsisSegment = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
            };
            ellipsisSegment.Children.Add(CreateSeparator());

            var more = new Button
            {
                Content = "…",
                VerticalContentAlignment = VerticalAlignment.Center,
            };
            more.Classes.Add("bc-link");
            more.Classes.Add("bc-more");
            ToolTip.SetTip(more, "展开全部");
            more.Click += (_, _) => IsExpanded = true;
            ellipsisSegment.Children.Add(more);
            _ellipsisSegment = ellipsisSegment;
        }

        for (var i = 0; i < _segments.Count; i++)
        {
            _itemsPanel.Children.Add(_segments[i]);
        }

        if (_ellipsisSegment is not null)
        {
            // 放在第一项后面；折叠时露出，展开时始终隐藏
            _itemsPanel.Children.Insert(1, _ellipsisSegment);
            _ellipsisSegment.IsVisible = false;
        }

        Dispatcher.UIThread.Post(UpdateOverflow, DispatcherPriority.Loaded);
    }

    private TextBlock CreateSeparator()
    {
        var separator = new TextBlock
        {
            Text = Separator,
            VerticalAlignment = VerticalAlignment.Center,
        };
        separator.Classes.Add("bc-separator");
        return separator;
    }

    private string GetText(object? item)
    {
        if (item is null)
        {
            return string.Empty;
        }

        if (item is string text)
        {
            return text;
        }

        if (!string.IsNullOrWhiteSpace(DisplayMemberPath))
        {
            var property = item.GetType().GetProperty(DisplayMemberPath, BindingFlags.Public | BindingFlags.Instance);
            if (property is not null && property.CanRead)
            {
                return property.GetValue(item)?.ToString() ?? string.Empty;
            }
        }

        return item.ToString() ?? string.Empty;
    }

    private void RaiseItemClicked(int index)
    {
        var items = GetItems();
        if (index < 0 || index >= items.Count)
        {
            return;
        }

        ItemClicked?.Invoke(this, new BreadcrumbItemClickEventArgs(index, GetText(items[index]), items[index]));
    }

    private void UpdateOverflow()
    {
        if (_updatingOverflow || _itemsPanel is null || _segments.Count == 0)
        {
            return;
        }

        _updatingOverflow = true;
        try
        {
            // 先全部显示，按完整宽度判断；隐藏项在布局前就确定好
            foreach (var segment in _segments)
            {
                segment.IsVisible = true;
            }

            if (_ellipsisSegment is not null)
            {
                _ellipsisSegment.IsVisible = false;
            }

            if (IsExpanded || _segments.Count <= 2)
            {
                return;
            }

            var available = _scrollViewer?.Viewport.Width ?? 0;
            if (double.IsNaN(available) || available <= 1)
            {
                available = Bounds.Width;
            }

            if (available <= 1)
            {
                return;
            }

            var total = MeasureWidth(_segments);
            if (total <= available + 0.5 || _ellipsisSegment is null)
            {
                return;
            }

            var firstWidth = MeasureWidth(_segments[0]);
            var ellipsisWidth = MeasureWidth(_ellipsisSegment);

            // 保留末尾 3 项以内的尽可能多项；放不下就逐项减少
            var tailCount = Math.Min(3, _segments.Count - 1);
            for (; tailCount >= 1; tailCount--)
            {
                var width = firstWidth + ellipsisWidth;
                for (var i = _segments.Count - tailCount; i < _segments.Count; i++)
                {
                    width += MeasureWidth(_segments[i]);
                }

                if (width <= available + 0.5 || tailCount == 1)
                {
                    var firstTailIndex = _segments.Count - tailCount;
                    for (var i = 1; i < firstTailIndex; i++)
                    {
                        _segments[i].IsVisible = false;
                    }

                    _ellipsisSegment.IsVisible = firstTailIndex > 1;
                    break;
                }
            }
        }
        finally
        {
            _updatingOverflow = false;
            InvalidateMeasure();
        }
    }

    private static double MeasureWidth(IEnumerable<Control> controls)
    {
        var width = 0d;
        foreach (var control in controls)
        {
            width += MeasureWidth(control);
        }

        return width;
    }

    private static double MeasureWidth(Control control)
    {
        control.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return control.DesiredSize.Width;
    }
}
