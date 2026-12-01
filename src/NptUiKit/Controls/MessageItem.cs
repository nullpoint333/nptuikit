using System.Windows.Input;

namespace Npt.UiKit;

/// <summary>
/// 一条 Message 全局消息提示（顶部居中）。通常不用自己 new：
/// 调用 <see cref="MessageService.Show(string)"/> 或 <see cref="MessageService.Success(string)"/> 等方法。
/// </summary>
public sealed class MessageItem
{
    public MessageItem(string text, GrowlKind kind = GrowlKind.Info)
    {
        Text = text;
        Kind = kind;
        CreatedAt = DateTime.Now;
    }

    public string Text { get; }

    public GrowlKind Kind { get; }

    public DateTime CreatedAt { get; }

    /// <summary>是否显示右上角关闭按钮（Element 的 showClose）。</summary>
    public bool ShowClose { get; init; }

    /// <summary>文字是否居中（Element 的 center）。</summary>
    public bool Center { get; init; }

    /// <summary>自动关闭时长（秒）；0 表示不自动关闭。</summary>
    public double Duration { get; init; } = 3;

    /// <summary>关闭时回调（手动关闭或自动消失都会触发）。</summary>
    public Action<MessageItem>? OnClose { get; init; }

    /// <summary>关闭按钮的命令，由 <see cref="MessageService"/> 注入。</summary>
    public ICommand? DismissCommand { get; internal set; }

    public bool IsSuccess => Kind == GrowlKind.Success;

    public bool IsWarning => Kind == GrowlKind.Warning;

    public bool IsError => Kind == GrowlKind.Error;

    /// <summary>图标字形：info → i、success → ✓、warning → !、error → ✕。</summary>
    public string Glyph => Kind switch
    {
        GrowlKind.Success => "✓",
        GrowlKind.Warning => "!",
        GrowlKind.Error => "✕",
        _ => "i"
    };
}

/// <summary>
/// <see cref="MessageService.Show(MessageOptions)"/> 的选项，对应 Element UI Message 的
/// <c>message / type / duration / showClose / center / onClose</c>。
/// </summary>
public sealed class MessageOptions
{
    public required string Message { get; init; }

    public GrowlKind Type { get; init; } = GrowlKind.Info;

    /// <summary>自动关闭秒数，0 = 不自动关闭（Element 的 duration，单位与 Element 不同：这里是秒）。</summary>
    public double Duration { get; init; } = 3;

    public bool ShowClose { get; init; }

    public bool Center { get; init; }

    public Action<MessageItem>? OnClose { get; init; }
}
