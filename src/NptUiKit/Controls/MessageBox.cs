using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Npt.UiKit;

/// <summary>
/// 常用消息框的静态帮助类，内部就是一个挂在窗口覆盖层上的 <see cref="Dialog"/>：
///
///   · <see cref="ShowAsync"/>：确定 / 取消两键，await 返回 true / false（ESC、点遮罩也算取消）；
///   · <see cref="ShowInfoAsync"/> / <see cref="ShowErrorAsync"/>：单按钮，只提示不取值；
///   · 挂到 <c>OverlayLayer</c> 上并铺满窗口，所以不需要在页面 XAML 里预留 Dialog。
///
/// 依赖 Themes/WinUI/Dialog.axaml，记得在 App.axaml 的 Application.Styles 里加入。
/// </summary>
public static class MessageBox
{
    /// <summary>确定 / 取消对话框；返回用户是否确认。</summary>
    public static async Task<bool> ShowAsync(
        Window owner,
        string title,
        string message,
        string okText = "确定",
        string cancelText = "取消")
        => await ShowCoreAsync(owner, title, message, okText, cancelText).ConfigureAwait(true);

    /// <summary>只有一个「确定」的信息框。</summary>
    public static async Task ShowInfoAsync(
        Window owner,
        string title,
        string message,
        string okText = "确定")
        => await ShowCoreAsync(owner, title, message, okText, null).ConfigureAwait(true);

    /// <summary>只有一个「确定」的错误框（外观与信息框一致，语义由调用方决定）。</summary>
    public static async Task ShowErrorAsync(
        Window owner,
        string title,
        string message,
        string okText = "确定")
        => await ShowCoreAsync(owner, title, message, okText, null).ConfigureAwait(true);

    private static async Task<bool> ShowCoreAsync(
        Window owner,
        string title,
        string message,
        string okText,
        string? cancelText)
    {
        ArgumentNullException.ThrowIfNull(owner);

        var layer = OverlayLayer.GetOverlayLayer(owner)
            ?? throw new InvalidOperationException(
                "当前窗口没有 OverlayLayer，MessageBox 无法覆盖窗口；请把 Dialog 直接放进页面最外层 Grid。");

        var result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var dialog = new Dialog
        {
            Title = title,
            Content = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                Classes = { "wui-body" }
            },
            PrimaryButtonText = okText,
            SecondaryButtonText = cancelText ?? string.Empty,
            CloseOnMaskClick = false,
            IsPrimaryDefault = true
        };

        void SyncSize()
        {
            var size = owner.ClientSize;

            if (size.Width > 0)
                dialog.Width = size.Width;

            if (size.Height > 0)
                dialog.Height = size.Height;
        }

        void OnOwnerSizeChanged(object? sender, SizeChangedEventArgs e) => SyncSize();

        dialog.PrimaryClicked += (_, _) => result.TrySetResult(true);
        dialog.SecondaryClicked += (_, _) => result.TrySetResult(false);
        dialog.Closed += (_, _) =>
        {
            owner.SizeChanged -= OnOwnerSizeChanged;
            layer.Children.Remove(dialog);

            // ESC / 点遮罩 / 直接改 IsOpen 关掉时没有按钮结果，按取消处理
            result.TrySetResult(false);
            closed.TrySetResult();
        };

        SyncSize();
        owner.SizeChanged += OnOwnerSizeChanged;
        layer.Children.Add(dialog);

        dialog.ApplyTemplate();

        if (!dialog.IsTemplateReady)
        {
            owner.SizeChanged -= OnOwnerSizeChanged;
            layer.Children.Remove(dialog);

            throw new InvalidOperationException(
                "Dialog 的样式没有加载：请在 App.axaml 的 Application.Styles 里加入 " +
                "<StyleInclude Source=\"avares://NptUiKit/Themes/WinUI/Dialog.axaml\" />。");
        }

        dialog.IsOpen = true;

        var confirmed = await result.Task.ConfigureAwait(true);

        if (dialog.IsOpen)
            dialog.IsOpen = false;

        // 等关闭动画播完再返回，调用方紧接着关窗口也不会看到半截动画
        await closed.Task.ConfigureAwait(true);

        return confirmed;
    }
}
