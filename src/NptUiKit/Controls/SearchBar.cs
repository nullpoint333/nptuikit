using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Reactive;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Npt.UiKit;

/// <summary>
/// 搜索框：32px 高，左侧放大镜、右侧清除按钮。
///
///   · 有文字且 <see cref="ShowClearButton"/> 为 true 时，清除按钮才淡入（120ms，样式层过渡）；
///   · 聚焦时背景与边框走 TextBox.wui 同一套强调色 + 底部 2px 强调线；
///   · 回车触发 <see cref="Search"/> 事件 / <see cref="SearchCommand"/>，参数是当前文本；
///   · 文本用 <see cref="Text"/> 双向绑定，清除按钮清空后把焦点还给输入框。
///
/// 外观与动效全部在 Themes/WinUI/SearchBar.axaml，控件代码只管行为。
///
///   &lt;SearchBar PlaceholderText="搜索文件…" Text="{Binding Keyword, Mode=TwoWay}" /&gt;
/// </summary>
public class SearchBar : TemplatedControl
{
    /// <summary>输入内容，默认双向绑定。</summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<SearchBar, string?>(
            nameof(Text), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>空内容时显示的占位提示。</summary>
    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        AvaloniaProperty.Register<SearchBar, string?>(nameof(PlaceholderText));

    /// <summary>有文字时是否显示右侧清除按钮。</summary>
    public static readonly StyledProperty<bool> ShowClearButtonProperty =
        AvaloniaProperty.Register<SearchBar, bool>(nameof(ShowClearButton), true);

    /// <summary>回车时执行的命令，参数是当前文本。</summary>
    public static readonly StyledProperty<ICommand?> SearchCommandProperty =
        AvaloniaProperty.Register<SearchBar, ICommand?>(nameof(SearchCommand));

    /// <summary>有文字时给模板挂上的伪类（清除按钮的淡入由它触发）。</summary>
    private const string HasTextPseudoClass = ":has-text";

    /// <summary>内部输入框获得焦点时挂上的伪类（外框强调色由它触发）。</summary>
    private const string InputFocusPseudoClass = ":input-focus";

    private TextBox? _input;
    private Button? _clearButton;

    /// <summary>程序同步文本时置位，避免内部 TextBox 的回写再触发一次外部绑定。</summary>
    private bool _syncing;

    static SearchBar()
    {
        FocusableProperty.OverrideDefaultValue<SearchBar>(false);

        TextProperty.Changed.AddClassHandler<SearchBar>((bar, _) => bar.OnTextPropertyChanged());
        ShowClearButtonProperty.Changed.AddClassHandler<SearchBar>((bar, _) => bar.UpdateClearState());
    }

    public SearchBar()
        => AddHandler(PointerPressedEvent, OnPointerPressed, RoutingStrategies.Bubble, handledEventsToo: true);

    /// <summary>回车搜索（参数是当前文本）。</summary>
    public event EventHandler<string>? Search;

    /// <summary>文本变化；也可以直接双向绑定 <see cref="Text"/>，不必监听事件。</summary>
    public event EventHandler<string>? TextChanged;

    /// <summary>输入内容，默认双向绑定。</summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>空内容时显示的占位提示。</summary>
    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>有文字时是否显示右侧清除按钮。</summary>
    public bool ShowClearButton
    {
        get => GetValue(ShowClearButtonProperty);
        set => SetValue(ShowClearButtonProperty, value);
    }

    /// <summary>回车时执行的命令，参数是当前文本。</summary>
    public ICommand? SearchCommand
    {
        get => GetValue(SearchCommandProperty);
        set => SetValue(SearchCommandProperty, value);
    }

    /// <summary>把焦点交给内部输入框（例如 Ctrl+F 快捷键）。</summary>
    public void FocusInput() => _input?.Focus();

    /// <summary>选中全部文本。</summary>
    public void SelectAll()
    {
        _input?.Focus();
        _input?.SelectAll();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        DetachTemplateParts();
        base.OnApplyTemplate(e);

        _input = e.NameScope.Find<TextBox>("PART_Input");

        if (_input is not null)
        {
            _input.Text = Text ?? string.Empty;
            _input.CaretIndex = _input.Text.Length;
            _input.TextChanged += OnInputTextChanged;
            _input.KeyDown += OnInputKeyDown;
            _input.GotFocus += OnInputFocusChanged;
            _input.LostFocus += OnInputFocusChanged;

            // GotFocus 回调里 IsFocused 有时还没落定（程序化 Focus 尤其明显），
            // 直接盯 IsFocused 的可观察对象，伪类就不会漏亮。
            _input.GetObservable(InputElement.IsFocusedProperty)
                .Subscribe(new AnonymousObserver<bool>(
                    focused => PseudoClasses.Set(InputFocusPseudoClass, focused)));
        }

        _clearButton = e.NameScope.Find<Button>("PART_Clear");

        if (_clearButton is not null)
            _clearButton.Click += OnClearClick;

        UpdateClearState();
        UpdateFocusState();
    }

    /// <summary>把焦点交给内部输入框：点空白处（图标、内边距）也能直接输入。</summary>
    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // 清除按钮自己处理这次点击：这里抢焦点会让 Button 收到 LostFocus → IsPressed 归零，Click 就不发了
        if (_clearButton is { } clear &&
            e.Source is Visual source &&
            (ReferenceEquals(source, clear) || clear.IsVisualAncestorOf(source)))
        {
            return;
        }

        _input?.Focus();
    }

    private void OnInputTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_syncing)
            return;

        _syncing = true;
        Text = _input?.Text ?? string.Empty;
        _syncing = false;
    }

    private void OnInputKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter:
                Submit();
                e.Handled = true;
                break;

            case Key.Escape when !string.IsNullOrEmpty(Text):
                Text = string.Empty;
                e.Handled = true;
                break;
        }
    }

    private void OnInputFocusChanged(object? sender, RoutedEventArgs e) => UpdateFocusState();

    private void OnClearClick(object? sender, RoutedEventArgs e)
    {
        Text = string.Empty;
        _input?.Focus();
    }

    private void Submit()
    {
        var text = Text ?? string.Empty;

        Search?.Invoke(this, text);

        if (SearchCommand is { } command && command.CanExecute(text))
            command.Execute(text);
    }

    private void OnTextPropertyChanged()
    {
        if (_input is { } input && !string.Equals(input.Text, Text, StringComparison.Ordinal))
        {
            _syncing = true;
            input.Text = Text ?? string.Empty;
            input.CaretIndex = input.Text.Length;
            _syncing = false;
        }

        UpdateClearState();
        TextChanged?.Invoke(this, Text ?? string.Empty);
    }

    private void UpdateClearState()
        => PseudoClasses.Set(HasTextPseudoClass, ShowClearButton && !string.IsNullOrEmpty(Text));

    private void UpdateFocusState()
        => PseudoClasses.Set(InputFocusPseudoClass, _input?.IsFocused == true);

    private void DetachTemplateParts()
    {
        if (_input is not null)
        {
            _input.TextChanged -= OnInputTextChanged;
            _input.KeyDown -= OnInputKeyDown;
            _input.GotFocus -= OnInputFocusChanged;
            _input.LostFocus -= OnInputFocusChanged;
        }

        if (_clearButton is not null)
            _clearButton.Click -= OnClearClick;

        _input = null;
        _clearButton = null;
    }
}
