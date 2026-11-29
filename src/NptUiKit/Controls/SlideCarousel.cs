using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Npt.UiKit;

/// <summary>
/// 图片 / 卡片轮播。任意 <see cref="ItemsSource"/>（通常放 Border、Image，或数据 + ItemTemplate）：
///
///   · SelectedIndex 从 0 开始，默认双向绑定，空集合为 -1；首尾循环；
///   · 切换：旧页向左/右滑出、新页从反方向滑入并淡入，220ms CubicEaseOut；
///   · 自动播放：AutoPlayInterval 默认 4s，指针悬停、拖拽、手动切换都会重新计时；
///   · 交互：左右箭头、底部指示点、鼠标左右拖拽（超过 40px 触发）、键盘 ←/→；
///   · 少于 2 项时不显示箭头和指示点，空集合显示「暂无内容」。
///
///   &lt;SlideCarousel Height="320" AutoPlay="True" ItemsSource="{Binding Banners}" /&gt;
/// </summary>
public class SlideCarousel : TemplatedControl
{
    /// <summary>切换动画时长（220ms）。</summary>
    public static readonly TimeSpan SwitchDuration = TimeSpan.FromMilliseconds(220);

    /// <summary>拖拽超过这个距离（px）触发切换。</summary>
    public const double DragThreshold = 40;

    /// <summary>自动播放间隔下限。</summary>
    public static readonly TimeSpan MinAutoPlayInterval = TimeSpan.FromMilliseconds(500);

    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<SlideCarousel, IEnumerable?>(nameof(ItemsSource));

    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<SlideCarousel, IDataTemplate?>(nameof(ItemTemplate));

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<SlideCarousel, int>(
            nameof(SelectedIndex),
            defaultValue: 0,
            defaultBindingMode: BindingMode.TwoWay,
            coerce: static (instance, value) => ((SlideCarousel)instance).CoerceIndex(value));

    public static readonly StyledProperty<bool> AutoPlayProperty =
        AvaloniaProperty.Register<SlideCarousel, bool>(nameof(AutoPlay));

    public static readonly StyledProperty<TimeSpan> AutoPlayIntervalProperty =
        AvaloniaProperty.Register<SlideCarousel, TimeSpan>(
            nameof(AutoPlayInterval),
            TimeSpan.FromSeconds(4),
            coerce: static (_, value) =>
                value < MinAutoPlayInterval ? MinAutoPlayInterval : value);

    /// <summary>当前页所有可选内容，按 ItemsSource 的顺序缓存。</summary>
    private readonly List<object?> _items = [];

    /// <summary>切换动画的过渡；只在需要动画的那两个 ContentPresenter 上临时挂。</summary>
    private readonly Transitions _slideTransitions = new()
    {
        new TransformOperationsTransition
        {
            Property = Visual.RenderTransformProperty,
            Duration = SwitchDuration,
            Easing = new CubicEaseOut()
        },
        new DoubleTransition
        {
            Property = Visual.OpacityProperty,
            Duration = SwitchDuration,
            Easing = new CubicEaseOut()
        }
    };

    private Panel? _stage;
    private StackPanel? _dots;
    private Border? _dotsHost;
    private TextBlock? _empty;
    private Button? _previousButton;
    private Button? _nextButton;
    private ContentPresenter? _current;
    private ContentPresenter? _outgoing;
    private INotifyCollectionChanged? _collection;
    private DispatcherTimer? _timer;

    /// <summary>当前画面显示的是第几项；-1 表示还没渲染。</summary>
    private int _shownIndex = -1;

    /// <summary>切换动画的序号：后一次切换会让前一次的收尾失效。</summary>
    private int _transition;

    private bool _suppressSelection;
    private bool _isAttached;
    private bool _pointerDown;
    private bool _dragging;
    private Point _dragStart;
    private double _dragOffset;

    static SlideCarousel()
    {
        FocusableProperty.OverrideDefaultValue<SlideCarousel>(true);

        ItemsSourceProperty.Changed.AddClassHandler<SlideCarousel>((carousel, change) =>
            carousel.OnItemsSourceChanged(change));
        ItemTemplateProperty.Changed.AddClassHandler<SlideCarousel>((carousel, _) =>
            carousel.RebuildItems());
        SelectedIndexProperty.Changed.AddClassHandler<SlideCarousel>((carousel, _) =>
            carousel.OnSelectedIndexChanged());
        AutoPlayProperty.Changed.AddClassHandler<SlideCarousel>((carousel, _) =>
            carousel.UpdateTimer());
        AutoPlayIntervalProperty.Changed.AddClassHandler<SlideCarousel>((carousel, _) =>
            carousel.UpdateTimer());
    }

    /// <summary>当前页变化。参数是新的索引（从 0 开始）。</summary>
    public event EventHandler<int>? SelectionChanged;

    /// <summary>轮播内容；元素是控件时直接显示，是数据时配合 <see cref="ItemTemplate"/>。</summary>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>数据项模板；直接放控件时留空。</summary>
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>当前页索引，从 0 开始，默认双向绑定；空集合为 -1。</summary>
    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    /// <summary>是否自动播放（默认关闭，按需打开）。</summary>
    public bool AutoPlay
    {
        get => GetValue(AutoPlayProperty);
        set => SetValue(AutoPlayProperty, value);
    }

    /// <summary>自动播放间隔，默认 4s，最小 500ms。</summary>
    public TimeSpan AutoPlayInterval
    {
        get => GetValue(AutoPlayIntervalProperty);
        set => SetValue(AutoPlayIntervalProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(SlideCarousel);

    /// <summary>
    /// 摘下页面层：先清空 Content 再移出可视树。
    /// ContentPresenter 即使离开可视树，仍会把内容控件挂在自己的视觉子级里；
    /// 不释放的话，同一个控件下次被复用时就会抛“已有 visual parent”。
    /// </summary>
    private void DetachPresenter(ContentPresenter? presenter)
    {
        if (presenter is null)
            return;

        presenter.Content = null;

        if (_stage is not null && _stage.Children.Contains(presenter))
            _stage.Children.Remove(presenter);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_previousButton is not null)
            _previousButton.Click -= OnPreviousClick;

        if (_nextButton is not null)
            _nextButton.Click -= OnNextClick;

        _stage = e.NameScope.Find<Panel>("PART_Stage");
        _dots = e.NameScope.Find<StackPanel>("PART_Dots");
        _dotsHost = e.NameScope.Find<Border>("PART_DotsHost");
        _empty = e.NameScope.Find<TextBlock>("PART_Empty");
        _previousButton = e.NameScope.Find<Button>("PART_Prev");
        _nextButton = e.NameScope.Find<Button>("PART_Next");

        if (_previousButton is not null)
            _previousButton.Click += OnPreviousClick;

        if (_nextButton is not null)
            _nextButton.Click += OnNextClick;

        // 模板重挂时旧的视觉层作废，按当前索引重新摆一次（不做动画）
        if (_current is not null)
            _current.Content = null;

        if (_outgoing is not null)
            _outgoing.Content = null;

        _current = null;
        _outgoing = null;
        _shownIndex = -1;

        BuildDots();
        RebuildItems();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        UpdateTimer();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        StopTimer();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);

        // 悬停暂停自动播放
        if (AutoPlay)
            StopTimer();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);

        if (!_pointerDown)
            UpdateTimer();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (_items.Count < 2 || _stage is null)
            return;

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        // 点在箭头 / 指示点上时交给按钮，不启动拖拽
        if (IsInsideButton(e.Source as Visual))
            return;

        _pointerDown = true;
        _dragging = false;
        _dragStart = e.GetPosition(this);
        _dragOffset = 0;
        Focus();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (!_pointerDown || _current is null)
            return;

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            EndDrag(e.Pointer, cancelled: true);
            return;
        }

        var dx = e.GetPosition(this).X - _dragStart.X;

        if (!_dragging)
        {
            // 小位移不算拖拽，避免破坏内容里的点击
            if (Math.Abs(dx) < 5)
                return;

            _dragging = true;
            _current.Transitions = null;
            e.Pointer.Capture(this);
        }

        _dragOffset = dx;

        // 拖拽期间 1:1 跟随，过渡临时摘掉；松手时再挂回来做收尾动画
        _current.RenderTransform = Translation(dx);
        _current.Opacity = 1 - Math.Min(Math.Abs(dx) / (Math.Max(1, StageWidth()) * 2), 0.25);
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        EndDrag(e.Pointer);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        EndDrag(null, cancelled: true);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (_items.Count < 2)
            return;

        switch (e.Key)
        {
            case Key.Left:
                GoTo(_shownIndex - 1, -1);
                break;
            case Key.Right:
                GoTo(_shownIndex + 1, 1);
                break;
            case Key.Home:
                GoTo(0, _shownIndex > 0 ? -1 : 1);
                break;
            case Key.End:
                GoTo(_items.Count - 1, 1);
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    private void OnItemsSourceChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (_collection is not null)
            _collection.CollectionChanged -= OnCollectionChanged;

        _collection = change.NewValue as INotifyCollectionChanged;

        if (_collection is not null)
            _collection.CollectionChanged += OnCollectionChanged;

        RebuildItems();
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => RebuildItems();

    private void OnSelectedIndexChanged()
    {
        if (_suppressSelection || _items.Count == 0)
            return;

        var index = Math.Clamp(SelectedIndex, 0, _items.Count - 1);
        var direction = _shownIndex < 0 || index >= _shownIndex ? 1 : -1;
        var previous = _shownIndex;

        Show(index, direction, animate: _stage is not null && previous >= 0);

        if (previous != index)
            SelectionChanged?.Invoke(this, index);

        RestartTimer();
    }

    /// <summary>重新读取 ItemsSource，重建指示点并回到当前位置。</summary>
    private void RebuildItems()
    {
        _items.Clear();

        if (ItemsSource is { } source)
        {
            foreach (var item in source)
                _items.Add(item);
        }

        var count = _items.Count;
        var selected = count == 0 ? -1 : Math.Clamp(SelectedIndex, 0, count - 1);

        // 集合变化时静默夹取索引，不触发“跳转到新页”的动画
        _suppressSelection = true;
        SetCurrentValue(SelectedIndexProperty, selected);
        _suppressSelection = false;

        // 让上一轮还没收尾的动画失效
        _transition++;

        if (_stage is not null)
        {
            DetachPresenter(_current);
            DetachPresenter(_outgoing);
            _stage.Children.Clear();
            _current = null;
            _outgoing = null;
            _shownIndex = -1;

            if (selected >= 0)
                Show(selected, 1, animate: false);
        }
        else
        {
            _shownIndex = -1;
        }

        BuildDots();
        UpdateChrome();
        RestartTimer();
    }

    /// <summary>把画面切到第 index 项；direction 为 +1 表示向左滑到下一页，-1 相反。</summary>
    private void Show(int index, int direction, bool animate, double fromOffset = 0)
    {
        _shownIndex = index;

        if (_stage is null || index < 0 || index >= _items.Count)
            return;

        // 清掉上一次动画还没收尾的旧层，保证屏幕上最多两层。
        // ContentPresenter 被摘掉后仍持有内容控件，必须先释放，否则下次复用会报“已有父级”。
        if (_outgoing is not null)
        {
            DetachPresenter(_outgoing);
            _outgoing = null;
        }

        var outgoing = _current;
        var incoming = CreatePresenter(index);
        _current = incoming;

        if (!animate || outgoing is null || _stage.Bounds.Width < 1)
        {
            incoming.Opacity = 1;
            incoming.RenderTransform = null;
            _stage.Children.Add(incoming);

            if (outgoing is not null)
                DetachPresenter(outgoing);

            UpdateDots();
            return;
        }

        var width = StageWidth();
        var sign = direction >= 0 ? 1d : -1d;

        // 起点在挂过渡之前摆好：入场时不会从 0 位置“飞”过来
        incoming.Opacity = 0;
        incoming.RenderTransform = Translation((sign * width) + fromOffset);
        _stage.Children.Add(incoming);

        outgoing.Transitions = _slideTransitions;
        incoming.Transitions = _slideTransitions;

        _outgoing = outgoing;
        var token = ++_transition;

        incoming.RenderTransform = Translation(0);
        incoming.Opacity = 1;
        outgoing.RenderTransform = Translation(-sign * width);
        outgoing.Opacity = 0;

        UpdateDots();
        _ = FinishSwapAsync(token, incoming, outgoing);
    }

    private async Task FinishSwapAsync(int token, ContentPresenter incoming, ContentPresenter outgoing)
    {
        try
        {
            await Task.Delay(SwitchDuration + TimeSpan.FromMilliseconds(30));
        }
        catch (Exception)
        {
            return;
        }

        // 已经切到别页了：收尾交给新的一次
        if (token != _transition || _outgoing != outgoing)
            return;

        DetachPresenter(outgoing);
        _outgoing = null;
        incoming.Transitions = null;
    }

    /// <summary>内部导航：循环取模，写回 SelectedIndex 后做视觉切换。</summary>
    private void GoTo(int index, int direction, double fromOffset = 0)
    {
        var count = _items.Count;

        if (count == 0)
            return;

        index = ((index % count) + count) % count;

        if (index == _shownIndex && _current is not null)
            return;

        _suppressSelection = true;
        SetCurrentValue(SelectedIndexProperty, index);
        _suppressSelection = false;

        var animate = _stage is not null && _shownIndex >= 0;
        Show(index, direction, animate, fromOffset);

        SelectionChanged?.Invoke(this, index);
        RestartTimer();
    }

    private ContentPresenter CreatePresenter(int index)
    {
        var presenter = new ContentPresenter
        {
            Content = index >= 0 && index < _items.Count ? _items[index] : null,
            ContentTemplate = ItemTemplate,
            HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
            VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Stretch
        };

        presenter.Classes.Add("carousel-slide");
        return presenter;
    }

    private void OnPreviousClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) =>
        GoTo(_shownIndex - 1, -1);

    private void OnNextClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) =>
        GoTo(_shownIndex + 1, 1);

    private void OnDotClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button { Tag: int index } || index == _shownIndex)
            return;

        GoTo(index, index > _shownIndex ? 1 : -1);
    }

    private void BuildDots()
    {
        if (_dots is null)
            return;

        _dots.Children.Clear();

        for (var index = 0; index < _items.Count; index++)
        {
            var dot = new Button { Tag = index };
            dot.Classes.Add("carousel-dot");
            dot.Click += OnDotClick;
            ToolTip.SetTip(dot, $"第 {index + 1} 张");
            _dots.Children.Add(dot);
        }

        UpdateDots();
    }

    private void UpdateDots()
    {
        if (_dots is null)
            return;

        foreach (var child in _dots.Children)
        {
            if (child is Button { Tag: int index } dot)
                dot.Classes.Set("current", index == _shownIndex);
        }
    }

    /// <summary>少于两项时隐藏箭头和指示点；空集合显示占位提示。</summary>
    private void UpdateChrome()
    {
        var multiple = _items.Count > 1;

        if (_previousButton is not null)
            _previousButton.IsVisible = multiple;

        if (_nextButton is not null)
            _nextButton.IsVisible = multiple;

        if (_dotsHost is not null)
            _dotsHost.IsVisible = multiple;

        if (_empty is not null)
            _empty.IsVisible = _items.Count == 0;
    }

    private void UpdateTimer()
    {
        if (!AutoPlay || !_isAttached || _items.Count < 2 || IsPointerOver || _pointerDown)
        {
            StopTimer();
            return;
        }

        if (_timer is null)
        {
            _timer = new DispatcherTimer();
            _timer.Tick += OnTick;
        }

        _timer.Interval = AutoPlayInterval;
        _timer.Stop();
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (IsPointerOver || _pointerDown)
        {
            StopTimer();
            return;
        }

        GoTo(_shownIndex < 0 ? 0 : _shownIndex + 1, 1);
    }

    /// <summary>手动切换后重新计时，避免刚点完就被自动播放接管。</summary>
    private void RestartTimer()
    {
        if (AutoPlay)
            UpdateTimer();
    }

    private void StopTimer() => _timer?.Stop();

    private void EndDrag(IPointer? pointer, bool cancelled = false)
    {
        _pointerDown = false;

        if (!_dragging)
        {
            _dragOffset = 0;

            if (pointer is not null && ReferenceEquals(pointer.Captured, this))
                pointer.Capture(null);

            return;
        }

        // 先清拖拽状态再释放捕获：Capture(null) 会同步触发 OnPointerCaptureLost，
        // 若此时 _dragging 还是 true，嵌套的 EndDrag 会按“取消”把位移吞掉。
        _dragging = false;
        var dx = _dragOffset;
        _dragOffset = 0;

        if (pointer is not null && ReferenceEquals(pointer.Captured, this))
            pointer.Capture(null);

        if (_current is null)
            return;

        _current.Transitions = _slideTransitions;

        if (!cancelled && Math.Abs(dx) >= DragThreshold)
        {
            var direction = dx < 0 ? 1 : -1;
            GoTo(_shownIndex + direction, direction, dx);
            return;
        }

        // 回弹：位移和透明度都回到原位
        _current.RenderTransform = Translation(0);
        _current.Opacity = 1;
    }

    private static bool IsInsideButton(Visual? source)
    {
        if (source is null)
            return false;

        return source is Button || source.FindAncestorOfType<Button>() is not null;
    }

    private double StageWidth()
    {
        var width = _stage?.Bounds.Width ?? 0;

        if (width < 1)
            width = Bounds.Width;

        return width < 1 ? 320 : width;
    }

    private static ITransform Translation(double x) =>
        TransformOperations.Parse(FormattableString.Invariant($"translateX({x:0.###}px)"));

    private int CoerceIndex(int value)
    {
        var count = _items.Count;

        if (count == 0)
            return -1;

        return Math.Clamp(value, 0, count - 1);
    }
}
