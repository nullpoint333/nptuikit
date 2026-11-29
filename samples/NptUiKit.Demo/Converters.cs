using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Transformation;

namespace NptUiKit.Demo;

/// <summary>
/// 分组展开状态 → 箭头旋转角度。
/// 返回 TransformOperations 而不是 RotateTransform，这样样式里的
/// TransformOperationsTransition 才能插值出"转过去"的动画。
/// </summary>
public sealed class ExpandedToChevronRotation : IValueConverter
{
    public static readonly ExpandedToChevronRotation Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => TransformOperations.Parse(value is true ? "rotate(90deg)" : "rotate(0deg)");

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
