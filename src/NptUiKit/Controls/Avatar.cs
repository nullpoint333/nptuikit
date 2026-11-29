using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Npt.UiKit;

/// <summary>头像形状。</summary>
public enum AvatarShape
{
    /// <summary>圆形。</summary>
    Circle,

    /// <summary>圆角方形（圆角 = Size × 0.22）。</summary>
    Square
}

/// <summary>头像右下角的状态点。</summary>
public enum AvatarStatus
{
    /// <summary>不显示状态点。</summary>
    None,

    /// <summary>在线：<c>Wui.Success</c>。</summary>
    Online,

    /// <summary>离开：<c>Wui.Caution</c>。</summary>
    Away,

    /// <summary>忙碌：<c>Wui.Danger</c>。</summary>
    Busy
}

/// <summary>
/// 头像：有 <see cref="Source"/> 显示图片，没有就用 <see cref="Text"/> 做字母头像。
///
///   · 字母自动取：多个单词取首字母（"Ada Lovelace" → AL），单个英文单词取前两个字母（"Ada" → AD），
///     中日韩等文字取第一个字（"张三" → 张）；
///   · 字母头像的底色由文本哈希从 8 个身份色里挑，同一段文本永远同一种颜色（换主题也不变）；
///   · <see cref="Size"/> 常用 24 / 32 / 40 / 48 / 64，字号与状态点尺寸自适应；
///   · <see cref="Shape"/> 改圆形 / 圆角方形，裁剪用 RectangleGeometry 的圆角半径；
///   · <see cref="Status"/> 在右下角画状态点；
///   · <see cref="AvatarGroup"/> 负责把多个头像叠起来（负间距），不改变头像本身。
///
///   &lt;Avatar Text="张三" Size="40" Status="Online" /&gt;
///   &lt;Avatar Source="{Binding Photo}" Size="48" Shape="Square" /&gt;
/// </summary>
public class Avatar : TemplatedControl
{
    /// <summary>最小直径（px）。</summary>
    public const double MinSize = 20;

    /// <summary>最大直径（px）。</summary>
    public const double MaxSize = 96;

    /// <summary>没有文本也没有图片时的占位文字。</summary>
    private const string Placeholder = "?";

    /// <summary>8 个身份色（深色底 + 白字，深浅主题都够清楚；故意不跟主题走，保证同一个人颜色稳定）。</summary>
    private static readonly ImmutableSolidColorBrush[] IdentityBrushes =
    [
        Brush("#2F5FD0"), // 蓝
        Brush("#6B4FBB"), // 紫
        Brush("#A4262C"), // 红
        Brush("#0E700E"), // 绿
        Brush("#9D5D00"), // 琥珀
        Brush("#038387"), // 青
        Brush("#B146C2"), // 品红
        Brush("#4A5568")  // 石板灰
    ];

    /// <summary>空文本 / 无内容时的灰色底。</summary>
    private static readonly ImmutableSolidColorBrush EmptyBrush = new(Color.Parse("#6B7280"));

    public static readonly StyledProperty<IImage?> SourceProperty =
        AvaloniaProperty.Register<Avatar, IImage?>(nameof(Source));

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<Avatar, string?>(nameof(Text));

    public static readonly StyledProperty<string?> InitialsProperty =
        AvaloniaProperty.Register<Avatar, string?>(nameof(Initials));

    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<Avatar, double>(
            nameof(Size), 40d,
            coerce: static (_, value) => Math.Clamp(value, MinSize, MaxSize));

    public static readonly StyledProperty<AvatarShape> ShapeProperty =
        AvaloniaProperty.Register<Avatar, AvatarShape>(nameof(Shape));

    public static readonly StyledProperty<AvatarStatus> StatusProperty =
        AvaloniaProperty.Register<Avatar, AvatarStatus>(nameof(Status));

    private double _statusSize = 12d;

    public static readonly DirectProperty<Avatar, double> StatusSizeProperty =
        AvaloniaProperty.RegisterDirect<Avatar, double>(nameof(StatusSize), avatar => avatar.StatusSize);

    private Border? _root;
    private TextBlock? _initialsText;

    static Avatar()
    {
        AffectsMeasure<Avatar>(SizeProperty);

        SourceProperty.Changed.AddClassHandler<Avatar>((avatar, _) => avatar.UpdateVisuals());
        TextProperty.Changed.AddClassHandler<Avatar>((avatar, _) => avatar.UpdateVisuals());
        InitialsProperty.Changed.AddClassHandler<Avatar>((avatar, _) => avatar.UpdateVisuals());
        SizeProperty.Changed.AddClassHandler<Avatar>((avatar, _) => avatar.UpdateMetrics());
        ShapeProperty.Changed.AddClassHandler<Avatar>((avatar, _) => avatar.UpdateMetrics());
        StatusProperty.Changed.AddClassHandler<Avatar>((avatar, _) => avatar.UpdateStatus());
    }

    public Avatar()
    {
        UpdateStatus();
        UpdateMetrics();
    }

    /// <summary>头像图片；为 null 时显示字母头像。</summary>
    public IImage? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>字母头像的来源文本。</summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>显式指定字母头像文字（比如 "+3"），为 null 时从 <see cref="Text"/> 自动计算。</summary>
    public string? Initials
    {
        get => GetValue(InitialsProperty);
        set => SetValue(InitialsProperty, value);
    }

    /// <summary>直径（px），限制在 20–96，默认 40。</summary>
    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>圆形或圆角方形。</summary>
    public AvatarShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>右下角状态点。</summary>
    public AvatarStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>状态点直径（px），由 <see cref="Size"/> 自适应：Size × 0.3，夹在 7–18。</summary>
    public double StatusSize => _statusSize;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _root = e.NameScope.Find<Border>("PART_Root");
        _initialsText = e.NameScope.Find<TextBlock>("PART_Initials");

        UpdateVisuals();
        UpdateMetrics();
    }

    /// <summary>按 <see cref="Size"/> 与 <see cref="Shape"/> 更新圆角、字号、状态点与裁剪。</summary>
    private void UpdateMetrics()
    {
        var size = Size;

        var radius = Shape == AvatarShape.Circle ? size / 2d : size * 0.22d;
        SetCurrentValue(CornerRadiusProperty, new CornerRadius(radius));
        SetCurrentValue(FontSizeProperty, Math.Clamp(size * 0.4d, 10d, 24d));

        var statusSize = Math.Clamp(size * 0.3d, 7d, 18d);
        SetAndRaise(StatusSizeProperty, ref _statusSize, statusSize);

        UpdateClip();
    }

    /// <summary>圆角裁剪：Border 的 Clip 用带半径的 RectangleGeometry，图片不会露出方角。</summary>
    private void UpdateClip()
    {
        if (_root is null)
            return;

        var radius = Shape == AvatarShape.Circle ? Size / 2d : Size * 0.22d;
        _root.Clip = new RectangleGeometry(new Rect(0, 0, Size, Size), radius, radius);
    }

    private void UpdateVisuals()
    {
        var text = Text?.Trim() ?? string.Empty;
        var explicitInitials = Initials?.Trim();

        string initials;
        ImmutableSolidColorBrush background;

        if (!string.IsNullOrEmpty(explicitInitials))
        {
            initials = explicitInitials;
            background = HashBrush(text.Length > 0 ? text : initials);
        }
        else if (text.Length == 0)
        {
            initials = Placeholder;
            background = EmptyBrush;
        }
        else
        {
            initials = ComputeInitials(text);
            background = HashBrush(text);
        }

        if (_initialsText is not null)
            _initialsText.Text = initials;

        SetCurrentValue(BackgroundProperty, background);
        PseudoClasses.Set(":has-image", Source is not null);
    }

    private void UpdateStatus()
    {
        PseudoClasses.Set(":has-status", Status != AvatarStatus.None);
        PseudoClasses.Set(":status-online", Status == AvatarStatus.Online);
        PseudoClasses.Set(":status-away", Status == AvatarStatus.Away);
        PseudoClasses.Set(":status-busy", Status == AvatarStatus.Busy);
    }

    /// <summary>
    /// 取首字 / 两个字母：
    /// 多个单词取前两个单词的首字母；单个英文单词取前两个字母；其他文字（中日韩）取第一个字。
    /// </summary>
    private static string ComputeInitials(string text)
    {
        var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length >= 2)
            return (FirstTextElement(parts[0]) + FirstTextElement(parts[1])).ToUpperInvariant();

        if (text.Length >= 2 && text.All(char.IsAsciiLetter))
            return text[..2].ToUpperInvariant();

        return FirstTextElement(text).ToUpperInvariant();
    }

    /// <summary>取第一个文本元素（代理对、组合字符不会被切成半个）。</summary>
    private static string FirstTextElement(string text)
    {
        var enumerator = StringInfo.GetTextElementEnumerator(text);
        return enumerator.MoveNext() ? (string)enumerator.Current : string.Empty;
    }

    /// <summary>FNV-1a 哈希：不用 string.GetHashCode（它在每个进程里随机化，颜色会变）。</summary>
    private static ImmutableSolidColorBrush HashBrush(string text)
    {
        uint hash = 2166136261;

        foreach (var c in text.Trim().ToLowerInvariant())
        {
            hash ^= c;
            hash *= 16777619;
        }

        return IdentityBrushes[(int)(hash & 0x7FFFFFFF) % IdentityBrushes.Length];
    }

    private static ImmutableSolidColorBrush Brush(string color) => new(Color.Parse(color));
}

/// <summary>
/// 头像组：把孩子按 <see cref="Overlap"/> 叠着排（水平、负间距），只做布局、不改变头像本身。
/// 后面加的头像画在上层，所以 "+N" 计数头像放在最后即可完整显示。
///
///   &lt;AvatarGroup Overlap="12"&gt;
///     &lt;Avatar Text="张三" /&gt;
///     &lt;Avatar Text="+3" /&gt;
///   &lt;/AvatarGroup&gt;
/// </summary>
public class AvatarGroup : Panel
{
    public static readonly StyledProperty<double> OverlapProperty =
        AvaloniaProperty.Register<AvatarGroup, double>(nameof(Overlap), 10d);

    static AvatarGroup()
    {
        AffectsMeasure<AvatarGroup>(OverlapProperty);
    }

    /// <summary>相邻头像的重叠像素，默认 10。</summary>
    public double Overlap
    {
        get => GetValue(OverlapProperty);
        set => SetValue(OverlapProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        double width = 0d;
        double height = 0d;
        var first = true;

        foreach (var child in Children)
        {
            child.Measure(availableSize);

            var size = child.DesiredSize;
            width = first ? size.Width : width + Math.Max(0d, size.Width - Overlap);
            height = Math.Max(height, size.Height);
            first = false;
        }

        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double x = 0d;
        var first = true;

        foreach (var child in Children)
        {
            var size = child.DesiredSize;
            var y = finalSize.Height > size.Height ? (finalSize.Height - size.Height) / 2d : 0d;

            child.Arrange(new Rect(x, y, size.Width, size.Height));

            x += first ? size.Width : Math.Max(0d, size.Width - Overlap);
            first = false;
        }

        return finalSize;
    }
}
