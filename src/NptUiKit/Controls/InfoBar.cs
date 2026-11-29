using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Threading;

namespace Npt.UiKit;

/// <summary>信息条语义：信息 / 成功 / 警告 / 错误。</summary>
public enum InfoBarSeverity
{
    /// <summary>普通提示（强调色）。</summary>
    Info,

    /// <summary>操作成功（Wui.Success）。</summary>
    Success,

    /// <summary>需要注意（Wui.Caution）。</summary>
    Warning,

    /// <summary>错误 / 失败（Wui.Danger）。</summary>
    Error
}

/// <summary>
/// 信息条：左侧状态图标 + 标题 / 正文 + 右侧操作区 + 关闭按钮。
///
/// 外观按 WinUI 3 的 InfoBar 重画，颜色全部取 Themes/WinUI/Tokens.axaml 的 Wui.* 色板：
///
///   · 四态语义色：底色是语义色的 14% 淡染，左侧再加一条 3px 强调条，图标同色；
///   · 结构：图标（简单几何：圆点 i / 对勾 / 三角感叹号 / 圆叉）+ 标题（可选）+ 正文
///     + 右侧操作区（<see cref="Action"/> 内容槽，可选）+ 关闭按钮（<see cref="IsClosable"/>）；
///   · 出现：0.86 → 1 的高度展开 + 淡入，180ms CubicEaseOut；关闭反向播放，播完才隐藏；
///   · <see cref="IsOpen"/> 双向绑定，点关闭按钮就是把 IsOpen 置 false；
///   · 多条堆叠直接放进 StackPanel，不需要额外的宿主控件。
///
///   &lt;InfoBar Severity="Warning" Title="存储空间不足" Message="剩余 120 MB。"&gt;
///     &lt;InfoBar.Action&gt;
///       &lt;Button Classes="wui sm" Content="查看详情" /&gt;
///     &lt;/InfoBar.Action&gt;
///   &lt;/InfoBar&gt;
///
/// 需要把 Themes/WinUI/InfoBar.axaml 加进 Application.Styles。
/// </summary>
public class InfoBar : TemplatedControl
{
    /// <summary>出现 / 收起动画时长（样式层 180ms），留 20ms 余量再真正隐藏。</summary>
    private static readonly TimeSpan CloseAnimationDelay = TimeSpan.FromMilliseconds(200);

    private const string OpenClass = "open";

    public static readonly StyledProperty<InfoBarSeverity> SeverityProperty =
        AvaloniaProperty.Register<InfoBar, InfoBarSeverity>(nameof(Severity));

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<InfoBar, string?>(nameof(Title));

    public static readonly StyledProperty<string?> MessageProperty =
        AvaloniaProperty.Register<InfoBar, string?>(nameof(Message));

    public static readonly StyledProperty<bool> IsClosableProperty =
        AvaloniaProperty.Register<InfoBar, bool>(nameof(IsClosable));

    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<InfoBar, bool>(
            nameof(IsOpen),
            true,
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> ShowIconProperty =
        AvaloniaProperty.Register<InfoBar, bool>(nameof(ShowIcon), true);

    public static readonly StyledProperty<object?> ActionProperty =
        AvaloniaProperty.Register<InfoBar, object?>(nameof(Action));

    private TextBlock? _titleText;
    private TextBlock? _messageText;
    private ContentPresenter? _actionHost;
    private Button? _closeButton;

    /// <summary>关闭动画的版本号：关闭期间又重新打开时加一，旧动画回来就不再隐藏。</summary>
    private int _closeVersion;

    /// <summary>首次挂载时入场动画排在布局之后（先拿到模板的初始值，过渡才有起点）。</summary>
    private bool _revealScheduled;

    static InfoBar()
    {
        SeverityProperty.Changed.AddClassHandler<InfoBar>((bar, _) => bar.UpdateSeverity());
        TitleProperty.Changed.AddClassHandler<InfoBar>((bar, _) => bar.UpdateText());
        MessageProperty.Changed.AddClassHandler<InfoBar>((bar, _) => bar.UpdateText());
        ActionProperty.Changed.AddClassHandler<InfoBar>((bar, _) => bar.UpdateAction());
        IsOpenProperty.Changed.AddClassHandler<InfoBar>((bar, _) => bar.OnIsOpenChanged());
    }

    public InfoBar()
    {
        UpdateSeverity();
        UpdateText();
        UpdateAction();

        // 收起态先不占位；IsOpen=true 时挂到可视树后再展开
        IsVisible = false;
    }

    /// <summary>语义状态，决定图标、强调条和淡染底色。</summary>
    public InfoBarSeverity Severity
    {
        get => GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>标题；为空时不占位（只显示正文）。</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>正文；为空时不占位。</summary>
    public string? Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>是否显示右侧关闭按钮，默认 false。</summary>
    public bool IsClosable
    {
        get => GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    /// <summary>是否展开；支持双向绑定。设为 false 时先播关闭动画，播完才隐藏，默认 true。</summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>是否显示左侧状态图标，默认 true。</summary>
    public bool ShowIcon
    {
        get => GetValue(ShowIconProperty);
        set => SetValue(ShowIconProperty, value);
    }

    /// <summary>右侧操作区内容（通常放一个 sm 尺寸按钮）；为 null 时不占位。</summary>
    public object? Action
    {
        get => GetValue(ActionProperty);
        set => SetValue(ActionProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        DetachParts();
        base.OnApplyTemplate(e);

        _titleText = e.NameScope.Find<TextBlock>("PART_Title");
        _messageText = e.NameScope.Find<TextBlock>("PART_Message");
        _actionHost = e.NameScope.Find<ContentPresenter>("PART_Action");
        _closeButton = e.NameScope.Find<Button>("PART_Close");

        if (_closeButton is not null)
            _closeButton.Click += OnCloseClick;

        UpdateText();
        UpdateAction();

        if (IsOpen)
        {
            IsVisible = true;
            Reveal(defer: true);
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (!IsOpen)
            return;

        IsVisible = true;

        // 直接补 .open，不走 Loaded 延时：挂载时本来就该是可见的，
        // 延时回调在离屏/截图场景下偶尔不执行，会让整条停在 Opacity=0。
        Reveal(defer: false);
    }

    private void OnIsOpenChanged()
    {
        if (IsOpen)
        {
            // 顶掉可能还在播放的关闭动画
            _closeVersion++;
            Reveal(defer: false);
        }
        else
        {
            Close();
        }
    }

    /// <summary>展开：补上 .open，样式层的透明度和缩放过渡负责 180ms 的入场。</summary>
    private void Reveal(bool defer)
    {
        if (!IsOpen)
            return;

        if (!IsVisible)
            IsVisible = true;

        if (Classes.Contains(OpenClass))
            return;

        if (!defer)
        {
            Classes.Add(OpenClass);
            return;
        }

        if (_revealScheduled)
            return;

        _revealScheduled = true;

        // 首次挂载：等模板与初始样式落到可视树上，再切 .open，过渡才有起点
        Dispatcher.UIThread.Post(
            () =>
            {
                _revealScheduled = false;

                if (IsOpen && !Classes.Contains(OpenClass))
                    Classes.Add(OpenClass);
            },
            DispatcherPriority.Loaded);
    }

    /// <summary>收起：摘掉 .open 反向播动画，播完再把控件隐藏，避免"动画没播完就消失"。</summary>
    private void Close()
    {
        Classes.Remove(OpenClass);

        if (!IsVisible)
            return;

        var version = ++_closeVersion;
        _ = HideAfterAnimationAsync(version);
    }

    private async Task HideAfterAnimationAsync(int version)
    {
        await Task.Delay(CloseAnimationDelay).ConfigureAwait(true);

        // 动画期间又打开了：这次关闭作废
        if (version != _closeVersion || IsOpen)
            return;

        IsVisible = false;
    }

    private void OnCloseClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => IsOpen = false;

    private void UpdateSeverity()
    {
        Classes.Set("severity-info", Severity == InfoBarSeverity.Info);
        Classes.Set("severity-success", Severity == InfoBarSeverity.Success);
        Classes.Set("severity-warning", Severity == InfoBarSeverity.Warning);
        Classes.Set("severity-error", Severity == InfoBarSeverity.Error);
    }

    private void UpdateText()
    {
        if (_titleText is not null)
            _titleText.IsVisible = !string.IsNullOrWhiteSpace(Title);

        if (_messageText is not null)
            _messageText.IsVisible = !string.IsNullOrWhiteSpace(Message);
    }

    private void UpdateAction()
    {
        if (_actionHost is not null)
            _actionHost.IsVisible = Action is not null;
    }

    private void DetachParts()
    {
        if (_closeButton is not null)
            _closeButton.Click -= OnCloseClick;

        _titleText = null;
        _messageText = null;
        _actionHost = null;
        _closeButton = null;
    }
}
