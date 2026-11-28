using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;

namespace Npt.UiKit;

/// <summary>剪贴板助手：失败时静默忽略（剪贴板被占用不应该影响界面）。</summary>
public static class ClipboardHelper
{
    public static async Task CopyTextAsync(Visual? owner, string? text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        try
        {
            var clipboard = TopLevel.GetTopLevel(owner)?.Clipboard;

            if (clipboard is not null)
                await clipboard.SetTextAsync(text);
        }
        catch
        {
            // 剪贴板暂时不可用，忽略。
        }
    }
}
