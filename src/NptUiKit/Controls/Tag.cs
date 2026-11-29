using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Npt.UiKit;

/// <summary>标签的语义色调。默认是中性灰，其余四种分别对应强调、成功、警告、危险。</summary>
public enum TagTone
{
    /// <summary>中性：ControlFill 观感 + 次要文字。</summary>
    Default,

    /// <summary>强调：<c>Wui.Accent</c> + 柔和强调底色。</summary>
    Accent,

    /// <summary>成功：<c>Wui.Success</c> + 柔和成功底色。</summary>
    Success,

    /// <summary>警告：<c>Wui.Caution</c> + 柔和警告底色。</summary>
    Warning,

    /// <summary>危险：<c>Wui.Danger</c> + 柔和危险底色。</summary>
    Danger
}

/// <summary>
/// 小圆角胶囊标签：状态、分类、筛选都能用。
///
///   · 22px 高、字号 12、左右内边距 8、圆角 11（胶囊）；
///   · 五种色调的底色是语义色的低不透明度柔光层，深浅主题共用一套（不用各配一种“浅底色”）；
///   · <see cref="IsClosable"/> 时右侧出现 ×，关闭时淡出 + 缩小 120ms，播完再从父容器移除并触发 <see cref="Closed"/>；
///   · <see cref="IsSelectable"/> 时点击（或 Space / Enter）切换 <see cref="IsSelected"/>，选中态支持双向绑定。
///
///   &lt;Tag Text="已同步" Tone="Success" /&gt;
///   &lt;Tag Text="Avalonia" IsClosable="True" Closed="OnTagClosed" /&gt;
///   &lt;Tag Text="未读" IsSelectable="True" IsSelected="{Binding OnlyUnread, Mode=TwoWay}" /&gt;
/// </summary>
public class Tag : TemplatedControl
{
    /// <summary>关闭动画时长：120ms 淡出缩小 + 20ms 余量，播完再摘掉。</summary>
    private static readonly TimeSpan CloseAnimationDelay = TimeSpan.FromMilliseconds(140);

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<Tag, string?>(nameof(Text));

    public static readonly StyledProperty<TagTone> ToneProperty =
        AvaloniaProperty.Register<Tag, TagTone>(nameof(Tone));

    public static readonly StyledProperty<bool> IsClosableProperty =
        AvaloniaProperty.Register<Tag, bool>(nameof(IsClosable));

    public static readonly StyledProperty<bool> IsSelectableProperty =
        AvaloniaProperty.Register<Tag, bool>(nameof(IsSelectable));

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<Tag, bool>(nameof(IsSelected), defaultBindingMode: BindingMode.TwoWay);

    private bool _isClosed;

    public static readonly DirectProperty<Tag, bool> IsClosedProperty =
        AvaloniaProperty.RegisterDirect<Tag, bool>(nameof(IsClosed), tag => tag.IsClosed);

    private Button? _closeButton;
    private bool _closing;

    static Tag()
    {
        ToneProperty.Changed.AddClassHandler<Tag>((tag, _) => tag.UpdateTone());
        IsClosableProperty.Changed.AddClassHandler<Tag>((tag, _) => tag.UpdateState());
        IsSelectableProperty.Changed.AddClassHandler<Tag>((tag, _) => tag.UpdateState());
        IsSelectedProperty.Changed.AddClassHandler<Tag>((tag, _) => tag.UpdateState());
    }

    public Tag()
    {
        UpdateTone();
        UpdateState();
    }

    /// <summary>关闭动画结束、控件已从父容器移除时触发。</summary>
    public event EventHandler? Closed;

    /// <summary>标签文字。</summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>语义色调，默认中性灰。</summary>
    public TagTone Tone
    {
        get => GetValue(ToneProperty);
        set => SetValue(ToneProperty, value);
    }

    /// <summary>是否显示右侧 × 关闭按钮。</summary>
    public bool IsClosable
    {
        get => GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, value);
    }

    /// <summary>是否可点击切换选中态。</summary>
    public bool IsSelectable
    {
        get => GetValue(IsSelectableProperty);
        set => SetValue(IsSelectableProperty, value);
    }

    /// <summary>选中态，支持双向绑定。</summary>
    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>关闭动画结束后为 true（只读）。</summary>
    public bool IsClosed
    {
        get => _isClosed;
        private set => SetAndRaise(IsClosedProperty, ref _isClosed, value);
    }

    /// <summary>播放关闭动画并把标签从父容器里移除；重复调用只生效一次。</summary>
    public void Close()
    {
        if (_isClosed || _closing)
            return;

        _closing = true;
        IsHitTestVisible = false;
        Focusable = false;
        PseudoClasses.Set(":closing", true);

        _ = FinishCloseAsync();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_closeButton is not null)
            _closeButton.Click -= OnCloseClick;

        base.OnApplyTemplate(e);

        _closeButton = e.NameScope.Find<Button>("PART_Close");

        if (_closeButton is not null)
            _closeButton.Click += OnCloseClick;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        // 点 × 时把焦点留给按钮，避免父级抢焦点导致点击处理被打断
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && !IsCloseButtonSource(e.Source))
            Focus();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (e.InitialPressMouseButton != MouseButton.Left || IsCloseButtonSource(e.Source))
            return;

        if (IsSelectable && !_closing)
            IsSelected = !IsSelected;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Handled)
            return;

        switch (e.Key)
        {
            case Key.Space:
            case Key.Enter:
                if (!IsSelectable)
                    return;

                IsSelected = !IsSelected;
                e.Handled = true;
                break;

            case Key.Delete:
            case Key.Back:
                if (!IsClosable)
                    return;

                Close();
                e.Handled = true;
                break;
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();

    /// <summary>动画结束后真正摘掉：Panel 移除子元素；内容控件清空 Content；其余情况至少隐藏。</summary>
    private async Task FinishCloseAsync()
    {
        try
        {
            await Task.Delay(CloseAnimationDelay);
        }
        finally
        {
            RemoveFromParent();
            IsClosed = true;
            Closed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void RemoveFromParent()
    {
        switch (Parent)
        {
            case Panel panel:
                panel.Children.Remove(this);
                break;

            case ContentControl content when ReferenceEquals(content.Content, this):
                content.Content = null;
                break;

            default:
                IsVisible = false;
                break;
        }
    }

    private bool IsCloseButtonSource(object? source)
    {
        if (_closeButton is not { } button || source is not Visual visual)
            return false;

        return ReferenceEquals(visual, button) || button.IsVisualAncestorOf(visual);
    }

    private void UpdateTone()
    {
        PseudoClasses.Set(":neutral", Tone == TagTone.Default);
        PseudoClasses.Set(":accent", Tone == TagTone.Accent);
        PseudoClasses.Set(":success", Tone == TagTone.Success);
        PseudoClasses.Set(":warning", Tone == TagTone.Warning);
        PseudoClasses.Set(":danger", Tone == TagTone.Danger);
    }

    private void UpdateState()
    {
        PseudoClasses.Set(":closable", IsClosable);
        PseudoClasses.Set(":selectable", IsSelectable);
        PseudoClasses.Set(":selected", IsSelected);

        // 只有能交互的标签才进 Tab 序列，纯展示标签不抢键盘焦点
        Focusable = IsSelectable || IsClosable;
    }
}
