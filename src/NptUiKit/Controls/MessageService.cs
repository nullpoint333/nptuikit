using System.Collections.ObjectModel;
using Avalonia.Threading;

namespace Npt.UiKit;

/// <summary>
/// Message 全局消息提示的数据源（参考 Element UI 的 Message）。
///
/// 使用方式：创建一个实例，把 <see cref="Items"/> 绑定给页面最外层的 <see cref="MessageHost"/>，
/// 之后业务代码只调用 <see cref="Success(string, double, bool)"/> / <see cref="Warning(string, double, bool)"/> /
/// <see cref="Error(string, double, bool)"/> 等方法即可：自动消失、限制同时显示条数、
/// 从后台线程调用会自动切回 UI 线程。
/// </summary>
public sealed class MessageService
{
    /// <summary>当前显示中的消息，新的在下（Element 也是向下堆叠）。</summary>
    public ObservableCollection<MessageItem> Items { get; } = [];

    /// <summary>最多同时显示的条数，超出时移除最旧的。</summary>
    public int MaxItems { get; set; } = 5;

    /// <summary>默认自动关闭时长（秒），0 表示不自动关闭。</summary>
    public double DefaultDuration { get; set; } = 3;

    /// <summary>同一条消息还在屏幕上时不重复堆叠。</summary>
    public bool Deduplicate { get; set; }

    public MessageItem? Show(string message)
        => Show(new MessageOptions { Message = message });

    public MessageItem? Show(MessageOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Message))
            return null;

        var item = new MessageItem(options.Message.Trim(), options.Type)
        {
            ShowClose = options.ShowClose,
            Center = options.Center,
            Duration = options.Duration,
            OnClose = options.OnClose
        };
        item.DismissCommand = new DelegateCommand(() => Close(item));

        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => Insert(item));
            return item;
        }

        Insert(item);
        return item;
    }

    public MessageItem? Info(string message, double duration = 3, bool showClose = false)
        => Show(message, GrowlKind.Info, duration, showClose);

    public MessageItem? Success(string message, double duration = 3, bool showClose = false)
        => Show(message, GrowlKind.Success, duration, showClose);

    public MessageItem? Warning(string message, double duration = 3, bool showClose = false)
        => Show(message, GrowlKind.Warning, duration, showClose);

    public MessageItem? Error(string message, double duration = 3, bool showClose = false)
        => Show(message, GrowlKind.Error, duration, showClose);

    public MessageItem? Show(string message, GrowlKind type, double duration = 3, bool showClose = false)
        => Show(new MessageOptions
        {
            Message = message,
            Type = type,
            Duration = duration,
            ShowClose = showClose
        });

    /// <summary>手动关闭一条消息（Element 里 message 实例的 close()）。</summary>
    public void Close(MessageItem item)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => Close(item));
            return;
        }

        if (Items.Remove(item))
            item.OnClose?.Invoke(item);
    }

    /// <summary>关闭所有消息（Element 的 Message.closeAll()）。</summary>
    public void CloseAll()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(CloseAll);
            return;
        }

        var items = Items.ToList();
        Items.Clear();

        foreach (var item in items)
            item.OnClose?.Invoke(item);
    }

    private void Insert(MessageItem item)
    {
        if (Deduplicate && Items.Any(existing => existing.Text == item.Text && existing.Kind == item.Kind))
            return;

        Items.Add(item);

        while (Items.Count > MaxItems)
        {
            var oldest = Items[0];
            Items.RemoveAt(0);
            oldest.OnClose?.Invoke(oldest);
        }

        if (item.Duration > 0)
            _ = AutoDismissAsync(item);
    }

    private async Task AutoDismissAsync(MessageItem item)
    {
        await Task.Delay(TimeSpan.FromSeconds(item.Duration));

        if (!Items.Contains(item))
            return;

        if (Dispatcher.UIThread.CheckAccess())
        {
            Items.Remove(item);
            item.OnClose?.Invoke(item);
        }
        else
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (Items.Remove(item))
                    item.OnClose?.Invoke(item);
            });
        }
    }
}
