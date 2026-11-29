using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Npt.UiKit;

/// <summary>
/// 评分里的一颗星。
///
/// 实心部分用「裁剪」实现：底层画空心星，顶层画实心星并用 <c>ClipToBounds</c> 的 Border 裁掉右半边，
/// 半星只要把顶层宽度改成一半即可——不需要算几何、不需要第二套路径。
/// 悬停放大由样式层完成（RenderTransform + 过渡），控件本身不管动画。
/// </summary>
public class RateItem : TemplatedControl
{
    public static readonly StyledProperty<Geometry?> IconProperty =
        AvaloniaProperty.Register<RateItem, Geometry?>(nameof(Icon));

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<RateItem, bool>(nameof(IsSelected));

    public static readonly StyledProperty<bool> IsHalfProperty =
        AvaloniaProperty.Register<RateItem, bool>(nameof(IsHalf));

    public static readonly StyledProperty<IBrush?> FillProperty =
        AvaloniaProperty.Register<RateItem, IBrush?>(nameof(Fill));

    public static readonly StyledProperty<IBrush?> EmptyProperty =
        AvaloniaProperty.Register<RateItem, IBrush?>(nameof(Empty));

    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<RateItem, bool>(nameof(IsReadOnly));

    private Border? _fill;

    static RateItem()
    {
        IsSelectedProperty.Changed.AddClassHandler<RateItem>((item, _) => item.UpdateFill());
        IsHalfProperty.Changed.AddClassHandler<RateItem>((item, _) => item.UpdateFill());
        IsReadOnlyProperty.Changed.AddClassHandler<RateItem>((item, e) =>
            item.Classes.Set("readonly", e.GetNewValue<bool>()));
    }

    /// <summary>星星形状。</summary>
    public Geometry? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>这一颗是否点亮（含半颗）。</summary>
    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>这一颗只点亮左半边。</summary>
    public bool IsHalf
    {
        get => GetValue(IsHalfProperty);
        set => SetValue(IsHalfProperty, value);
    }

    /// <summary>点亮色。</summary>
    public IBrush? Fill
    {
        get => GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    /// <summary>未点亮色。</summary>
    public IBrush? Empty
    {
        get => GetValue(EmptyProperty);
        set => SetValue(EmptyProperty, value);
    }

    /// <summary>只读时不响应悬停放大。</summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    protected override Type StyleKeyOverride => typeof(RateItem);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _fill = e.NameScope.Find<Border>("PART_Fill");
        UpdateFill();
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateFill();
    }

    private void UpdateFill()
    {
        if (_fill is null)
            return;

        var width = Bounds.Width > 0 ? Bounds.Width : Width;

        // 半星时 IsSelected 是 false，真正决定"有没有实心"的是两者之一
        _fill.IsVisible = IsSelected || IsHalf;
        _fill.Width = IsHalf && !double.IsNaN(width) ? width / 2 : double.NaN;
    }
}
