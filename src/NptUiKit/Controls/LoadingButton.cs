using Avalonia;
using Avalonia.Controls;

namespace Npt.UiKit;

/// <summary>
/// 带加载态的强调按钮：<see cref="IsBusy"/> 为 true 时把正文换成一段转圈，
/// 按钮自动进入禁用态，结束后回到正常按钮。
///
///   · 外观与 <c>Button.wui accent</c> 一致：强调色实心、圆角 4、高 32；
///   · 宽度不跳变：正文不隐藏、也不移出布局，只把不透明度压到 0，转圈叠在同一个
///     Grid 单元里；所以「保存并同步 → 转圈」时按钮宽度保持原样；
///   · 禁用不覆盖用户的 IsEnabled：重写 <see cref="IsEnabledCore"/>，绑到 ViewModel
///     的 IsEnabled 仍照常工作；
///   · 转圈动画只写在主题层（Themes/WinUI/LoadingButton.axaml 的 :busy 样式动画），
///     控件代码里没有 timer；
///   · <see cref="RunAsync"/> 把「置忙 → 等异步操作 → 复原」收成一行，
///     异常也会在 finally 里复原，不会把按钮卡在忙碌态。
///
///   &lt;LoadingButton Content="保存并同步" IsBusy="{Binding IsSaving}" /&gt;
/// </summary>
public class LoadingButton : Button
{
    public static readonly StyledProperty<bool> IsBusyProperty =
        AvaloniaProperty.Register<LoadingButton, bool>(nameof(IsBusy));

    public static readonly StyledProperty<double> SpinnerSizeProperty =
        AvaloniaProperty.Register<LoadingButton, double>(
            nameof(SpinnerSize), 16d,
            coerce: static (_, value) => Math.Clamp(value, MinSpinnerSize, MaxSpinnerSize));

    /// <summary>转圈最小直径（px）。</summary>
    public const double MinSpinnerSize = 10d;

    /// <summary>转圈最大直径（px）。</summary>
    public const double MaxSpinnerSize = 24d;

    static LoadingButton()
    {
        IsBusyProperty.Changed.AddClassHandler<LoadingButton>((button, _) => button.OnIsBusyChanged());
    }

    /// <summary>是否正在等待异步操作：显示转圈并禁用点击。</summary>
    public bool IsBusy
    {
        get => GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    /// <summary>转圈直径（px），限制在 10–24，默认 16。</summary>
    public double SpinnerSize
    {
        get => GetValue(SpinnerSizeProperty);
        set => SetValue(SpinnerSizeProperty, value);
    }

    /// <summary>忙碌时禁用，但不改动用户设置的 IsEnabled（绑定不会被覆盖）。</summary>
    protected override bool IsEnabledCore => base.IsEnabledCore && !IsBusy;

    /// <summary>
    /// 异步点击的推荐写法：自动置忙、期间不可重复点击，任务完成（或抛异常）后复原。
    ///
    ///   private async void OnSaveClick(object? sender, RoutedEventArgs e)
    ///   {
    ///       if (sender is LoadingButton button)
    ///           await button.RunAsync(() => SaveAsync());
    ///   }
    /// </summary>
    /// <param name="operation">要等待的异步操作。</param>
    public async Task RunAsync(Func<Task> operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        // 已经忙了就不重入：避免双击排队两次保存
        if (IsBusy)
            return;

        // SetCurrentValue：即使外面把 IsBusy 绑到了 ViewModel，也不会把绑定顶掉
        SetCurrentValue(IsBusyProperty, true);

        try
        {
            await operation();
        }
        finally
        {
            SetCurrentValue(IsBusyProperty, false);
        }
    }

    protected override void OnClick()
    {
        // 双保险：禁用态下正常收不到点击，但代码里 RaiseEvent 仍可能调进来
        if (IsBusy)
            return;

        base.OnClick();
    }

    private void OnIsBusyChanged()
    {
        // 转圈动画与正文隐藏都挂在 :busy 上，控件代码只负责切伪类
        PseudoClasses.Set(":busy", IsBusy);

        // IsEnabledCore 变了要主动通知，按钮才会真正进入禁用态
        UpdateIsEffectivelyEnabled();
    }
}
