using System.Collections.ObjectModel;
using Avalonia.Threading;

namespace Npt.UiKit;

/// <summary>
/// Growl 浮窗的数据源。创建实例绑定给 <see cref="GrowlHost"/>，业务代码只调用
/// <see cref="Show(string, GrowlKind)"/>：自动去重、自动消失、限制同时显示条数，
/// 从后台线程调用会自动切回 UI 线程。
/// </summary>
public sealed class GrowlService
{
    /// <summary>当前显示中的提示，新的在上。</summary>
    public ObservableCollection<GrowlMessage> Items { get; } = [];

    /// <summary>最多同时显示的条数，超出时移除最旧的。</summary>
    public int MaxItems { get; set; } = 4;

    /// <summary>普通 / 成功提示的停留时长。</summary>
    public TimeSpan InfoDuration { get; set; } = TimeSpan.FromSeconds(6);

    /// <summary>警告 / 错误提示的停留时长。</summary>
    public TimeSpan WarningDuration { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>同一条提示还在屏幕上时不重复堆叠。</summary>
    public bool Deduplicate { get; set; } = true;

    public void Show(string message) => Show(message, GrowlKind.Info);

    public void Show(string message, bool warning)
        => Show(message, warning ? GrowlKind.Warning : GrowlKind.Info);

    public void Show(string message, GrowlKind kind)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => Show(message, kind));
            return;
        }

        var text = message.Trim();

        if (Deduplicate && Items.Any(g => g.Message == text && g.Kind == kind))
            return;

        var growl = new GrowlMessage(text, kind);
        growl.DismissCommand = new DelegateCommand(() => Dismiss(growl));

        Items.Insert(0, growl);

        while (Items.Count > MaxItems)
            Items.RemoveAt(Items.Count - 1);

        _ = AutoDismissAsync(growl);
    }

    public void Dismiss(GrowlMessage growl)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => Items.Remove(growl));
            return;
        }

        Items.Remove(growl);
    }

    public void Clear()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(Clear);
            return;
        }

        Items.Clear();
    }

    private async Task AutoDismissAsync(GrowlMessage growl)
    {
        await Task.Delay(growl.IsWarning ? WarningDuration : InfoDuration);

        if (Dispatcher.UIThread.CheckAccess())
            Items.Remove(growl);
        else
            Dispatcher.UIThread.Post(() => Items.Remove(growl));
    }
}
