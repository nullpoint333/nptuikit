using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;

namespace Npt.UiKit;

/// <summary>
/// 星级评分。交互与动画照搬 HandyControl 的 Rate，外观按 WinUI 3 重画：
///
///   · 悬停预览：指针扫过第 N 颗星时，前面全部点亮（不提交）；
///   · 半星：指针落在星星左半边就是半颗（AllowHalf）；
///   · 再点已选中的那颗清空（AllowClear）；
///   · 每颗星的悬停放大 1.12 倍、120ms 过渡——动画写在样式层（Themes/WinUI/Rate.axaml），
///     控件本身不含动画代码，和 HandyControl 的分工完全一致。
///
///   &lt;Rate Value="{Binding Score, Mode=TwoWay}" AllowHalf="True" ItemSize="28" /&gt;
/// </summary>
public class Rate : ItemsControl
{
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<Rate, double>(nameof(Value), defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<int> CountProperty =
        AvaloniaProperty.Register<Rate, int>(nameof(Count), 5);

    public static readonly StyledProperty<bool> AllowHalfProperty =
        AvaloniaProperty.Register<Rate, bool>(nameof(AllowHalf));

    public static readonly StyledProperty<bool> AllowClearProperty =
        AvaloniaProperty.Register<Rate, bool>(nameof(AllowClear), true);

    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<Rate, bool>(nameof(IsReadOnly));

    public static readonly StyledProperty<Geometry?> IconProperty =
        AvaloniaProperty.Register<Rate, Geometry?>(nameof(Icon));

    public static readonly StyledProperty<IBrush?> FillBrushProperty =
        AvaloniaProperty.Register<Rate, IBrush?>(nameof(FillBrush));

    public static readonly StyledProperty<IBrush?> EmptyBrushProperty =
        AvaloniaProperty.Register<Rate, IBrush?>(nameof(EmptyBrush));

    public static readonly StyledProperty<double> ItemSizeProperty =
        AvaloniaProperty.Register<Rate, double>(nameof(ItemSize), 24d);

    public static readonly StyledProperty<double> ItemSpacingProperty =
        AvaloniaProperty.Register<Rate, double>(nameof(ItemSpacing), 6d);

    private readonly List<RateItem> _items = [];

    /// <summary>悬停预览值；null 表示按 Value 显示。</summary>
    private double? _preview;

    static Rate()
    {
        FocusableProperty.OverrideDefaultValue<Rate>(true);

        ValueProperty.Changed.AddClassHandler<Rate>((rate, e) => rate.OnValueChanged(e));
        CountProperty.Changed.AddClassHandler<Rate>((rate, _) => rate.RebuildItems());
        AllowHalfProperty.Changed.AddClassHandler<Rate>((rate, _) =>
        {
            // 先赋 Value 再打开半星时，旧值已经被取整过，这里补一次夹取；
            // 更要紧的是让显示跟着 AllowHalf 立刻刷新。
            var coerced = rate.Coerce(rate.Value);

            if (Math.Abs(coerced - rate.Value) > 0.0001)
                rate.SetCurrentValue(ValueProperty, coerced);
            else
                rate.UpdateItems();
        });
        IsReadOnlyProperty.Changed.AddClassHandler<Rate>((rate, _) => rate.UpdateItems());
        IconProperty.Changed.AddClassHandler<Rate>((rate, _) => rate.ApplyItemVisuals());
    }

    /// <summary>值变化（点击或键盘）。</summary>
    public event EventHandler<double>? ValueChanged;

    /// <summary>当前分数，支持双向绑定。</summary>
    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    /// <summary>允许半星。</summary>
    public bool AllowHalf
    {
        get => GetValue(AllowHalfProperty);
        set => SetValue(AllowHalfProperty, value);
    }

    /// <summary>再次点击当前分数时清零。</summary>
    public bool AllowClear
    {
        get => GetValue(AllowClearProperty);
        set => SetValue(AllowClearProperty, value);
    }

    /// <summary>只读（仍显示分数，不响应鼠标键盘）。</summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>星星形状。</summary>
    public Geometry? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>已点亮星星的颜色。</summary>
    public IBrush? FillBrush
    {
        get => GetValue(FillBrushProperty);
        set => SetValue(FillBrushProperty, value);
    }

    /// <summary>未点亮星星的颜色。</summary>
    public IBrush? EmptyBrush
    {
        get => GetValue(EmptyBrushProperty);
        set => SetValue(EmptyBrushProperty, value);
    }

    /// <summary>单颗星边长。</summary>
    public double ItemSize
    {
        get => GetValue(ItemSizeProperty);
        set => SetValue(ItemSizeProperty, value);
    }

    /// <summary>星星之间的间距。</summary>
    public double ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(Rate);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        RebuildItems();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);

        // 指针离开整个控件：预览回到真实分数
        if (_preview is null)
            return;

        _preview = null;
        UpdateItems();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (IsReadOnly)
            return;

        var step = AllowHalf ? 0.5 : 1;
        var current = Coerce(Value);

        switch (e.Key)
        {
            case Key.Right or Key.Up:
                Commit(current + step);
                break;
            case Key.Left or Key.Down:
                Commit(current - step);
                break;
            case Key.Home:
                Commit(0);
                break;
            case Key.End:
                Commit(Count);
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    private void RebuildItems()
    {
        var count = Math.Max(0, Count);

        if (_items.Count != count)
        {
            _items.Clear();
            Items.Clear();

            for (var index = 1; index <= count; index++)
            {
                var item = new RateItem { Tag = index };
                AttachItem(item, index);
                _items.Add(item);
                Items.Add(item);
            }
        }

        ApplyItemVisuals();
        UpdateItems();
    }

    private void ApplyItemVisuals()
    {
        for (var i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            item.Width = ItemSize;
            item.Height = ItemSize;
            item.Margin = new Thickness(0, 0, i == _items.Count - 1 ? 0 : ItemSpacing, 0);
            item.Icon = Icon;
            item.Fill = FillBrush;
            item.Empty = EmptyBrush;
            item.IsReadOnly = IsReadOnly;
        }
    }

    private void AttachItem(RateItem item, int index)
    {
        item.PointerEntered += (_, e) =>
        {
            if (IsReadOnly)
                return;

            _preview = ValueAt(item, index, e);
            UpdateItems();
        };

        item.PointerMoved += (_, e) =>
        {
            if (IsReadOnly || !AllowHalf)
                return;

            var preview = ValueAt(item, index, e);
            if (_preview == preview)
                return;

            _preview = preview;
            UpdateItems();
        };

        item.PointerPressed += (_, e) =>
        {
            if (IsReadOnly || !e.GetCurrentPoint(item).Properties.IsLeftButtonPressed)
                return;

            Commit(ValueAt(item, index, e));
            e.Handled = true;
        };
    }

    /// <summary>指针位置换算成分数：左半边算半颗。</summary>
    private double ValueAt(RateItem item, int index, PointerEventArgs e)
    {
        if (!AllowHalf)
            return index;

        var x = e.GetPosition(item).X;
        return x < item.Bounds.Width / 2 ? index - 0.5 : index;
    }

    private void Commit(double value)
    {
        var next = Coerce(value);

        // 再点一次同一颗星 = 取消评分
        if (AllowClear && Math.Abs(next - Coerce(Value)) < 0.001)
            next = 0;

        _preview = null;
        Value = next;
        UpdateItems();
        ValueChanged?.Invoke(this, next);
    }

    /// <summary>把越界/不合法的值夹回合法范围（直接赋值 99 也会变成 Count，而不是只显示成满星）。</summary>
    private void OnValueChanged(AvaloniaPropertyChangedEventArgs e)
    {
        var newValue = e.GetNewValue<double>();
        var coerced = Coerce(newValue);

        if (Math.Abs(coerced - newValue) > 0.0001)
        {
            SetCurrentValue(ValueProperty, coerced);
            return;
        }

        UpdateItems();
    }

    private double Coerce(double value)
    {
        if (double.IsNaN(value))
            return 0;

        var max = Math.Max(0, Count);
        var result = Math.Clamp(value, 0, max);

        // 不允许半星时取整
        return AllowHalf ? Math.Round(result * 2, MidpointRounding.AwayFromZero) / 2 : Math.Round(result);
    }

    private void UpdateItems()
    {
        var value = Coerce(_preview ?? Value);

        for (var i = 0; i < _items.Count; i++)
        {
            var full = i + 1;
            var item = _items[i];

            item.IsSelected = value >= full;
            item.IsHalf = !item.IsSelected && AllowHalf && value >= full - 0.5;
        }
    }
}
