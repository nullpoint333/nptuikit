using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Npt.UiKit;

/// <summary>
/// 空状态：一块居中的占位区域，大号几何图标 + 标题 + 说明 + 操作按钮槽。
///
///   · 图标用 <see cref="Icon"/> 换成自己的 <see cref="Geometry"/>，默认是内置的文件夹描边；
///   · 说明或操作槽为空时自动收起，不会留下多余间距；
///   · <see cref="Compact"/> 走 :compact 伪类，尺寸全部由主题层（Empty.axaml）覆盖成一半，
///     控件代码里不写任何尺寸常量。
///
///   &lt;Empty Title="还没有反馈" Description="说说你的想法"&gt;
///     &lt;Empty.Action&gt;&lt;Button Classes="wui accent" Content="写一条" /&gt;&lt;/Empty.Action&gt;
///   &lt;/Empty&gt;
/// </summary>
public class Empty : TemplatedControl
{
    /// <summary>默认图标：文件夹描边（96×96 viewBox，只描边不填充）。</summary>
    private static readonly Geometry DefaultIcon = StreamGeometry.Parse(
        "M16,32 Q16,24 24,24 L38,24 L46,32 L72,32 Q80,32 80,40 L80,72 Q80,80 72,80 L24,80 Q16,80 16,72 Z " +
        "M30,52 L66,52");

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<Empty, string?>(nameof(Title), "暂无内容");

    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<Empty, string?>(nameof(Description), "这里还没有内容。");

    public static readonly StyledProperty<Geometry?> IconProperty =
        AvaloniaProperty.Register<Empty, Geometry?>(nameof(Icon), DefaultIcon);

    public static readonly StyledProperty<object?> ActionProperty =
        AvaloniaProperty.Register<Empty, object?>(nameof(Action));

    public static readonly StyledProperty<bool> CompactProperty =
        AvaloniaProperty.Register<Empty, bool>(nameof(Compact));

    /// <summary>说明是否非空：模板用它控制说明文字显隐（空字符串时整行收起）。</summary>
    public static readonly DirectProperty<Empty, bool> HasDescriptionProperty =
        AvaloniaProperty.RegisterDirect<Empty, bool>(nameof(HasDescription), empty => empty.HasDescription);

    /// <summary>操作槽是否有内容：为空时收起 ContentPresenter，不占间距。</summary>
    public static readonly DirectProperty<Empty, bool> HasActionProperty =
        AvaloniaProperty.RegisterDirect<Empty, bool>(nameof(HasAction), empty => empty.HasAction);

    private bool _hasDescription = true;
    private bool _hasAction;

    static Empty()
    {
        DescriptionProperty.Changed.AddClassHandler<Empty>((empty, _) => empty.UpdateHasDescription());
        ActionProperty.Changed.AddClassHandler<Empty>((empty, _) => empty.UpdateHasAction());
        CompactProperty.Changed.AddClassHandler<Empty>((empty, _) => empty.UpdateCompactClass());
    }

    /// <summary>标题，默认「暂无内容」。</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>说明文字，默认「这里还没有内容。」；设为空字符串时整行隐藏。</summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>大号几何图标，默认是内置的文件夹描边；可换成任意 <see cref="Geometry"/>。</summary>
    public Geometry? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>操作按钮槽：任意控件（按钮、链接、一行操作都行），为空时收起。</summary>
    public object? Action
    {
        get => GetValue(ActionProperty);
        set => SetValue(ActionProperty, value);
    }

    /// <summary>紧凑模式：图标、文字、间距、内边距全部减半。</summary>
    public bool Compact
    {
        get => GetValue(CompactProperty);
        set => SetValue(CompactProperty, value);
    }

    /// <summary>说明是否非空（只读，供模板绑定显隐）。</summary>
    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    /// <summary>操作槽是否有内容（只读，供模板绑定显隐）。</summary>
    public bool HasAction => Action is not null;

    private void UpdateHasDescription()
    {
        var value = HasDescription;

        if (value == _hasDescription)
            return;

        RaisePropertyChanged(HasDescriptionProperty, _hasDescription, value);
        _hasDescription = value;
    }

    private void UpdateHasAction()
    {
        var value = HasAction;

        if (value == _hasAction)
            return;

        RaisePropertyChanged(HasActionProperty, _hasAction, value);
        _hasAction = value;
    }

    private void UpdateCompactClass() => PseudoClasses.Set(":compact", Compact);
}
