using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Npt.UiKit;

/// <summary>
/// 取色器：WinUI 3 观感的一块颜色面板。
///
///   · 顶部：48×48 圆角色块预览 + 十六进制输入框（等宽字体，输入合法的 #RRGGBB 立即生效，
///     非法输入不打断、不写值）；色块切换有 120ms 的 BrushTransition；
///   · 中间：H / S / V 三条滑条，轨道底色分别是对应色带——H 是固定彩虹，S 是灰 → 当前色，
///     V 是黑 → 当前色，S / V 两条随色相变化重画；
///   · 底部：20 个预设色板（4 个取 Wui.Accent / Success / Caution / Danger，另外 16 个常用色），
///     点击即选中，选中态是外圈 2px 描边环；
///   · <see cref="IsAlphaEnabled"/> 打开后多一条 A 滑条，十六进制也接受 #AARRGGBB。
///
///   颜色以 HSV 内部保存：拖到 V=0（纯黑）时色相 / 饱和度不会丢失，拉回来还是原来的颜色。
///   所有界面配色都取 Themes/WinUI/Tokens.axaml 的 Wui.* 资源；默认色板和默认颜色除外，
///   它们只是控件的数据。
///
///   &lt;ColorPicker Width="320" Color="{Binding PickedColor, Mode=TwoWay}" /&gt;
///
/// 需要把 Themes/WinUI/ColorPicker.axaml 加进 Application.Styles。
/// </summary>
public class ColorPicker : TemplatedControl
{
    private const string DefaultColorHex = "#0A84FF";

    private const string SelectedClass = "selected";
    private const string InvalidClass = "invalid";

    /// <summary>模板挂好、预览色块已写上首个颜色：之后才让样式层打开 120ms 的 BrushTransition。</summary>
    private const string ReadyClass = "ready";

    /// <summary>
    /// 默认色板的 16 个固定色（不含四个 Wui.* 主题色）。
    /// 只是色板数据，不参与界面配色。
    /// </summary>
    private static readonly string[] PresetHexes =
    [
        "#FFFFFF", "#D4D4D4", "#8E8E93", "#4B5563",
        "#111827", "#000000", "#FF3B30", "#FF9500",
        "#FFCC00", "#34C759", "#00C7BE", "#32ADE6",
        "#0A84FF", "#5856D6", "#AF52DE", "#FF2D55"
    ];

    /// <summary>四个主题色板，颜色本身来自 Wui.* 资源（见 BuildPalette）。</summary>
    private static readonly string[] ThemePresets =
    [
        "Wui.Accent", "Wui.Success", "Wui.Caution", "Wui.Danger"
    ];

    private static readonly LinearGradientBrush HueBand = CreateHueBand();

    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<ColorPicker, Color>(
            nameof(Color),
            Color.Parse(DefaultColorHex),
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> ShowHexInputProperty =
        AvaloniaProperty.Register<ColorPicker, bool>(nameof(ShowHexInput), true);

    public static readonly StyledProperty<bool> IsAlphaEnabledProperty =
        AvaloniaProperty.Register<ColorPicker, bool>(nameof(IsAlphaEnabled));

    private readonly List<Button> _swatches = [];

    private double _hue;
    private double _saturation;
    private double _value;
    private byte _alpha = 255;

    /// <summary>正在把颜色写进滑条：滑条的 ValueChanged 不再反向提交颜色。</summary>
    private bool _updatingControls;

    /// <summary>颜色由 HSV / 十六进制算出来：属性变化处理器不再从 RGB 反推 HSV。</summary>
    private bool _syncingColor;

    /// <summary>正在把规范十六进制写进输入框：TextChanged 不再解析。</summary>
    private bool _updatingHex;

    private Border? _preview;
    private TextBox? _hexBox;
    private Slider? _hueSlider;
    private Slider? _saturationSlider;
    private Slider? _valueSlider;
    private Slider? _alphaSlider;
    private WrapPanel? _palette;
    private TextBlock? _hueValue;
    private TextBlock? _saturationValue;
    private TextBlock? _valueValue;
    private TextBlock? _alphaValue;

    static ColorPicker()
    {
        ColorProperty.Changed.AddClassHandler<ColorPicker>((picker, e) => picker.OnColorPropertyChanged(e));
        IsAlphaEnabledProperty.Changed.AddClassHandler<ColorPicker>((picker, _) => picker.OnIsAlphaEnabledChanged());
    }

    public ColorPicker()
    {
        (_hue, _saturation, _value) = ToHsv(Color);
        _alpha = Color.A;
    }

    /// <summary>当前颜色变化（拖滑条 / 点色板 / 输入十六进制 / 外部赋值都会触发）。</summary>
    public event EventHandler<Color>? ColorChanged;

    /// <summary>当前颜色，默认 #0A84FF，默认双向绑定。</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>是否显示十六进制输入框，默认 true。</summary>
    public bool ShowHexInput
    {
        get => GetValue(ShowHexInputProperty);
        set => SetValue(ShowHexInputProperty, value);
    }

    /// <summary>是否允许编辑透明度，默认 false。打开后多一条 A 滑条，十六进制接受 #AARRGGBB。</summary>
    public bool IsAlphaEnabled
    {
        get => GetValue(IsAlphaEnabledProperty);
        set => SetValue(IsAlphaEnabledProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        DetachParts();
        base.OnApplyTemplate(e);

        _preview = e.NameScope.Find<Border>("PART_Preview");
        _hexBox = e.NameScope.Find<TextBox>("PART_Hex");
        _hueSlider = e.NameScope.Find<Slider>("PART_Hue");
        _saturationSlider = e.NameScope.Find<Slider>("PART_Saturation");
        _valueSlider = e.NameScope.Find<Slider>("PART_Value");
        _alphaSlider = e.NameScope.Find<Slider>("PART_Alpha");
        _palette = e.NameScope.Find<WrapPanel>("PART_Palette");
        _hueValue = e.NameScope.Find<TextBlock>("PART_HueValue");
        _saturationValue = e.NameScope.Find<TextBlock>("PART_SaturationValue");
        _valueValue = e.NameScope.Find<TextBlock>("PART_ValueValue");
        _alphaValue = e.NameScope.Find<TextBlock>("PART_AlphaValue");

        if (_hexBox is not null)
            _hexBox.TextChanged += OnHexTextChanged;

        if (_hueSlider is not null)
            _hueSlider.ValueChanged += OnSliderValueChanged;

        if (_saturationSlider is not null)
            _saturationSlider.ValueChanged += OnSliderValueChanged;

        if (_valueSlider is not null)
            _valueSlider.ValueChanged += OnSliderValueChanged;

        if (_alphaSlider is not null)
            _alphaSlider.ValueChanged += OnSliderValueChanged;

        BuildPalette();
        UpdateFromColor(Color);
    }

    private void OnColorPropertyChanged(AvaloniaPropertyChangedEventArgs e)
    {
        var color = e.GetNewValue<Color>();

        if (!_syncingColor)
        {
            (_hue, _saturation, _value) = ToHsv(color);
            _alpha = color.A;
        }

        UpdateFromColor(color);
        ColorChanged?.Invoke(this, color);
    }

    private void OnIsAlphaEnabledChanged()
    {
        // 关掉透明度编辑时顺手把颜色恢复成不透明，避免出现"看不见 A 滑条却一直是半透明"。
        if (!IsAlphaEnabled && Color.A != 255)
        {
            SetCurrentValue(ColorProperty, Color.FromArgb(255, Color.R, Color.G, Color.B));
            return;
        }

        UpdateFromColor(Color);
    }

    private void OnSliderValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (_updatingControls)
            return;

        ReadSliders();

        var color = FromHsv(_hue, _saturation, _value, _alpha);
        var previous = Color;

        _syncingColor = true;
        SetCurrentValue(ColorProperty, color);
        _syncingColor = false;

        // 颜色被四舍五入成同一个值时属性不会变化，滑条位置之外还要补一次色带和数值。
        if (previous == Color)
        {
            UpdateBands();
            UpdateValueLabels();
        }
    }

    private void OnHexTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_updatingHex || _hexBox is null)
            return;

        if (TryParseHex(_hexBox.Text, out var color))
        {
            _hexBox.Classes.Remove(InvalidClass);
            CommitUserColor(color);
        }
        else
        {
            _hexBox.Classes.Add(InvalidClass);
        }
    }

    private void OnSwatchClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Background: ISolidColorBrush brush })
            return;

        var color = brush.Color;
        CommitUserColor(Color.FromArgb(255, color.R, color.G, color.B));
    }

    /// <summary>提交用户直接给出的颜色（十六进制 / 色板）：先反推 HSV，再走属性赋值。</summary>
    private void CommitUserColor(Color color)
    {
        (_hue, _saturation, _value) = ToHsv(color);
        _alpha = color.A;

        var previous = Color;

        _syncingColor = true;
        SetCurrentValue(ColorProperty, color);
        _syncingColor = false;

        if (previous == Color)
            UpdateFromColor(Color);
    }

    private void ReadSliders()
    {
        if (_hueSlider is not null)
            _hue = _hueSlider.Value;

        if (_saturationSlider is not null)
            _saturation = _saturationSlider.Value / 100.0;

        if (_valueSlider is not null)
            _value = _valueSlider.Value / 100.0;

        if (_alphaSlider is not null)
            _alpha = (byte)Math.Round(_alphaSlider.Value / 100.0 * 255);
    }

    private void UpdateFromColor(Color color)
    {
        _updatingControls = true;
        try
        {
            if (_hueSlider is not null)
                _hueSlider.Value = _hue;

            if (_saturationSlider is not null)
                _saturationSlider.Value = _saturation * 100;

            if (_valueSlider is not null)
                _valueSlider.Value = _value * 100;

            if (_alphaSlider is not null)
                _alphaSlider.Value = _alpha / 255.0 * 100;
        }
        finally
        {
            _updatingControls = false;
        }

        if (_preview is not null)
        {
            _preview.Background = new SolidColorBrush(color);

            // 第一次是模板刚应用、还没上屏：直接落终值；之后颜色变化的过渡才由样式层接手。
            Classes.Set(ReadyClass, true);
        }

        UpdateHexText(color);
        UpdateBands();
        UpdateValueLabels();
        UpdatePaletteSelection();

        if (_hexBox is not null)
            _hexBox.MaxLength = IsAlphaEnabled ? 9 : 7;
    }

    private void UpdateHexText(Color color)
    {
        if (_hexBox is null)
            return;

        var text = FormatHex(color);

        // 用户可能正输着小写或还没输完：只在规范文本确实不同时改写。
        if (string.Equals(_hexBox.Text, text, StringComparison.OrdinalIgnoreCase))
            return;

        // 输入框有焦点、且当前文本已经解析成同一个颜色：保留用户原样（小写、6 位都行），
        // 不因为"规范显示"把光标顶走。
        if (_hexBox.IsFocused && TryParseHex(_hexBox.Text, out var typed) && typed == color)
            return;

        _updatingHex = true;
        _hexBox.Text = text;
        _updatingHex = false;
        _hexBox.Classes.Remove(InvalidClass);
    }

    private void UpdateBands()
    {
        var hue = _hue;
        var saturation = _saturation;
        var value = _value;

        // S：低饱和（灰）→ 当前色相的纯色
        if (_saturationSlider is not null)
        {
            _saturationSlider.Background = CreateBand(
                FromHsv(hue, 0, value),
                FromHsv(hue, 1, value));
        }

        // V：黑 → 当前色相 / 饱和度的最亮色
        if (_valueSlider is not null)
        {
            _valueSlider.Background = CreateBand(
                FromHsv(hue, saturation, 0),
                FromHsv(hue, saturation, 1));
        }

        // A：透明 → 当前颜色（叠在卡片底色上，深浅主题都自然）
        if (_alphaSlider is not null)
        {
            _alphaSlider.Background = CreateBand(
                FromHsv(hue, saturation, value, 0),
                FromHsv(hue, saturation, value, 255));
        }

        if (_hueSlider is not null)
            _hueSlider.Background = HueBand;
    }

    private void UpdateValueLabels()
    {
        if (_hueValue is not null)
            _hueValue.Text = $"{Math.Round(_hue)}°";

        if (_saturationValue is not null)
            _saturationValue.Text = $"{Math.Round(_saturation * 100)}%";

        if (_valueValue is not null)
            _valueValue.Text = $"{Math.Round(_value * 100)}%";

        if (_alphaValue is not null)
            _alphaValue.Text = $"{Math.Round(_alpha / 255.0 * 100)}%";
    }

    private void BuildPalette()
    {
        if (_palette is null)
            return;

        _palette.Children.Clear();
        _swatches.Clear();

        // 四个语义色直接用主题资源：主题切换时 Swatch 的底色跟着 Wui.* 自动更新。
        foreach (var key in ThemePresets)
        {
            var swatch = CreateSwatch();
            swatch.Bind(Button.BackgroundProperty, swatch.GetResourceObservable(key).ToBinding());
            AddSwatch(swatch);
        }

        foreach (var hex in PresetHexes)
        {
            var swatch = CreateSwatch();
            swatch.Background = new SolidColorBrush(Color.Parse(hex));
            AddSwatch(swatch);
        }
    }

    private Button CreateSwatch()
    {
        var swatch = new Button
        {
            Focusable = true,
            // 底部色板不参与 Tab 焦点链之外的默认外观；模板由 ColorPicker.axaml 提供
            Background = Brushes.Transparent
        };

        swatch.Classes.Add("cp-swatch");
        swatch.Click += OnSwatchClick;
        return swatch;
    }

    private void AddSwatch(Button swatch)
    {
        _palette?.Children.Add(swatch);
        _swatches.Add(swatch);
    }

    private void UpdatePaletteSelection()
    {
        var color = Color;

        foreach (var swatch in _swatches)
        {
            var selected = swatch.Background is ISolidColorBrush brush &&
                           brush.Color.R == color.R &&
                           brush.Color.G == color.G &&
                           brush.Color.B == color.B;

            swatch.Classes.Set(SelectedClass, selected);
        }
    }

    private string FormatHex(Color color) => IsAlphaEnabled
        ? $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}"
        : $"#{color.R:X2}{color.G:X2}{color.B:X2}";

    private bool TryParseHex(string? text, out Color color)
    {
        color = default;

        if (string.IsNullOrWhiteSpace(text))
            return false;

        var hex = text.Trim();

        if (hex.StartsWith('#'))
            hex = hex[1..];

        if (hex.Length == 6 &&
            byte.TryParse(hex.AsSpan(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r) &&
            byte.TryParse(hex.AsSpan(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g) &&
            byte.TryParse(hex.AsSpan(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b))
        {
            color = Color.FromArgb(_alpha, r, g, b);
            return true;
        }

        if (IsAlphaEnabled && hex.Length == 8 &&
            byte.TryParse(hex.AsSpan(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var a) &&
            byte.TryParse(hex.AsSpan(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r) &&
            byte.TryParse(hex.AsSpan(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out g) &&
            byte.TryParse(hex.AsSpan(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b))
        {
            color = Color.FromArgb(a, r, g, b);
            return true;
        }

        return false;
    }

    private void DetachParts()
    {
        Classes.Remove(ReadyClass);

        if (_hexBox is not null)
            _hexBox.TextChanged -= OnHexTextChanged;

        if (_hueSlider is not null)
            _hueSlider.ValueChanged -= OnSliderValueChanged;

        if (_saturationSlider is not null)
            _saturationSlider.ValueChanged -= OnSliderValueChanged;

        if (_valueSlider is not null)
            _valueSlider.ValueChanged -= OnSliderValueChanged;

        if (_alphaSlider is not null)
            _alphaSlider.ValueChanged -= OnSliderValueChanged;

        foreach (var swatch in _swatches)
            swatch.Click -= OnSwatchClick;

        _swatches.Clear();

        _preview = null;
        _hexBox = null;
        _hueSlider = null;
        _saturationSlider = null;
        _valueSlider = null;
        _alphaSlider = null;
        _palette = null;
        _hueValue = null;
        _saturationValue = null;
        _valueValue = null;
        _alphaValue = null;
    }

    /// <summary>横向两段渐变，给 S / V / A 滑条当轨道底色。</summary>
    private static LinearGradientBrush CreateBand(Color from, Color to) => new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(from, 0),
            new GradientStop(to, 1)
        }
    };

    /// <summary>固定的彩虹色带：0° 红 → 360° 再回红。</summary>
    private static LinearGradientBrush CreateHueBand()
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative)
        };

        for (var step = 0; step <= 6; step++)
        {
            var hue = step * 60;
            brush.GradientStops.Add(new GradientStop(FromHsv(hue, 1, 1), step / 6.0));
        }

        return brush;
    }

    /// <summary>HSV（H 0–360、S/V 0–1）转 Color。</summary>
    private static Color FromHsv(double hue, double saturation, double value, byte alpha = 255)
    {
        hue = ((hue % 360) + 360) % 360;
        saturation = Math.Clamp(saturation, 0, 1);
        value = Math.Clamp(value, 0, 1);

        var chroma = value * saturation;
        var x = chroma * (1 - Math.Abs(hue / 60 % 2 - 1));
        var m = value - chroma;

        var (r, g, b) = hue switch
        {
            < 60 => (chroma, x, 0d),
            < 120 => (x, chroma, 0d),
            < 180 => (0d, chroma, x),
            < 240 => (0d, x, chroma),
            < 300 => (x, 0d, chroma),
            _ => (chroma, 0d, x)
        };

        return Color.FromArgb(
            alpha,
            (byte)Math.Round((r + m) * 255),
            (byte)Math.Round((g + m) * 255),
            (byte)Math.Round((b + m) * 255));
    }

    /// <summary>Color 转 HSV；灰色和纯黑没有色相，返回 0（内部仍保留原 HSV，不会丢）。</summary>
    private static (double Hue, double Saturation, double Value) ToHsv(Color color)
    {
        var r = color.R / 255.0;
        var g = color.G / 255.0;
        var b = color.B / 255.0;

        var max = Math.Max(r, Math.Max(g, b));
        var min = Math.Min(r, Math.Min(g, b));
        var delta = max - min;

        var hue = 0.0;

        if (delta > 0)
        {
            if (max == r)
                hue = 60 * (((g - b) / delta) % 6);
            else if (max == g)
                hue = 60 * ((b - r) / delta + 2);
            else
                hue = 60 * ((r - g) / delta + 4);
        }

        if (hue < 0)
            hue += 360;

        var saturation = max <= 0 ? 0 : delta / max;

        return (hue, saturation, max);
    }
}
