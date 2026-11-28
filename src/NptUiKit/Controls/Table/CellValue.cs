using System.ComponentModel;
using System.Globalization;

namespace Npt.UiKit.Table;

/// <summary>单元格文本与属性值之间的转换（编辑提交时用）。</summary>
public static class CellValue
{
    public static object? ConvertTo(Type type, string text)
    {
        var target = Nullable.GetUnderlyingType(type) ?? type;

        if (target == typeof(string))
            return text;

        if (target == typeof(bool))
            return bool.TryParse(text, out var flag) && flag;

        if (target.IsEnum)
            return Enum.Parse(target, text, ignoreCase: true);

        var converter = TypeDescriptor.GetConverter(target);

        if (converter.CanConvertFrom(typeof(string)))
            return converter.ConvertFromString(null, CultureInfo.CurrentCulture, text);

        return System.Convert.ChangeType(text, target, CultureInfo.CurrentCulture);
    }
}
