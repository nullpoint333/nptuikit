using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace Npt.UiKit;

/// <summary>
/// 横向步骤条（HandyControl StepBar 的三态思路，外观按 WinUI 3 重画）：
///
///   · 已完成：强调色实心圆 + 对勾，标题正文色；
///   · 当前：强调色描边 + 强调色序号 + 强调色 SemiBold 标题；
///   · 未开始：灰色描边 + 灰色序号与标题；
///   · 连接线在 CurrentIndex 之前用强调色、之后用 Wui.Divider，换步时 180ms 过渡。
///
///   标题放在圆圈下方：横向排列时圆圈和连接线能保持在同一水平线上，
///   标题再长也只是在各自列内换行，不会把连接线挤歪或把步骤拉得过宽。
///
///   &lt;StepBar Steps="{Binding StepTitles}" CurrentIndex="{Binding CurrentStep, Mode=TwoWay}" /&gt;
/// </summary>
public class StepBar : TemplatedControl
{
    public static readonly StyledProperty<IList<string>?> StepsProperty =
        AvaloniaProperty.Register<StepBar, IList<string>?>(nameof(Steps));

    public static readonly StyledProperty<int> CurrentIndexProperty =
        AvaloniaProperty.Register<StepBar, int>(
            nameof(CurrentIndex),
            defaultValue: 0,
            defaultBindingMode: BindingMode.TwoWay,
            coerce: static (instance, value) =>
            {
                var steps = ((StepBar)instance).Steps;
                var count = steps?.Count ?? 0;
                return count == 0 ? 0 : Math.Clamp(value, 0, count - 1);
            });

    private UniformGrid? _host;
    private readonly List<StepBarItem> _items = [];
    private IList<string>? _watchedSteps;
    private INotifyCollectionChanged? _watchedCollection;

    /// <summary>步骤标题集合。传入 ObservableCollection 时会跟随增删自动重建。</summary>
    public IList<string>? Steps
    {
        get => GetValue(StepsProperty);
        set => SetValue(StepsProperty, value);
    }

    /// <summary>当前步骤，从 0 开始；支持双向绑定，越界自动夹到有效范围。</summary>
    public int CurrentIndex
    {
        get => GetValue(CurrentIndexProperty);
        set => SetValue(CurrentIndexProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(StepBar);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _host = e.NameScope.Find<UniformGrid>("PART_Steps");
        BuildItems();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachCollection();
        BuildItems();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        DetachCollection();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == StepsProperty)
        {
            AttachCollection();
            ClampCurrentIndex();
            BuildItems();
        }
        else if (change.Property == CurrentIndexProperty)
        {
            UpdateStates();
        }
    }

    private void AttachCollection()
    {
        if (ReferenceEquals(_watchedSteps, Steps))
            return;

        DetachCollection();

        _watchedSteps = Steps;

        if (Steps is INotifyCollectionChanged collection)
        {
            _watchedCollection = collection;
            collection.CollectionChanged += OnStepsCollectionChanged;
        }
    }

    private void DetachCollection()
    {
        if (_watchedCollection is not null)
            _watchedCollection.CollectionChanged -= OnStepsCollectionChanged;

        _watchedCollection = null;
        _watchedSteps = null;
    }

    private void OnStepsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        ClampCurrentIndex();
        BuildItems();
    }

    private void ClampCurrentIndex()
    {
        var count = Steps?.Count ?? 0;

        // 允许等于 count：表示"全部完成"（最后一步也已完成），最后一个合法值是 count
        var max = Math.Max(0, count);

        if (CurrentIndex > max)
            SetCurrentValue(CurrentIndexProperty, max);
        else if (CurrentIndex < 0)
            SetCurrentValue(CurrentIndexProperty, 0);
    }

    private void BuildItems()
    {
        if (_host is null)
            return;

        _host.Children.Clear();
        _items.Clear();

        var steps = Steps;

        if (steps is null || steps.Count == 0)
        {
            _host.Columns = 1;
            return;
        }

        _host.Columns = steps.Count;

        for (var index = 0; index < steps.Count; index++)
        {
            var item = new StepBarItem
            {
                Title = steps[index] ?? string.Empty,
                Number = index + 1
            };

            _items.Add(item);
            _host.Children.Add(item);
        }

        UpdateStates();
    }

    private void UpdateStates()
    {
        for (var index = 0; index < _items.Count; index++)
        {
            var allDone = CurrentIndex >= _items.Count;
            var current = !allDone && index == CurrentIndex;
            var completed = index < CurrentIndex;
            var leftDone = index > 0 && index <= CurrentIndex;
            var rightDone = allDone || index < CurrentIndex;

            _items[index].SetState(
                isCompleted: completed,
                isCurrent: current,
                isFirst: index == 0,
                isLast: index == _items.Count - 1,
                leftLineDone: leftDone,
                rightLineDone: rightDone);
        }
    }
}

/// <summary>
/// 步骤条里的单个步骤。视觉都在 Themes/WinUI/StepBar.axaml 的模板里，
/// StepBar 只负责切换 completed / current / first / last 等状态类。
/// </summary>
public class StepBarItem : TemplatedControl
{
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<StepBarItem, string?>(nameof(Title));

    public static readonly StyledProperty<int> NumberProperty =
        AvaloniaProperty.Register<StepBarItem, int>(nameof(Number));

    /// <summary>步骤标题。</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>圆圈里显示的序号（从 1 开始）。</summary>
    public int Number
    {
        get => GetValue(NumberProperty);
        set => SetValue(NumberProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(StepBarItem);

    internal void SetState(
        bool isCompleted,
        bool isCurrent,
        bool isFirst,
        bool isLast,
        bool leftLineDone,
        bool rightLineDone)
    {
        Classes.Set("completed", isCompleted);
        Classes.Set("current", isCurrent);
        Classes.Set("first", isFirst);
        Classes.Set("last", isLast);
        Classes.Set("left-done", leftLineDone);
        Classes.Set("right-done", rightLineDone);
    }
}
