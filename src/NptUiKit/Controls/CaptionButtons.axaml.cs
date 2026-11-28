using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Npt.UiKit;

/// <summary>
/// 自定义标题栏右侧按钮：主题切换（可选）、最小化、最大化/还原、关闭。
/// 默认直接操作所在 Window；把 <see cref="AutoWindowActions"/> 设为 false 时只触发事件。
/// </summary>
public partial class CaptionButtons : UserControl
{
    private const string MaximizeGeometry = "M2,2 H8 V8 H2 Z";
    private const string RestoreGeometry = "M2.5,4 H6 V7.5 H2.5 Z M4,2.5 H7.5 V6 H4 Z";

    public static readonly StyledProperty<ICommand?> ThemeCommandProperty =
        AvaloniaProperty.Register<CaptionButtons, ICommand?>(nameof(ThemeCommand));

    public static readonly StyledProperty<bool> IsDarkThemeProperty =
        AvaloniaProperty.Register<CaptionButtons, bool>(nameof(IsDarkTheme));

    public static readonly StyledProperty<bool> IsThemeButtonVisibleProperty =
        AvaloniaProperty.Register<CaptionButtons, bool>(nameof(IsThemeButtonVisible), true);

    public static readonly StyledProperty<string?> ThemeTooltipProperty =
        AvaloniaProperty.Register<CaptionButtons, string?>(nameof(ThemeTooltip), "切换主题");

    public static readonly StyledProperty<bool> AutoWindowActionsProperty =
        AvaloniaProperty.Register<CaptionButtons, bool>(nameof(AutoWindowActions), true);

    public static readonly StyledProperty<double> ButtonWidthProperty =
        AvaloniaProperty.Register<CaptionButtons, double>(nameof(ButtonWidth), 44d);

    public static readonly StyledProperty<double> ButtonHeightProperty =
        AvaloniaProperty.Register<CaptionButtons, double>(nameof(ButtonHeight), 46d);

    public static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<CaptionButtons, double>(nameof(IconSize), 14d);

    private Window? _window;

    public CaptionButtons()
    {
        InitializeComponent();

        ApplyMetrics();
        ApplyThemeGlyph();
        ApplyThemeButtonVisibility();
        ApplyThemeTooltip();
    }

    /// <summary>主题切换按钮执行的命令；为 null 时只触发 <see cref="ThemeToggleRequested"/>。</summary>
    public ICommand? ThemeCommand
    {
        get => GetValue(ThemeCommandProperty);
        set => SetValue(ThemeCommandProperty, value);
    }

    /// <summary>当前是否深色主题，只影响太阳/月亮图标。</summary>
    public bool IsDarkTheme
    {
        get => GetValue(IsDarkThemeProperty);
        set => SetValue(IsDarkThemeProperty, value);
    }

    public bool IsThemeButtonVisible
    {
        get => GetValue(IsThemeButtonVisibleProperty);
        set => SetValue(IsThemeButtonVisibleProperty, value);
    }

    public string? ThemeTooltip
    {
        get => GetValue(ThemeTooltipProperty);
        set => SetValue(ThemeTooltipProperty, value);
    }

    /// <summary>是否自动执行最小化 / 最大化 / 关闭（默认 true）。</summary>
    public bool AutoWindowActions
    {
        get => GetValue(AutoWindowActionsProperty);
        set => SetValue(AutoWindowActionsProperty, value);
    }

    public double ButtonWidth
    {
        get => GetValue(ButtonWidthProperty);
        set => SetValue(ButtonWidthProperty, value);
    }

    public double ButtonHeight
    {
        get => GetValue(ButtonHeightProperty);
        set => SetValue(ButtonHeightProperty, value);
    }

    public double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    public event EventHandler? MinimizeRequested;
    public event EventHandler? MaximizeRequested;
    public event EventHandler? CloseRequested;
    public event EventHandler? ThemeToggleRequested;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _window = TopLevel.GetTopLevel(this) as Window;

        if (_window is not null)
        {
            _window.PropertyChanged += OnWindowPropertyChanged;
            UpdateMaximizeGlyph();
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_window is not null)
            _window.PropertyChanged -= OnWindowPropertyChanged;

        _window = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ButtonWidthProperty ||
            change.Property == ButtonHeightProperty ||
            change.Property == IconSizeProperty)
        {
            ApplyMetrics();
        }
        else if (change.Property == IsDarkThemeProperty)
        {
            ApplyThemeGlyph();
        }
        else if (change.Property == IsThemeButtonVisibleProperty)
        {
            ApplyThemeButtonVisibility();
        }
        else if (change.Property == ThemeTooltipProperty)
        {
            ApplyThemeTooltip();
        }
    }

    private void OnThemeClick(object? sender, RoutedEventArgs e)
    {
        ThemeToggleRequested?.Invoke(this, EventArgs.Empty);

        if (ThemeCommand?.CanExecute(null) == true)
            ThemeCommand.Execute(null);
    }

    private void OnMinimizeClick(object? sender, RoutedEventArgs e)
    {
        MinimizeRequested?.Invoke(this, EventArgs.Empty);

        if (AutoWindowActions)
            GetWindow()?.SetCurrentValue(Window.WindowStateProperty, WindowState.Minimized);
    }

    private void OnMaximizeClick(object? sender, RoutedEventArgs e)
    {
        MaximizeRequested?.Invoke(this, EventArgs.Empty);

        if (!AutoWindowActions)
            return;

        var window = GetWindow();

        if (window is null)
            return;

        window.WindowState = window.WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        CloseRequested?.Invoke(this, EventArgs.Empty);

        if (AutoWindowActions)
            GetWindow()?.Close();
    }

    private Window? GetWindow() => _window ??= TopLevel.GetTopLevel(this) as Window;

    private void OnWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Window.WindowStateProperty)
            UpdateMaximizeGlyph();
    }

    private void UpdateMaximizeGlyph()
    {
        if (MaximizeGlyph is null)
            return;

        var maximized = GetWindow()?.WindowState == WindowState.Maximized;
        MaximizeGlyph.Data = Geometry.Parse(maximized ? RestoreGeometry : MaximizeGeometry);
    }

    private void ApplyThemeGlyph()
    {
        if (SunGlyph is null || MoonGlyph is null)
            return;

        SunGlyph.IsVisible = IsDarkTheme;
        MoonGlyph.IsVisible = !IsDarkTheme;
    }

    private void ApplyThemeButtonVisibility()
    {
        if (ThemeButton is not null)
            ThemeButton.IsVisible = IsThemeButtonVisible;
    }

    private void ApplyThemeTooltip()
    {
        if (ThemeButton is not null)
            ToolTip.SetTip(ThemeButton, ThemeTooltip);
    }

    private void ApplyMetrics()
    {
        var width = ButtonWidth;
        var height = ButtonHeight;
        var icon = IconSize;

        foreach (var button in new[] { ThemeButton, MinimizeButton, MaximizeButton, CloseButton })
        {
            if (button is null)
                continue;

            button.Width = width;
            button.Height = height;
        }

        foreach (var viewbox in new[] { ThemeIcon, MinimizeIcon, MaximizeIcon, CloseIcon })
        {
            if (viewbox is null)
                continue;

            viewbox.Width = icon;
            viewbox.Height = icon;
        }
    }
}
