using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Npt.UiKit;

/// <summary>
/// 对话框：半透明遮罩 + 居中卡片。
///
/// 设计照 HandyControl 的 Dialog / MessageBox（遮罩层、按钮结果、默认可关闭），外观按 WinUI 3 重画：
///
///   · 打开：遮罩淡入 150ms，卡片 scale 0.96 → 1 并淡入 180ms；
///   · 关闭：反向播放，播完才把 <see cref="IsOpen"/> 对应的视觉树真正隐藏（关闭动画期间仍可见）；
///   · ESC 关闭、点遮罩关闭（<see cref="CloseOnMaskClick"/>），按钮悬停过渡沿用 wui 样式；
///   · 打开后键盘焦点落在 Primary 按钮上，Enter 触发默认按钮；
///   · 目标控件是普通内容控件：放进页面最外层 Grid 的最后一个子元素就会覆盖整页，
///     和 <see cref="GrowlHost"/> 的用法一致。
///
///   &lt;Dialog x:Name="Confirm"
///           Title="删除这个文件？"
///           PrimaryButtonText="删除"
///           SecondaryButtonText="取消"
///           IsOpen="{Binding IsConfirmOpen, Mode=TwoWay}"&gt;
///     &lt;TextBlock Text="删除后无法恢复。" /&gt;
///   &lt;/Dialog&gt;
///
///   Confirm.PrimaryClicked += (_, _) =&gt; Delete();
///   Confirm.IsOpen = true;
///
/// 需要把 Themes/WinUI/Dialog.axaml 加进 Application.Styles（MessageBox 同样依赖它）。
/// </summary>
public class Dialog : ContentControl
{
    /// <summary>关闭动画时长；遮罩 150ms、卡片 180ms，留一点余量再隐藏。</summary>
    private static readonly TimeSpan CloseAnimationDelay = TimeSpan.FromMilliseconds(190);

    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<Dialog, bool>(nameof(IsOpen), defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<Dialog, string?>(nameof(Title));

    public static readonly StyledProperty<string?> PrimaryButtonTextProperty =
        AvaloniaProperty.Register<Dialog, string?>(nameof(PrimaryButtonText), "确定");

    public static readonly StyledProperty<string?> SecondaryButtonTextProperty =
        AvaloniaProperty.Register<Dialog, string?>(nameof(SecondaryButtonText), "取消");

    public static readonly StyledProperty<bool> CloseOnMaskClickProperty =
        AvaloniaProperty.Register<Dialog, bool>(nameof(CloseOnMaskClick), true);

    public static readonly StyledProperty<bool> IsPrimaryDefaultProperty =
        AvaloniaProperty.Register<Dialog, bool>(nameof(IsPrimaryDefault), true);

    public static readonly StyledProperty<ICommand?> PrimaryCommandProperty =
        AvaloniaProperty.Register<Dialog, ICommand?>(nameof(PrimaryCommand));

    public static readonly StyledProperty<ICommand?> SecondaryCommandProperty =
        AvaloniaProperty.Register<Dialog, ICommand?>(nameof(SecondaryCommand));

    private Border? _mask;
    private StackPanel? _footer;
    private TextBlock? _titleText;
    private Button? _primary;
    private Button? _secondary;
    private TopLevel? _topLevel;
    private IInputElement? _previousFocus;

    /// <summary>关闭动画的版本号：重新打开时加一，旧动画回来就不再隐藏。</summary>
    private int _closeVersion;

    private bool _focusScheduled;

    static Dialog()
    {
        IsOpenProperty.Changed.AddClassHandler<Dialog>((dialog, _) => dialog.OnIsOpenChanged());
        TitleProperty.Changed.AddClassHandler<Dialog>((dialog, _) => dialog.UpdateTitle());
        PrimaryButtonTextProperty.Changed.AddClassHandler<Dialog>((dialog, _) => dialog.UpdateButtons());
        SecondaryButtonTextProperty.Changed.AddClassHandler<Dialog>((dialog, _) => dialog.UpdateButtons());
    }

    public Dialog()
    {
        // 默认收起；打开后由 IsOpen 控制显示与动画
        IsVisible = false;
        Focusable = false;

        AddHandler(KeyDownEvent, OnDialogKeyDown, RoutingStrategies.Tunnel);
    }

    /// <summary>Primary 按钮被点击（随后对话框自动关闭）。</summary>
    public event EventHandler? PrimaryClicked;

    /// <summary>Secondary 按钮被点击（随后对话框自动关闭）。</summary>
    public event EventHandler? SecondaryClicked;

    /// <summary>关闭动画结束、视觉树真正隐藏之后触发。ESC / 点遮罩关闭也会触发。</summary>
    public event EventHandler? Closed;

    /// <summary>是否打开；支持双向绑定。设为 false 时先播关闭动画，播完才隐藏。</summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>标题；为空时不占位。</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Primary 按钮文字；为空则隐藏按钮。</summary>
    public string? PrimaryButtonText
    {
        get => GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    /// <summary>Secondary 按钮文字；为空则隐藏按钮。</summary>
    public string? SecondaryButtonText
    {
        get => GetValue(SecondaryButtonTextProperty);
        set => SetValue(SecondaryButtonTextProperty, value);
    }

    /// <summary>点遮罩是否关闭，默认 true。</summary>
    public bool CloseOnMaskClick
    {
        get => GetValue(CloseOnMaskClickProperty);
        set => SetValue(CloseOnMaskClickProperty, value);
    }

    /// <summary>Primary 是否默认按钮：决定初始焦点和 Enter 触发哪个按钮，默认 true。</summary>
    public bool IsPrimaryDefault
    {
        get => GetValue(IsPrimaryDefaultProperty);
        set => SetValue(IsPrimaryDefaultProperty, value);
    }

    /// <summary>Primary 按钮命令（和 PrimaryClicked 可以同时用）。</summary>
    public ICommand? PrimaryCommand
    {
        get => GetValue(PrimaryCommandProperty);
        set => SetValue(PrimaryCommandProperty, value);
    }

    /// <summary>Secondary 按钮命令（和 SecondaryClicked 可以同时用）。</summary>
    public ICommand? SecondaryCommand
    {
        get => GetValue(SecondaryCommandProperty);
        set => SetValue(SecondaryCommandProperty, value);
    }

    /// <summary>模板是否已经套用（MessageBox 用它尽早发现样式没加载）。</summary>
    internal bool IsTemplateReady => _mask is not null && _footer is not null && _primary is not null && _secondary is not null;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        DetachParts();
        base.OnApplyTemplate(e);

        _mask = e.NameScope.Find<Border>("PART_Mask");
        _footer = e.NameScope.Find<StackPanel>("PART_Footer");
        _titleText = e.NameScope.Find<TextBlock>("PART_Title");
        _primary = e.NameScope.Find<Button>("PART_PrimaryButton");
        _secondary = e.NameScope.Find<Button>("PART_SecondaryButton");

        if (_mask is not null)
            _mask.PointerPressed += OnMaskPressed;

        if (_primary is not null)
            _primary.Click += OnPrimaryClick;

        if (_secondary is not null)
            _secondary.Click += OnSecondaryClick;

        UpdateTitle();
        UpdateButtons();

        // 可能在套用模板之前就被打开（MessageBox 会先挂到覆盖层再打开）
        if (IsOpen)
            Reveal();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (IsOpen)
        {
            AttachTopLevel();
            Reveal();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        DetachTopLevel();
        base.OnDetachedFromVisualTree(e);
    }

    private void OnIsOpenChanged()
    {
        if (IsOpen)
            Open();
        else
            Close();
    }

    private void Open()
    {
        // 顶掉可能还在播放的关闭动画
        _closeVersion++;

        // 记录打开前的焦点，关闭后还回去（MessageBox 挂到覆盖层时尤其重要）
        if (!IsVisible)
            _previousFocus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();

        IsVisible = true;
        UpdateButtons();
        AttachTopLevel();
        Reveal();
    }

    private void Reveal()
    {
        if (!IsOpen)
            return;

        // 动画写在样式层（Dialog.axaml）：.open 让遮罩 0 → 1、卡片 0.96 → 1 并淡入
        Classes.Add("open");

        if (_focusScheduled)
            return;

        _focusScheduled = true;
        Dispatcher.UIThread.Post(
            () =>
            {
                _focusScheduled = false;

                if (IsOpen)
                    FocusDefaultButton();
            },
            DispatcherPriority.Loaded);
    }

    private void Close()
    {
        Classes.Remove("open");
        DetachTopLevel();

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
        RestoreFocus();

        Closed?.Invoke(this, EventArgs.Empty);
    }

    private void FocusDefaultButton()
    {
        if (!IsOpen)
            return;

        var target = IsPrimaryDefault || _secondary is not { IsVisible: true } ? _primary : _secondary;

        if (target is { IsVisible: true, IsEffectivelyVisible: true })
            target.Focus();
    }

    private void RestoreFocus()
    {
        if (_previousFocus is InputElement { IsEffectivelyVisible: true } previous)
            previous.Focus();

        _previousFocus = null;
    }

    private void InvokePrimary()
    {
        if (!IsOpen)
            return;

        PrimaryClicked?.Invoke(this, EventArgs.Empty);
        Execute(PrimaryCommand);

        IsOpen = false;
    }

    private void InvokeSecondary()
    {
        if (!IsOpen)
            return;

        SecondaryClicked?.Invoke(this, EventArgs.Empty);
        Execute(SecondaryCommand);

        IsOpen = false;
    }

    private static void Execute(ICommand? command)
    {
        if (command is not null && command.CanExecute(null))
            command.Execute(null);
    }

    private void OnPrimaryClick(object? sender, RoutedEventArgs e) => InvokePrimary();

    private void OnSecondaryClick(object? sender, RoutedEventArgs e) => InvokeSecondary();

    private void OnMaskPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!CloseOnMaskClick || !IsOpen)
            return;

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        IsOpen = false;
        e.Handled = true;
    }

    private void OnDialogKeyDown(object? sender, KeyEventArgs e)
    {
        if (!IsOpen)
            return;

        if (e.Key == Key.Escape)
        {
            IsOpen = false;
            e.Handled = true;
            return;
        }

        // 内容里放输入框时，Enter 应该留给输入框
        if (e.Key == Key.Enter && e.Source is not TextBox)
        {
            if (IsPrimaryDefault || _secondary is not { IsVisible: true })
                InvokePrimary();
            else
                InvokeSecondary();

            e.Handled = true;
        }
    }

    /// <summary>焦点跑到对话框外面时，ESC 仍然能关掉它。</summary>
    private void OnTopLevelKeyDown(object? sender, KeyEventArgs e)
    {
        if (!IsOpen || e.Key != Key.Escape)
            return;

        IsOpen = false;
        e.Handled = true;
    }

    private void AttachTopLevel()
    {
        if (_topLevel is not null)
            return;

        _topLevel = TopLevel.GetTopLevel(this);

        _topLevel?.AddHandler(KeyDownEvent, OnTopLevelKeyDown, RoutingStrategies.Tunnel);
    }

    private void DetachTopLevel()
    {
        _topLevel?.RemoveHandler(KeyDownEvent, OnTopLevelKeyDown);
        _topLevel = null;
    }

    private void UpdateTitle()
    {
        if (_titleText is null)
            return;

        _titleText.IsVisible = !string.IsNullOrWhiteSpace(Title);
    }

    private void UpdateButtons()
    {
        if (_primary is null || _secondary is null || _footer is null)
            return;

        var hasPrimary = !string.IsNullOrWhiteSpace(PrimaryButtonText);
        var hasSecondary = !string.IsNullOrWhiteSpace(SecondaryButtonText);

        _primary.IsVisible = hasPrimary;
        _secondary.IsVisible = hasSecondary;
        _footer.IsVisible = hasPrimary || hasSecondary;
    }

    private void DetachParts()
    {
        if (_mask is not null)
            _mask.PointerPressed -= OnMaskPressed;

        if (_primary is not null)
            _primary.Click -= OnPrimaryClick;

        if (_secondary is not null)
            _secondary.Click -= OnSecondaryClick;

        _mask = null;
        _footer = null;
        _titleText = null;
        _primary = null;
        _secondary = null;
    }
}
