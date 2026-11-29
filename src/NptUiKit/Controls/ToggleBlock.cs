using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace Npt.UiKit;

/// <summary>
/// 可选择的设置卡片：整卡可点，<see cref="ToggleButton.IsChecked"/> 支持双向绑定。
///
///   · 未选中：<c>Wui.ControlFill</c> 底 + 1px 边框；
///   · 选中：强调色 1px 描边 + 6% 强调底色 + 右上角对勾徽标（淡入 + 从 0.8 放大，120ms）；
///   · 悬停底色、边框过渡 120ms；按下有轻微压暗；
///   · 点击卡片任意位置切换；键盘 Space / Enter 切换（继承 ToggleButton 的语义与自动化 Peer）；
///   · <see cref="Icon"/> 是可选 Geometry，空时不占位（:icon 伪类控制图标区显隐）；
///   · 焦点框画在覆盖层，不挤动内容；禁用态整体压到 40% 并去掉手型光标。
///
///   &lt;ToggleBlock Title="标准保护" Description="每日增量备份，保留 30 天。"
///                 IsChecked="{Binding IsStandard, Mode=TwoWay}" /&gt;
/// </summary>
public class ToggleBlock : ToggleButton
{
    /// <summary>图标最小边长（px）。</summary>
    public const double MinIconSize = 12d;

    /// <summary>图标最大边长（px）。</summary>
    public const double MaxIconSize = 32d;

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<ToggleBlock, string?>(nameof(Title));

    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<ToggleBlock, string?>(nameof(Description));

    public static readonly StyledProperty<Geometry?> IconProperty =
        AvaloniaProperty.Register<ToggleBlock, Geometry?>(nameof(Icon));

    public static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<ToggleBlock, double>(
            nameof(IconSize), 20d,
            coerce: static (_, value) => Math.Clamp(value, MinIconSize, MaxIconSize));

    static ToggleBlock()
    {
        AffectsMeasure<ToggleBlock>(IconSizeProperty);

        IconProperty.Changed.AddClassHandler<ToggleBlock>((block, _) => block.UpdateIconState());
    }

    /// <summary>卡片主标题。</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>卡片说明文字，可换行。</summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>可选图标形状（24 viewBox 的 Geometry 最合适）；为空时不占位。</summary>
    public Geometry? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>图标边长（px），限制在 12–32，默认 20。</summary>
    public double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        // ToggleButton/Button 正常会处理 Space/Enter；万一基类没处理，这里补上，
        // 保证键盘也能切换（并标成 Handled，避免外层再响应一次）。
        if (e.Handled || !IsEffectivelyEnabled)
            return;

        if (e.Key is Key.Space or Key.Enter)
        {
            IsChecked = IsChecked != true;
            e.Handled = true;
        }
    }

    /// <summary>图标区的显隐交给样式层：代码只切 :icon 伪类。</summary>
    private void UpdateIconState() => PseudoClasses.Set(":icon", Icon is not null);
}
