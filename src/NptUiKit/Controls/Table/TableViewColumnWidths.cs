using System.Globalization;
using Avalonia;
using Avalonia.Controls;

namespace Npt.UiKit.Table;

/// <summary>
/// 列宽快照：把 <see cref="TableView"/> 各列的宽度序列化成一个短字符串，方便宿主自己持久化
/// （写 settings.json、用户配置目录，或者只在会话内保留）。
///
///   var saved = table.CaptureColumnWidths();   // "180,*,120,2*"
///   table.RestoreColumnWidths(saved);
///
/// 格式与 XAML 里的列宽写法一致：像素写数字，星号列写成 <c>*</c> 或 <c>2*</c>。
/// 列数对不上时按较小的一边逐列恢复，不会抛异常。
/// </summary>
public static class TableViewColumnWidths
{
    /// <summary>把当前列宽序列化，例如 <c>"180,*,120"</c>。</summary>
    public static string CaptureColumnWidths(this TableView table)
    {
        ArgumentNullException.ThrowIfNull(table);

        var parts = new List<string>(table.Columns.Count);

        foreach (var column in table.Columns)
        {
            var width = column.Width;

            if (width.IsStar)
                parts.Add(width.Value == 1 ? "*" : width.Value.ToString("0.##", CultureInfo.InvariantCulture) + "*");
            else if (width.IsAbsolute)
                parts.Add(width.Value.ToString("0.##", CultureInfo.InvariantCulture));
            else
                parts.Add("Auto");
        }

        return string.Join(",", parts);
    }

    /// <summary>
    /// 按 <see cref="CaptureColumnWidths"/> 产出的字符串恢复列宽。
    /// 传入空值或无法解析的段落会被忽略，保留该列原来的宽度。
    /// </summary>
    public static void RestoreColumnWidths(this TableView table, string? spec)
    {
        ArgumentNullException.ThrowIfNull(table);

        if (string.IsNullOrWhiteSpace(spec))
            return;

        var parts = spec.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var count = Math.Min(parts.Length, table.Columns.Count);

        for (var i = 0; i < count; i++)
        {
            if (TryParse(parts[i], out var width))
                table.Columns[i].Width = width;
        }
    }

    private static bool TryParse(string text, out GridLength width)
    {
        width = default;

        if (text.Equals("Auto", StringComparison.OrdinalIgnoreCase))
        {
            width = GridLength.Auto;
            return true;
        }

        if (text.EndsWith('*'))
        {
            var starText = text[..^1];
            var starValue = 1d;

            if (starText.Length > 0 &&
                !double.TryParse(starText, NumberStyles.Float, CultureInfo.InvariantCulture, out starValue))
                return false;

            width = new GridLength(Math.Max(0, starValue), GridUnitType.Star);
            return true;
        }

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var pixels))
            return false;

        width = new GridLength(Math.Max(0, pixels), GridUnitType.Pixel);
        return true;
    }
}
