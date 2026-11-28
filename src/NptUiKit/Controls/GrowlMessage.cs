using System.Windows.Input;

namespace Npt.UiKit;

/// <summary>
/// 一条 Growl 浮窗提示。通常不用自己 new：调用 <see cref="GrowlService.Show(string, GrowlKind)"/>。
/// </summary>
public sealed class GrowlMessage
{
    public GrowlMessage(string message, GrowlKind kind = GrowlKind.Info)
    {
        Message = message;
        Kind = kind;
        CreatedAt = DateTime.Now;
    }

    public string Message { get; }

    public GrowlKind Kind { get; }

    public DateTime CreatedAt { get; }

    /// <summary>右上角关闭按钮的命令，由 <see cref="GrowlService"/> 注入。</summary>
    public ICommand? DismissCommand { get; set; }

    public bool IsWarning => Kind is GrowlKind.Warning or GrowlKind.Error;

    public bool IsError => Kind == GrowlKind.Error;

    public bool IsSuccess => Kind == GrowlKind.Success;
}
