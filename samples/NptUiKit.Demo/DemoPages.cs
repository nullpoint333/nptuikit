using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using ShapePath = Avalonia.Controls.Shapes.Path;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Npt.UiKit;
using Npt.UiKit.Table;
using NptUiKit.Demo.Views;

namespace NptUiKit.Demo;

/// <summary>所有演示页：一个原生控件对应一个侧边栏菜单项，效果全部用 wui 样式实现。</summary>
public static class DemoPages
{
    public static IReadOnlyList<DemoPage> All { get; } =
    [
        Label(),
        Typography(),
        Colors(),
        Separator(),
        BaselinePage(),
        Button(),
        ToggleButton(),
        SplitButtonPage(),
        LoadingButtonPage(),
        CheckBox(),
        RadioButton(),
        ComboBox(),
        TextBox(),
        NumericUpDown(),
        Slider(),
        RatePage(),
        SearchBarPage(),
        ToggleBlockPage(),
        ColorPickerPage(),
        DateTimePickersPage(),
        ListBox(),
        TreeViewPage(),
        TableViewPage(),
        PaginationPage(),
        StepBarPage(),
        TabControlPage(),
        SlidingTabPage(),
        ExpanderPage(),
        CardAndBadge(),
        ProgressBar(),
        CirclePanelPage(),
        HoneycombPanelPage(),
        BreadcrumbPage(),
        UniformSpacingPanelPage(),
        WaterfallPanelPage(),
        AvatarPage(),
        CarouselPage(),
        ToolTipsDemo(),
        ConfettiCannonPage(),
        LoadingPage(),
        EmptyPage(),
        ShimmerPage(),
        TagPage(),
        MenuPage(),
        DialogPage(),
        InfoBarPage(),
        MessagePage()
    ];

    // ---------------------------------------------------------------- 基础

    private static DemoPage Label() => new()
    {
        Category = "基础",
        Title = "Label 文本",
        Description = "TextBlock 的几种语义文字：正文、强调、说明、提示。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 8,
            Children =
            {
                Styled("wui-body-large", "正文大号 Body Large"),
                Styled("wui-body", "正文 Body"),
                Styled("wui-body-strong", "强调正文 Body Strong"),
                Styled("wui-caption", "说明文字 Caption"),
                new TextBlock
                {
                    Text = "提示文字 Hint：用于补充说明，可以换行显示更多细节。",
                    TextWrapping = TextWrapping.Wrap,
                    Classes = { "wui-hint" }
                }
            }
        },
        UsageXaml = """
            <TextBlock Classes="wui-body-large" Text="正文大号" />
            <TextBlock Classes="wui-body" Text="正文" />
            <TextBlock Classes="wui-body-strong" Text="强调正文" />
            <TextBlock Classes="wui-caption" Text="说明文字" />
            <TextBlock Classes="wui-hint" Text="提示文字" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial string BodyLarge { get; set; } = "正文大号 Body Large";
            
            [ObservableProperty]
            public partial string Hint { get; set; } = "提示文字 Hint：用于补充说明，可以换行显示更多细节。";
            """,
    };

    private static DemoPage Typography() => new()
    {
        Category = "基础",
        Title = "字体阶梯 Typography",
        Description = "类型渐变：Caption 12 / Body 14 / Body Strong 14 / Body Large 18 / Subtitle 20 / Title 28 / Title Large 40 / Display 68。",
        CreatePreview = () =>
        {
            var panel = new StackPanel { Spacing = 10 };

            void Ramp(string name, string size, string sample, params string[] classes)
            {
                var text = new TextBlock { Text = sample };
                text.Classes.AddRange(classes);

                var label = new TextBlock
                {
                    Text = $"{name}  {size}",
                    Classes = { "wui-caption" },
                    Width = 190
                };

                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
                row.Children.Add(label);
                row.Children.Add(text);
                panel.Children.Add(row);
            }

            Ramp("Display", "68 / 92", "显示文字", "wui-display");
            Ramp("Title Large", "40 / 52", "大标题", "wui-title-large");
            Ramp("Title", "28 / 36", "页面标题", "wui-title");
            Ramp("Subtitle", "20 / 28", "小节标题", "wui-subtitle");
            Ramp("Body Large", "18 / 24", "较大正文", "wui-body-large");
            Ramp("Body Strong", "14 / 20", "强调正文", "wui-body-strong");
            Ramp("Body", "14 / 20", "正文文字", "wui-body");
            Ramp("Caption", "12 / 16", "说明文字", "wui-caption");

            return panel;
        },
        UsageXaml = """
            <TextBlock Classes="wui-display" Text="显示文字" />
            <TextBlock Classes="wui-title" Text="页面标题" />
            <TextBlock Classes="wui-subtitle" Text="小节标题" />
            <TextBlock Classes="wui-body" Text="正文文字" />
            <TextBlock Classes="wui-caption" Text="说明文字" />
            """,
        UsageCsharp = """
            // 字体阶梯是样式类（wui-title / wui-body / …），
            // 页面里的文字直接用 XAML 写，不需要 ViewModel 数据。
            """,
    };

    private static DemoPage Colors() => new()
    {
        Category = "基础",
        Title = "颜色 Colors",
        Description = "Wui.* 色板与系统主题资源一一对应，深浅两套随主题切换。",
        CreatePreview = () => new ColorSwatchesView(),
        UsageXaml = """
            <Border Background="{DynamicResource Wui.Accent}" />
            <TextBlock Classes="wui-body" Text="强调色文字" Foreground="{DynamicResource Wui.Accent}" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial bool IsDark { get; set; }
            
            partial void OnIsDarkChanged(bool value)
                => Application.Current!.RequestedThemeVariant =
                   value ? ThemeVariant.Dark : ThemeVariant.Light;
            """,
    };

    private static DemoPage BaselinePage() => new()
    {
        Category = "基础",
        Title = "基线样式 Baseline",
        Description = "库里的隐式样式：控件不写 Classes 也有皮肤。左列是裸控件，右列是 Classes=\"wui\"，两者观感应一致。",
        CreatePreview = () => Gallery(
            Column(
                Variant("裸 TextBox", new TextBox { Text = "不写 Classes" }),
                Variant("裸 Button", new Button { Content = "裸按钮" }),
                Variant("裸 CheckBox", new CheckBox { Content = "裸复选框", IsChecked = true })),
            Column(
                Variant("TextBox + wui", Wui(new TextBox { Text = "Classes=wui" })),
                Variant("Button + wui", Wui(new Button { Content = "wui 按钮" })),
                Variant("CheckBox + wui", Wui(new CheckBox { Content = "wui 复选框", IsChecked = true })))),
        UsageXaml = """
            <!-- 基线样式（隐式）：不写 Classes 也有皮肤 -->
            <TextBox Text="不写 Classes" />
            <Button Content="裸按钮" />
            <CheckBox Content="裸复选框" />

            <!-- 显式开关：Classes="wui" 走同一套数值 -->
            <TextBox Classes="wui" Text="Classes=wui" />
            """,
        UsageCsharp = """
            // 基线层由 App.axaml 引入（必须排在 Controls.axaml 之前）：
            //   <StyleInclude Source="avares://NptUiKit/Themes/WinUI/BaselineLists.axaml" />
            //   <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Controls.axaml" />
            """,
    };

    private static DemoPage Separator() => new()
    {
        Category = "基础",
        Title = "Separator 分隔符",
        Description = "1px 的分隔线，用在不同内容块之间。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 6,
            Children =
            {
                Text("上面的内容"),
                new Separator { Classes = { "wui" } },
                Text("下面的内容")
            }
        },
        UsageXaml = """
            <Separator Classes="wui" />
            """,
        UsageCsharp = """
            // 纯静态布局：上下两段内容之间插一个 Separator，无需 ViewModel。
            """,
    };

    // ---------------------------------------------------------------- 按钮

    private static DemoPage Button() => new()
    {
        Category = "按钮",
        Title = "Button 按钮",
        Description = "五种外观（默认/强调/危险/无边框/链接）× 三种尺寸（sm/默认/lg）× 图标与禁用态，都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("默认", Btn("默认按钮", "wui")),
                Variant("强调", Btn("强调按钮", "wui", "accent")),
                Variant("危险", Btn("删除", "wui", "danger")),
                Variant("无边框", Btn("无边框", "wui", "subtle")),
                Variant("链接", Btn("查看详情", "wui", "link"))),
            Column(
                Variant("禁用 · 默认", Btn("默认按钮", "wui", disabled: true)),
                Variant("禁用 · 强调", Btn("强调按钮", "wui", "accent", disabled: true)),
                Variant("图标 + 文字", IconButton("+", "新建项目")),
                Variant("纯图标", IconOnlyButton("+", "新建"))),
            Column(
                Variant("小号 sm", Btn("小号按钮", "wui", "sm")),
                Variant("默认高度", Btn("默认高度", "wui")),
                Variant("大号 lg", Btn("大号按钮", "wui", "lg")),
                Variant("整行宽度", StretchButton()))),
        UsageXaml = """
            <Button Classes="wui" Content="默认" />
            <Button Classes="wui accent" Content="强调" />
            <Button Classes="wui danger" Content="删除" />
            <Button Classes="wui subtle" Content="无边框" />
            <Button Classes="wui link" Content="查看详情" />
            <Button Classes="wui sm" Content="小号" />
            <Button Classes="wui lg" Content="大号" />
            <Button Classes="wui icon" Content="+" />
            <Button Classes="wui" Content="禁用" IsEnabled="False" />
            """,
        UsageCsharp = """
            // 按钮页只演示外观与鼠标状态；实际用法是绑命令
            [RelayCommand]
            private Task SaveAsync() => Task.CompletedTask;
            """,
    };

    private static Button Btn(string text, string classes, string? variant = null, bool disabled = false)
    {
        var button = new Button { Content = text, IsEnabled = !disabled };
        button.Classes.Add(classes);

        if (variant is not null)
            button.Classes.Add(variant);

        return button;
    }

    private static Button IconButton(string icon, string text)
    {
        var button = new Button
        {
            Content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Children =
                {
                    new TextBlock { Text = icon, FontSize = 16, VerticalAlignment = VerticalAlignment.Center },
                    new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center }
                }
            }
        };
        button.Classes.Add("wui");
        return button;
    }

    private static Button IconOnlyButton(string icon, string tooltip)
    {
        var button = new Button { Content = icon };
        button.Classes.AddRange(["wui", "icon"]);
        ToolTip.SetTip(button, tooltip);
        return button;
    }

    private static Button StretchButton()
    {
        var button = new Button
        {
            Content = "整行宽度",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        button.Classes.Add("wui");
        return button;
    }

    private static DemoPage ToggleButton() => new()
    {
        Category = "按钮",
        Title = "ToggleButton 开关按钮",
        Description = "普通模式选中变强调色；switch 变体是 40×20 的开关。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 12,
            Children =
            {
                Toggle("普通开关"),
                Toggle("已选中", checkedState: true),
                Toggle("已选中且禁用", checkedState: true, isEnabled: false),
                Switch(true),
                Switch(false)
            }
        },
        UsageXaml = """
            <ToggleButton Classes="wui" Content="普通开关" />
            <ToggleButton Classes="wui accent" Content="已选中" IsChecked="True" />
            <ToggleButton Classes="wui switch" IsChecked="True" />
            """,
        UsageCsharp = """
            // 开关页演示外观；实际使用时把 IsChecked 绑到 ViewModel 的 bool 属性即可。
            """,
    };

    private static DemoPage LoadingButtonPage() => new()
    {
        Category = "按钮",
        Title = "LoadingButton 加载按钮",
        Description = "IsBusy 时正文换成转圈并自动禁用，宽度不跳变；RunAsync 把「置忙 → 等待 → 复原」收成一行。",
        CreatePreview = () =>
        {
            var status = new TextBlock
            {
                Text = "点「保存并同步」：按钮转圈并禁用 1.5 秒，然后自动恢复。",
                Classes = { "wui-caption" }
            };

            var save = new LoadingButton { Content = "保存并同步" };
            save.Click += async (_, _) =>
            {
                status.Text = "忙碌中：按钮已禁用，转圈会持续 1.5 秒…";
                await save.RunAsync(() => Task.Delay(1500));
                status.Text = "已完成：按钮回到正常态，可以再次点击。";
            };

            var busy = new LoadingButton { Content = "固定忙碌", IsBusy = true };
            var disabled = new LoadingButton { Content = "禁用", IsEnabled = false };

            var row = new WrapPanel { Orientation = Orientation.Horizontal };
            foreach (var control in new Control[] { save, busy, disabled })
            {
                control.Margin = new Thickness(0, 0, 8, 8);
                row.Children.Add(control);
            }

            return new StackPanel
            {
                Spacing = 16,
                Children =
                {
                    row,
                    status,
                    new TextBlock
                    {
                        Text = "忙碌时正文仍然参与布局（只是透明），转圈叠在同一格里，所以按钮宽度不会跳；IsBusy 通过 IsEnabledCore 变成禁用态，不会覆盖你在外面绑的 IsEnabled。",
                        Classes = { "wui-hint" },
                        TextWrapping = TextWrapping.Wrap,
                        MaxWidth = 520
                    }
                }
            };
        },
        UsageXaml = """
            <LoadingButton Content="保存并同步" Click="OnSaveClick" />
            <LoadingButton Content="固定忙碌" IsBusy="True" />
            <LoadingButton Content="禁用" IsEnabled="False" />
            """,
        UsageCsharp = """
            private async void OnSaveClick(object? sender, RoutedEventArgs e)
            {
                if (sender is not LoadingButton button)
                    return;

                // RunAsync 自动置忙 / 复原；期间按钮不可点，异常也一定复原
                await button.RunAsync(() => SaveAsync());
            }

            // 也可以由 ViewModel 控制忙碌态（IsBusy 是普通 StyledProperty，可绑定）：
            [ObservableProperty]
            public partial bool IsSaving { get; set; }

            // <LoadingButton Content="保存" IsBusy="{Binding IsSaving}" />
            """,
    };

    // ---------------------------------------------------------------- 输入

    private static DemoPage CheckBox() => new()
    {
        Category = "输入",
        Title = "CheckBox 复选框",
        Description = "20px 圆角方框 + 强调色对勾（勾选时 180ms 画出来）。未选中 / 已选中 / 纯方框 / 禁用（选中与未选）/ 聚焦 / 长文本换行 / 一组多选 八种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("未选中", Check("接收产品更新邮件")),
                Variant("已选中", Check("接收安全提醒", isChecked: true)),
                Variant("纯方框（无文字）", Check(string.Empty))),
            Column(
                Variant("禁用 · 未选中", Check("禁用且未勾选", isEnabled: false)),
                Variant("禁用 · 已选中", Check("禁用且已勾选", isChecked: true, isEnabled: false)),
                Variant("聚焦（自动获得焦点）", Focused(Check("tab 进来有焦点框")))),
            Column(
                Variant("长文本自动换行", LongCheck()),
                Variant("一组多选（各管各的）", CheckList()))),
        UsageXaml = """
            <CheckBox Classes="wui" Content="未选中" />
            <CheckBox Classes="wui" Content="已选中" IsChecked="True" />
            <CheckBox Classes="wui" Content="禁用且已勾选"
                      IsChecked="True" IsEnabled="False" />
            <CheckBox Classes="wui" IsChecked="{Binding ShowHidden}" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial bool ShowHidden { get; set; }

            [ObservableProperty]
            public partial bool AutoSave { get; set; } = true;

            """,
    };

    private static DemoPage RadioButton() => new()
    {
        Category = "输入",
        Title = "RadioButton 单选按钮",
        Description = "20px 圆形边框 + 强调色实心点；同一 GroupName 内互斥。未选中 / 已选中 / 一组三项 / 禁用（选中与未选）/ 聚焦 / 纯圆点 / 长文本 九种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("未选中", Radio("按名称排序")),
                Variant("已选中", Radio("按修改时间排序", checkedState: true)),
                Variant("一组三项（组内互斥）", RadioGroup("主题", ["浅色", "深色", "跟随系统"], 1))),
            Column(
                Variant("禁用 · 未选中", Radio("禁用且未选", isEnabled: false)),
                Variant("禁用 · 已选中", Radio("禁用且已选", checkedState: true, isEnabled: false)),
                Variant("聚焦（自动获得焦点）", Focused(Radio("tab 进来有焦点框")))),
            Column(
                Variant("纯圆点（无文字）", Radio(string.Empty, checkedState: true)),
                Variant("长文本自动换行", LongRadio()),
                Variant("一组两项（横向）", RadioRow("布局", ["紧凑", "宽松"], 0)))),
        UsageXaml = """
            <RadioButton Classes="wui" GroupName="Sort" Content="按名称" />
            <RadioButton Classes="wui" GroupName="Sort" Content="按修改时间" IsChecked="True" />
            <RadioButton Classes="wui" GroupName="Sort" Content="按大小" />

            <RadioButton Classes="wui" Content="禁用且已选"
                         IsChecked="True" IsEnabled="False" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial string SortBy { get; set; } = "Modified";

            // 一组单选可以共用一个枚举，用 RadioButton.IsChecked 绑到转换器；
            // 更省事的做法是每个选项一个 bool，改动时把同组其余置 false。
            [ObservableProperty]
            public partial bool SortByName { get; set; }

            [ObservableProperty]
            public partial bool SortByModified { get; set; } = true;
            """,
    };

    private static DemoPage ComboBox() => new()
    {
        Category = "输入",
        Title = "ComboBox 下拉框",
        Description = "圆角边框 + 阴影弹层。已选 / 占位符 / 短列表 / 禁用 / 长占位符 / 校验失败 / 可编辑 / 宽窄 / 长列表 / 可搜索下拉 十种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("已选（第一项）", Combo("仅复制", "仅移动", "覆盖", "跳过同名")),
                Variant("占位符（未选择）", ComboEmpty("请选择冲突处理方式", "仅复制", "仅移动", "覆盖", "跳过同名")),
                Variant("只有两项的短列表", Combo("是", "否"))),
            Column(
                Variant("禁用", DisabledCombo()),
                Variant("长占位符（未选择）", ComboEmpty("选择冲突处理方式（默认仅复制）", "仅复制", "仅移动", "覆盖")),
                Variant("校验失败", InvalidCombo())),
            Column(
                Variant("可搜索下拉（SearchComboBox）", SearchableCombo()),
                Variant("可编辑（能自己输入）", EditableCombo()),
                Variant("窄宽度 180", NarrowCombo()),
                Variant("八项长列表", Combo(
                    "Windows 11", "Windows 10", "macOS", "Ubuntu",
                    "Debian", "Fedora", "Arch", "其他")))),
        UsageXaml = """
            <!-- 已选：SelectedIndex 指向一项 -->
            <ComboBox Classes="wui" SelectedIndex="0" Width="260">
              <ComboBoxItem Content="仅复制" />
              <ComboBoxItem Content="仅移动" />
            </ComboBox>

            <!-- 未选择：显示 PlaceholderText -->
            <ComboBox Classes="wui"
                      PlaceholderText="请选择冲突处理方式"
                      SelectedIndex="-1"
                      ItemsSource="{Binding ConflictOptions}" />

            <!-- 禁用 / 可编辑 / 校验失败 -->
            <ComboBox Classes="wui" IsEnabled="False" SelectedIndex="0" />
            <ComboBox Classes="wui" IsEditable="True"
                      Text="{Binding CustomSort, Mode=TwoWay}" />
            <ComboBox Classes="wui invalid" PlaceholderText="必选项" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial IReadOnlyList<string> SortOptions { get; set; } =
            [
                "按名称", "按大小", "按类型", "按修改时间"
            ];

            [ObservableProperty]
            public partial int SortIndex { get; set; }

            // 可编辑下拉框：用户自己输入的文字走 Text
            [ObservableProperty]
            public partial string CustomSort { get; set; } = "按名称";

            // 校验失败：没选就用 invalid 类标红，并在下方给出原因
            [ObservableProperty]
            public partial bool ConflictMissing { get; set; }
            """,
    };

    private static DemoPage TextBox() => new()
    {
        Category = "输入",
        Title = "TextBox 输入框",
        Description = "32px 高、圆角 4。普通/占位符/多行/密码/禁用/只读/聚焦/校验失败八种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("普通", PlainInput("这里输入内容")),
                Variant("占位符", PlainInput(string.Empty, "搜索文件…")),
                Variant("多行", MultilineInput())),
            Column(
                Variant("禁用", PlainInput("禁用状态", isEnabled: false)),
                Variant("只读", PlainInput("只读内容", isReadOnly: true)),
                Variant("密码", PasswordInput())),
            Column(
                Variant("聚焦（自动获得焦点）", FocusedInput()),
                Variant("校验失败", InvalidInput()))),
        UsageXaml = """
            <TextBox Classes="wui" Text="这里输入内容" />
            <TextBox Classes="wui" PlaceholderText="搜索文件…" />
            <TextBox Classes="wui" IsEnabled="False" Text="禁用状态" />
            <TextBox Classes="wui invalid" Text="邮箱格式不对" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial string FileName { get; set; } = "这里输入内容";

            [ObservableProperty]
            public partial string Placeholder { get; set; } = "搜索文件…";
            """,
    };

    private static TextBox PlainInput(string text, string placeholder = "", bool isEnabled = true, bool isReadOnly = false)
    {
        var input = new TextBox
        {
            Text = text,
            PlaceholderText = placeholder,
            IsEnabled = isEnabled,
            IsReadOnly = isReadOnly
        };

        input.Classes.Add("wui");
        return input;
    }

    private static TextBox MultilineInput()
    {
        var input = PlainInput("第一行\n第二行\n第三行");
        input.AcceptsReturn = true;
        input.Height = 96;
        input.TextWrapping = TextWrapping.Wrap;
        return input;
    }

    private static TextBox PasswordInput()
    {
        var input = PlainInput("hunter2", "密码");
        input.PasswordChar = '●';
        return input;
    }

    private static TextBox FocusedInput()
    {
        var input = PlainInput("tab 进来能看到焦点框");

        input.AttachedToVisualTree += (_, _) => input.Focus();

        return input;
    }

    private static Control InvalidInput()
    {
        var input = PlainInput("not-an-email");
        input.Classes.Add("invalid");

        return new StackPanel
        {
            Spacing = 6,
            Children =
            {
                input,
                new TextBlock
                {
                    Text = "请输入有效的邮箱地址",
                    Classes = { "wui-hint", "invalid" }
                }
            }
        };
    }

    /// <summary>可搜索的下拉：输入框里打字即时过滤，箭头展开全量选项。</summary>
    private static Control SearchableCombo()
    {
        var combo = new Npt.UiKit.Controls.SearchComboBox
        {
            Width = 262,
            PlaceholderText = "搜索或选择",
            ItemsSource = new[] { "仅复制", "仅移动", "覆盖", "跳过", "重命名", "询问" }
        };

        return combo;
    }

    private static DemoPage NumericUpDown() => new()
    {
        Category = "输入",
        Title = "NumericUpDown 数字输入",
        Description = "和 TextBox 同款外框，右侧上下两枚步进按钮。普通 / 范围限制 / 两位小数 / 禁用 / 只读 / 聚焦 / 校验失败 / 空值占位符 / 最小值边界 九种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("普通", Number(3)),
                Variant("范围 0–4096，步进 128", Number(1024, minimum: 0, maximum: 4096, increment: 128)),
                Variant("两位小数（步进 0.25）", Number(2.5, minimum: 0, maximum: 10, increment: 0.25, format: "0.00"))),
            Column(
                Variant("禁用", Number(3, isEnabled: false)),
                Variant("只读", Number(8, isReadOnly: true)),
                Variant("聚焦（自动获得焦点）", Focused(Number(42)))),
            Column(
                Variant("校验失败", InvalidNumber()),
                Variant("空值 + 占位符", EmptyNumber()),
                Variant("最小值边界 0", Number(0, minimum: 0, maximum: 100)))),
        UsageXaml = """
            <NumericUpDown Classes="wui" Value="3" Width="260" />
            <NumericUpDown Classes="wui" Minimum="0" Maximum="4096" Increment="128" />
            <NumericUpDown Classes="wui" FormatString="0.00" Increment="0.25" />

            <NumericUpDown Classes="wui" IsEnabled="False" Value="3" />
            <NumericUpDown Classes="wui" IsReadOnly="True" Value="8" />
            <NumericUpDown Classes="wui" PlaceholderText="输入端口号" Value="{x:Null}" />
            <NumericUpDown Classes="wui invalid" Value="1" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial decimal ChunkSizeKb { get; set; } = 3;

            // 小数位用 FormatString，步进用 Increment（两者独立）
            [ObservableProperty]
            public partial decimal Ratio { get; set; } = 2.5m;

            // 超出范围时夹回最近边界：ClipValueToMinMax="True"
            [ObservableProperty]
            public partial decimal Port { get; set; } = 8080;
            """,
    };

    private static DemoPage Slider() => new()
    {
        Category = "输入",
        Title = "Slider 滑块",
        Description = "32px 高轨道、强调色已填充部分、圆形滑块。25/60/90 三个位置、禁用、聚焦、吸附、竖向、反向、0–10 整数 九种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("普通 25", SliderControl(25)),
                Variant("普通 60", SliderControl(60)),
                Variant("普通 90", SliderControl(90))),
            Column(
                Variant("禁用", SliderControl(40, isEnabled: false)),
                Variant("聚焦（自动获得焦点）", Focused(SliderControl(60))),
                Variant("吸附到 10 的倍数（拖动试试）", TickedSlider())),
            Column(
                Variant("竖向", VerticalSlider()),
                Variant("反向（右→左 100→0）", ReversedSlider()),
                Variant("0–10 整数", IntegerSlider()))),
        UsageXaml = """
            <Slider Classes="wui" Minimum="0" Maximum="100" Value="60" Width="260" />
            <Slider Classes="wui" IsEnabled="False" Value="40" />

            <!-- 吸附：IsSnapToTickEnabled 让值只能落在 TickFrequency 的整数倍上 -->
            <Slider Classes="wui" TickFrequency="10" IsSnapToTickEnabled="True" />

            <!-- 竖向 / 反向 / 整数范围 -->
            <Slider Classes="wui" Orientation="Vertical" Height="120" MinWidth="0" />
            <Slider Classes="wui" IsDirectionReversed="True" />
            <Slider Classes="wui" Minimum="0" Maximum="10"
                    TickFrequency="1" IsSnapToTickEnabled="True" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial double Volume { get; set; } = 60;   // 0-100

            [ObservableProperty]
            public partial double Quality { get; set; } = 3;   // 0-10

            // 拖动过程中连续触发，松手后也触发一次
            slider.PropertyChanged += (_, e) =>
            {
                if (e.Property == Slider.ValueProperty)
                    Debug.WriteLine($"当前值 {slider.Value}");
            };
            """,
    };

    // ---------------------------------------------------------------- 数据展示

    private static DemoPage RatePage() => new()
    {
        Category = "输入",
        Title = "Rate 星级评分",
        Description = "半星、再点清零、悬停放大 1.12（120ms 过渡）；键盘 ← → 也能打分。半星 / 整数 / 未评分 / 只读 / 禁用 / 聚焦 / 三种尺寸与 10 颗星 九种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("半星 3.5（可清空）", Star(3.5, allowHalf: true)),
                Variant("整数 4（只能整颗）", Star(4)),
                Variant("未评分 0", Star(0))),
            Column(
                Variant("只读 2.5（悬停不放大）", Star(2.5, allowHalf: true, size: 20, readOnly: true)),
                Variant("禁用（点不动）", Star(3, isEnabled: false)),
                Variant("聚焦（自动获得焦点）", Focused(Star(3.5, allowHalf: true)))),
            Column(
                Variant("大号 32", Star(4, size: 32)),
                Variant("小号 16", Star(4, size: 16)),
                Variant("10 颗星", Star(7, count: 10, size: 18)))),
        UsageXaml = """
            <Rate Value="{Binding Score, Mode=TwoWay}" AllowHalf="True" ItemSize="28" />
            <Rate Value="4" />
            <Rate Value="0" />                               <!-- 未评分 -->

            <Rate Value="2.5" AllowHalf="True" IsReadOnly="True" ItemSize="20" />
            <Rate Value="3" IsEnabled="False" />
            <Rate Value="7" Count="10" ItemSize="18" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial double Score { get; set; } = 3.5;

            // 值变化（点击或键盘）
            rate.ValueChanged += (_, score) => Debug.WriteLine($"评分 {score}");

            // 只读场景（例如列表里展示别人的评分）不接收指针与键盘
            rate.IsReadOnly = true;
            """,
    };


    /// <summary>星级评分：默认 24px、5 颗、只能整颗。</summary>
    private static Rate Star(
        double value,
        bool allowHalf = false,
        double size = 24,
        bool readOnly = false,
        bool isEnabled = true,
        int count = 5)
    {
        return new Rate
        {
            Value = value,
            AllowHalf = allowHalf,
            ItemSize = size,
            IsReadOnly = readOnly,
            IsEnabled = isEnabled,
            Count = count
        };
    }


    private static DemoPage ColorPickerPage() => new()
    {
        Category = "输入",
        Title = "ColorPicker 取色器",
        Description = "48×48 预览 + 十六进制输入 + H/S/V（可选 A）渐变滑条 + 20 个预设色板；拖动实时改色，色块切换 120ms 过渡。标准 / 带透明度 / 隐藏十六进制 / 别的起始色 / 半透明 / 交互回显 六种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("标准（H/S/V + 十六进制）", ColorPickerControl("#0A84FF")),
                Variant("开启透明度（多一条 A）", ColorPickerControl("#0A84FF", alpha: true))),
            Column(
                Variant("隐藏十六进制输入", ColorPickerControl("#34C759", showHex: false)),
                Variant("别的起始色 #FF3B30", ColorPickerControl("#FF3B30"))),
            Column(
                Variant("半透明起始色 #800A84FF", ColorPickerControl("#800A84FF", alpha: true)),
                Variant("交互回显（拖滑条 / 点色板）", InteractiveColorPicker()))),
        UsageXaml = """
            <ColorPicker Color="{Binding PickedColor, Mode=TwoWay}" />

            <!-- 打开透明度：多一条 A 滑条，十六进制也接受 #AARRGGBB -->
            <ColorPicker Color="{Binding PickedColor, Mode=TwoWay}"
                         IsAlphaEnabled="True" />

            <!-- 只要色块和滑条，不要十六进制输入框 -->
            <ColorPicker Color="{Binding PickedColor, Mode=TwoWay}"
                         ShowHexInput="False" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial Color PickedColor { get; set; } = Color.Parse("#0A84FF");

            [ObservableProperty]
            public partial string PickedColorText { get; set; } = "当前颜色：#FF0A84FF";

            // 拖滑条 / 点色板 / 输入十六进制都会触发
            picker.ColorChanged += (_, color) =>
                PickedColorText = $"当前颜色：#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";

            // 透明度默认关闭；打开后多一条 A 滑条，十六进制也接受 #AARRGGBB
            picker.IsAlphaEnabled = true;
            """,
    };

    /// <summary>取色器：默认 280 宽（样式里的 MinWidth），可按变体关掉十六进制 / 打开透明度。</summary>
    private static ColorPicker ColorPickerControl(string hex, bool alpha = false, bool showHex = true)
    {
        return new ColorPicker
        {
            Color = Color.Parse(hex),
            IsAlphaEnabled = alpha,
            ShowHexInput = showHex
        };
    }

    /// <summary>拖滑条 / 点色板时把当前颜色回显在下方。</summary>
    private static Control InteractiveColorPicker()
    {
        var picker = ColorPickerControl("#0A84FF");
        var status = new TextBlock { Classes = { "wui-caption" } };

        void Show(Color color) =>
            status.Text = $"当前 #{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";

        picker.ColorChanged += (_, color) => Show(color);
        Show(picker.Color);

        return new StackPanel
        {
            Spacing = 8,
            Children = { picker, status }
        };
    }


    private static DemoPage SplitButtonPage() => new()
    {
        Category = "按钮",
        Title = "SplitButton 分裂按钮",
        Description = "左边是主操作、右边箭头展开下拉菜单；两半各自悬停高亮，展开时保持按下态。",
        CreatePreview = () =>
        {
            var result = new TextBlock { Text = "点主按钮或右侧箭头试试", Classes = { "wui-hint" } };

            var split = new SplitButton { Content = "保存" };
            split.Classes.Add("wui");
            split.Click += (_, _) => result.Text = "主操作：保存";

            var saveAs = new MenuItem { Header = "保存为新文件" };
            saveAs.Click += (_, _) => result.Text = "菜单：保存为新文件";

            var export = new MenuItem { Header = "导出为 PDF" };
            export.Click += (_, _) => result.Text = "菜单：导出为 PDF";

            var discard = new MenuItem { Header = "丢弃更改" };
            discard.Classes.Add("danger");
            discard.Click += (_, _) => result.Text = "菜单：丢弃更改";

            split.Flyout = new MenuFlyout
            {
                Items = { saveAs, export, new Separator(), discard }
            };

            return new StackPanel { Spacing = 14, Children = { split, result } };
        },
        UsageXaml = """
            <SplitButton Classes="wui" Content="保存" Click="OnSave">
              <SplitButton.Flyout>
                <MenuFlyout>
                  <MenuItem Header="保存为新文件" />
                  <MenuItem Header="丢弃更改" Classes="danger" />
                </MenuFlyout>
              </SplitButton.Flyout>
            </SplitButton>
            """,
        UsageCsharp = """
            var split = new SplitButton { Content = "保存" };
            split.Classes.Add("wui");
            split.Click += (_, _) => Save();
            split.Flyout = new MenuFlyout { Items = { new MenuItem { Header = "另存为" } } };
            """
    };

    private static DemoPage MenuPage() => new()
    {
        Category = "反馈",
        Title = "Menu 菜单",
        Description = "顶部菜单、子菜单、危险项和右键上下文菜单：弹层圆角 8、带阴影；菜单项点击后把结果写到页面里。",
        CreatePreview = () =>
        {
            var result = new TextBlock
            {
                Text = "选择菜单项后显示在这里",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            Menu TopMenu()
            {
                var menu = new Menu { Width = 260 };
                menu.Classes.Add("wui");

                var file = new MenuItem { Header = "文件" };
                file.Items.Add(Pick("新建", result));
                file.Items.Add(Pick("打开…", result));
                file.Items.Add(new Separator());
                file.Items.Add(Pick("退出", result, danger: true));

                var edit = new MenuItem { Header = "编辑" };
                var advanced = new MenuItem { Header = "高级" };
                advanced.Items.Add(Pick("批量重命名", result));
                advanced.Items.Add(Pick("清理缓存", result));
                edit.Items.Add(advanced);
                edit.Items.Add(Pick("偏好设置", result));

                menu.Items.Add(file);
                menu.Items.Add(edit);
                return menu;
            }

            Menu DangerMenu()
            {
                var menu = new Menu { Width = 260 };
                menu.Classes.Add("wui");

                var actions = new MenuItem { Header = "操作" };
                actions.Items.Add(Pick("复制路径", result));
                actions.Items.Add(new Separator());
                actions.Items.Add(Pick("永久删除", result, danger: true));

                menu.Items.Add(actions);
                return menu;
            }

            var canvas = new Border
            {
                Width = 260,
                Height = 110,
                CornerRadius = new CornerRadius(8),
                BorderThickness = new Thickness(1),
                Child = new TextBlock
                {
                    Text = "在这块区域上点右键",
                    Classes = { "wui-hint" },
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            canvas.Bind(Border.BorderBrushProperty, canvas.GetResourceObservable("Wui.ControlBorder").ToBinding());
            canvas.Bind(Border.BackgroundProperty, canvas.GetResourceObservable("Wui.ControlFill").ToBinding());

            var context = new ContextMenu();
            context.Classes.Add("wui");
            context.Items.Add(Pick("复制路径", result));
            context.Items.Add(Pick("在资源管理器中显示", result));
            canvas.ContextMenu = context;

            var note = new TextBlock
            {
                Text = "菜单和右键菜单都是弹层，静态截图里看不到；运行 demo 点「文件」或右键色块即可展开。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("顶部菜单 · 文件 / 编辑", new StackPanel
                    {
                        Spacing = 6,
                        Children =
                        {
                            TopMenu(),
                            new TextBlock
                            {
                                Text = "点「文件」展开：新建 / 打开… / 退出（危险色）；「编辑」里还有「高级」子菜单。",
                                Classes = { "wui-caption" },
                                TextWrapping = TextWrapping.Wrap
                            }
                        }
                    }),
                    Variant("子菜单 + 危险项", new StackPanel
                    {
                        Spacing = 6,
                        Children =
                        {
                            DangerMenu(),
                            new TextBlock
                            {
                                Text = "点「操作」展开：复制路径 / 永久删除（危险色）。",
                                Classes = { "wui-caption" },
                                TextWrapping = TextWrapping.Wrap
                            }
                        }
                    })),
                Column(
                    Variant("右键菜单 · 在区域内点右键", canvas),
                    Variant("点击结果", result)),
                Column(
                    Variant("弹层行为", note)));
        },
        UsageXaml = """
            <Menu Classes="wui">
              <MenuItem Header="文件">
                <MenuItem Header="打开…" />
                <Separator />
                <MenuItem Header="退出" Classes="danger" />
              </MenuItem>
            </Menu>

            <!-- 右键上下文菜单：挂在任意控件上 -->
            <Border Width="260" Height="110">
              <Border.ContextMenu>
                <ContextMenu Classes="wui">
                  <MenuItem Header="复制路径" />
                  <MenuItem Header="在资源管理器中显示" />
                </ContextMenu>
              </Border.ContextMenu>
            </Border>
            """,
        UsageCsharp = """
            var menu = new Menu();
            menu.Classes.Add("wui");
            var file = new MenuItem { Header = "文件" };
            file.Items.Add(new MenuItem { Header = "新建" });
            menu.Items.Add(file);

            var context = new ContextMenu();
            context.Classes.Add("wui");
            context.Items.Add(new MenuItem { Header = "复制路径" });
            canvas.ContextMenu = context;
            """,
    };


    private static DemoPage BreadcrumbPage() => new()
    {
        Category = "数据展示",
        Title = "Breadcrumb 面包屑",
        Description = "路径导航的四种形态：多级路径、单级路径、自定义分隔符「/」「→」、窄容器自动折叠成「…」；中间项可点、末项是当前页。",
        CreatePreview = () =>
        {
            var result = new TextBlock
            {
                Text = "点前面的路径项试试",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            Breadcrumb Make(string[] items, string separator = "›", double? width = null)
            {
                var crumb = new Breadcrumb { ItemsSource = items, Separator = separator };

                if (width is { } value)
                {
                    crumb.Width = value;
                    crumb.HorizontalAlignment = HorizontalAlignment.Left;
                }

                crumb.ItemClicked += (_, e) => result.Text = $"点击了「{e.Text}」（第 {e.Index + 1} 项）";
                return crumb;
            }

            var foldHint = new TextBlock
            {
                Text = "宽度不够时中间项收进「…」，点「…」展开全部；末项加粗且不可点。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("常规 · 四级路径", Make(["首页", "项目", "nptuikit", "Demo"])),
                    Variant("两级路径", Make(["设置", "外观"])),
                    Variant("单级 · 只有当前页", Make(["DemoPages.cs"]))),
                Column(
                    Variant("自定义分隔符「/」", Make(["首页", "文档", "控件", "面包屑"], "/")),
                    Variant("自定义分隔符「→」", Make(["根目录", "2026", "12 月", "设计稿"], " → ")),
                    Variant("点击结果", result)),
                Column(
                    Variant("窄容器 · 自动折叠成「…」", Make(["首页", "项目", "nptuikit", "samples", "NptUiKit.Demo"], width: 280)),
                    Variant("折叠行为", foldHint)));
        },
        UsageXaml = """
            <!-- Window 上声明 xmlns:kit="using:Npt.UiKit" -->
            <kit:Breadcrumb ItemsSource="{Binding PathParts}"
                            ItemClicked="OnPathClicked" />

            <!-- 自定义分隔符 -->
            <kit:Breadcrumb ItemsSource="{Binding PathParts}" Separator="/" />

            <!-- 放进窄容器会自动折叠成「…」，点「…」展开 -->
            <kit:Breadcrumb ItemsSource="{Binding PathParts}" Width="280" />
            """,
        UsageCsharp = """
            var breadcrumb = new Breadcrumb
            {
                ItemsSource = new[] { "首页", "项目", "nptuikit" },
                Separator = "/"                  // 默认「›」
            };

            breadcrumb.ItemClicked += (_, e) =>
                Debug.WriteLine($"{e.Index}: {e.Text}");

            // 对象项用 DisplayMemberPath 指定显示属性
            breadcrumb.DisplayMemberPath = "Name";
            """
    };


    /// <summary>菜单示例用的条目工厂：点了就把标题写进结果文本。</summary>
    private static MenuItem Pick(string header, TextBlock result, bool danger = false)
    {
        var item = new MenuItem { Header = header };
        if (danger)
            item.Classes.Add("danger");
        item.Click += (_, _) => result.Text = $"选择：{header}";
        return item;
    }


    // ---------------------------------------------------------------- 示例画廊

    /// <summary>
    /// 一个"变体"：上方灰色小标题 + 下方控件，宽度固定，和 HandyControl demo 的画廊排布一致。
    /// 这样每页都能把"普通 / 禁用 / 聚焦 / 校验失败 / 尺寸 / 变体"摊开看，而不是只放两三个。
    /// </summary>
    /// <summary>给控件挂上 wui 类，用来和"裸控件"对照。</summary>
    private static T Wui<T>(T control) where T : Control
    {
        control.Classes.Add("wui");
        return control;
    }

    private static Control Variant(string caption, Control control, double width = 280) => new StackPanel
    {
        Spacing = 8,
        Width = width,
        Children =
        {
            new TextBlock { Text = caption, Classes = { "wui-hint" } },
            control
        }
    };

    /// <summary>把若干变体按列排开（自动换行），列内纵向堆叠。</summary>
    private static Control Gallery(params Control[] variants)
    {
        var wrap = new WrapPanel { Orientation = Orientation.Horizontal };

        foreach (var variant in variants)
        {
            variant.Margin = new Thickness(0, 0, 28, 20);
            wrap.Children.Add(variant);
        }

        return wrap;
    }

    /// <summary>把一列变体打包成一组（列内 16px 间距）。</summary>
    private static Control Column(params Control[] variants)
    {
        var stack = new StackPanel { Spacing = 16, Width = 300 };

        foreach (var variant in variants)
            stack.Children.Add(variant);

        return stack;
    }

    private static StackPanel Group(string label, Control control) => new()
    {
        Spacing = 4,
        Children =
        {
            new TextBlock { Text = label, Classes = { "wui-caption" } },
            control
        }
    };

    private static DemoPage ListBox() => new()
    {
        Category = "数据展示",
        Title = "ListBox 列表",
        Description = "条目 32px、悬停高亮、选中淡强调色（左侧 3px 强调条）。一页看全六种形态：普通 / 选中 / 多选 / 图标 + 副标题的自定义条目 / 空列表 / 禁用。",
        CreatePreview = () => Gallery(
            Column(232,
                Variant("普通（未选中）", FileList(), 224),
                Variant("选中第 2 项（左侧强调条）", FileList(selectedIndex: 1), 224)),
            Column(232,
                Variant("多选（SelectionMode=Multiple）", MultiFileList(), 224),
                Variant("禁用（整列不可点）", Dim(FileList(selectedIndex: 1)), 224)),
            Column(232,
                Variant("自定义条目（图标 + 副标题）", IconFileList(), 224),
                Variant("空列表（无条目）", EmptyFileList(), 224))),
        UsageXaml = """
            <!-- 普通 / 选中：SelectedIndex 从 0 开始 -->
            <ListBox Classes="wui" Height="148" SelectedIndex="1">
              <ListBoxItem Content="报表_2026_01.xlsx" />
              <ListBoxItem Content="报表_2026_02.xlsx" />
            </ListBox>

            <!-- 多选：SelectionMode 换成 Multiple 或 Toggle -->
            <ListBox Classes="wui" Height="148" SelectionMode="Multiple">
              <ListBoxItem Content="报表_2026_01.xlsx" IsSelected="True" />
              <ListBoxItem Content="备份.zip" IsSelected="True" />
            </ListBox>

            <!-- 自定义条目：ListBoxItem.Content 放任意控件 -->
            <ListBox Classes="wui" Height="148">
              <ListBoxItem>
                <StackPanel Spacing="1">
                  <TextBlock Classes="wui-body" Text="报表_2026_01.xlsx" />
                  <TextBlock Classes="wui-hint" Text="128 KB · 今天 09:12" />
                </StackPanel>
              </ListBoxItem>
            </ListBox>

            <!-- 空列表 / 整列禁用 -->
            <ListBox Classes="wui" Height="148" />
            <ListBox Classes="wui" Height="148" IsEnabled="False">
              <ListBoxItem Content="报表_2026_01.xlsx" />
            </ListBox>
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial List<string> Files { get; set; } =
            [
                "报表_2026_01.xlsx",
                "报表_2026_02.xlsx",
                "日志_2026-11-28.txt",
                "备份.zip"
            ];

            [ObservableProperty]
            public partial int SelectedIndex { get; set; } = 1;

            // 多选时改成 SelectedItems（SelectionMode="Multiple"）
            [ObservableProperty]
            public partial List<string> SelectedFiles { get; set; } = [];
            """,
    };

    private static DemoPage TreeViewPage() => new()
    {
        Category = "数据展示",
        Title = "TreeView 树",
        Description = "原生 TreeView 的 WinUI 外观：32px 行高、圆角 4、悬停高亮、选中淡强调色 + 左侧 3px 强调条；展开箭头 120ms 旋转，16px/级缩进。一页看全：展开 + 选中 / 全部折叠 / 多选 / 空树 / 禁用——节点都能直接点开、点选。",
        CreatePreview = () => Gallery(
            Column(232,
                Variant("展开 + 选中（默认）", TreeDemo("TreeView.axaml"), 224),
                Variant("全部折叠（只剩根节点）", BuildTree(false, false), 224)),
            Column(232,
                Variant("多选（两个节点选中）", BuildTree(true, true, "TreeView.axaml", "Pickers.axaml"), 224),
                Variant("空树（无节点）", EmptyTree(), 224)),
            Column(232,
                Variant("禁用（节点与滚动都不可点）", DisabledTree(), 224))),
        UsageXaml = """
            <StyleInclude Source="avares://NptUiKit/Themes/WinUI/TreeView.axaml" />

            <!-- 普通：TreeView 上挂 wui，子项自动套用；IsExpanded / IsSelected 控制初始状态 -->
            <TreeView Classes="wui">
              <TreeViewItem Classes="wui" Header="源码" IsExpanded="True">
                <TreeViewItem Classes="wui" Header="Controls" />
                <TreeViewItem Classes="wui" Header="Themes" IsSelected="True" />
              </TreeViewItem>
            </TreeView>

            <!-- 多选 / 禁用 / 空树 -->
            <TreeView Classes="wui" SelectionMode="Multiple" />
            <TreeView Classes="wui" IsEnabled="False" />
            <TreeView Classes="wui" />
            """,
        UsageCsharp = """
            var tree = new TreeView { Width = 480, Height = 340 };
            tree.Classes.Add("wui");

            var root = new TreeViewItem { Header = "源码", IsExpanded = true };
            root.Classes.Add("wui");

            var child = new TreeViewItem { Header = "Controls" };
            child.Classes.Add("wui");
            root.Items.Add(child);

            tree.Items.Add(root);

            // 多选：tree.SelectionMode = SelectionMode.Multiple;
            // 禁用：tree.IsEnabled = false;
            """,
    };

    private static DemoPage TableViewPage() => new()
    {
        Category = "数据展示",
        Title = "TableView 自制表格",
        Description = "两段式：上方 2×2 的表格形态矩阵（可编辑 / 只读 / 表头居中 / 空数据），下方是完整视图——可编辑表格（一行一个 TableColumn）加 ProxyBridge 风格的只读连接列表（SortMemberPath、模板列、右键菜单、Ctrl+C、行高 / 字号）。",
        CreatePreview = () => Gallery(
            Column(
                Variant("可编辑 · 排序 / 就地编辑 / 拖列宽", CompactTable(DemoCompactRows(), 196)),
                Variant("空数据 · 仅表头 + 提示", EmptyTable())),
            Column(
                Variant("只读 · 三列不可编辑", CompactTable(DemoCompactRows(), 196, editable: false)),
                Variant("表头居中", CompactTable(DemoCompactRows(), 196, centerHeaders: true))),
            Variant("完整视图 · 可编辑表格 + 只读连接列表", new TableViewDemoView(), 700)),
        UsageXaml = """
            <!-- 一行一个列：Header 是表头文字，Property 是数据属性（自动排序 + 可编辑） -->
            <TableView ItemsSource="{Binding Rows}" Height="260" CanUserResizeColumns="True">
              <TableView.Columns>
                <TableColumn Header="名称" Property="Name" Width="*" />
                <TableColumn Header="类型" Property="Kind" Width="120" />
                <TableColumn Header="大小" Property="Size" Width="110" />
                <TableColumn Header="备注" Property="Note" Width="200" IsReadOnly="True" />
              </TableView.Columns>
            </TableView>

            <!-- 只读表：所有列 IsReadOnly；空数据时只画表头 -->
            <TableView ItemsSource="{Binding Rows}" Height="180" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial List<EditableRow> Rows { get; set; } =
            [
                new() { Name = "报表_2026_01.xlsx", Kind = "表格",  Size = "128 KB", Note = "直接点进来输入" },
                new() { Name = "日志_2026-11-28.txt", Kind = "文本",  Size = "2.4 MB", Note = "点表头排序" },
                new() { Name = "备份.zip",            Kind = "压缩包", Size = "1.8 GB", Note = "拖动分隔条" }
            ];

            // 空数据：把 Rows 换成空集合即可，表头与列宽保持不变
            // Rows = [];
            """
    };

    private static DemoPage TabControlPage() => new()
    {
        Category = "数据展示",
        Title = "TabControl 页签",
        Description = "选中页签下方 3px 强调色下划线。一页看全：2 / 3 / 5 个页签、图标页签、禁用单个页签、整条禁用；页签多时标题栏自动换行。",
        CreatePreview = () => Gallery(
            Column(
                Variant("3 个页签（选中第 1 个）", TabDemo(["概览", "设置", "关于"])),
                Variant("2 个页签（选中第 2 个）", TabDemo(["文件", "日志"], selected: 1)),
                Variant("5 个页签（标题栏换行）", TabDemo(["页签一", "页签二", "页签三", "页签四", "页签五"]))),
            Column(
                Variant("图标页签", TabDemo(["概览", "设置"], icons: true)),
                Variant("禁用第 2 个页签", TabDemo(["概览", "设置", "关于"], disabledIndex: 1)),
                Variant("整条禁用", Dim(TabDemo(["概览", "设置"]))))),
        UsageXaml = """
            <TabControl Classes="wui">
              <TabItem Header="概览" Classes="wui">
                <TextBlock Text="内容" Margin="12" />
              </TabItem>
              <TabItem Header="设置" Classes="wui" IsEnabled="False">
                <TextBlock Text="禁用的页签" Margin="12" />
              </TabItem>
            </TabControl>

            <!-- 页签数量随 Items 变化；标题栏放不下时自动换行 -->
            <TabControl Classes="wui" SelectedIndex="1"> … </TabControl>
            """,
        UsageCsharp = """
            // 页签数量 = Items.Count；SelectedIndex 从 0 开始。
            tabs.SelectedIndex = 1;

            // 单个页签禁用：tabItem.IsEnabled = false;
            // 整条禁用：tabs.IsEnabled = false;
            """,
    };

    private static DemoPage SlidingTabPage() => new()
    {
        Category = "数据展示",
        Title = "SlidingTab 滑动页签",
        Description = "一条 3px 指示条在页签之间滑动（位置 + 宽度 220ms 过渡）；窗口尺寸和字体变化时跟着重新测量，不闪烁。一页看全：指示条贴在左 / 右、长标题（指示条更长）/ 单个页签（覆盖整条），外加可点击切换的四页签交互演示。",
        CreatePreview = () => Gallery(
            Column(
                Variant("3 页签 · 选中第 1 个（指示条在左）", TabDemo(["概览", "设置", "关于"], height: 120)),
                Variant("3 页签 · 选中第 3 个（指示条在右）", TabDemo(["概览", "设置", "关于"], selected: 2, height: 120))),
            Column(
                Variant("2 页签 · 长标题（指示条更长）", TabDemo(["项目与成员", "权限与安全"], height: 120)),
                Variant("单个页签（指示条覆盖整条）", TabDemo(["唯一页签"], height: 120))),
            Variant("交互：点按钮切换页签，看指示条滑过去", SlidingTabInteractive(), 560)),
        UsageXaml = """
            <!-- 用法和普通 TabControl 完全一样：wui 模板里已经带滑动指示条 -->
            <TabControl Classes="wui" Width="520" Height="190">
              <TabItem Header="概览" Classes="wui">
                <TextBlock Text="内容" Margin="12" />
              </TabItem>
              <TabItem Header="详细设置" Classes="wui">
                <TextBlock Text="内容" Margin="12" />
              </TabItem>
              <TabItem Header="日志与诊断" Classes="wui">
                <TextBlock Text="内容" Margin="12" />
              </TabItem>
            </TabControl>
            """,
        UsageCsharp = """
            // 页签切换、键盘左右键、窗口缩放都由 TabControl 自身处理；
            // 滑动指示条在模板里自动测量选中项，不需要 ViewModel 参与。
            tabs.SelectedIndex = (tabs.SelectedIndex + 1) % tabs.Items.Count;
            """,
    };

    private static DemoPage ExpanderPage() => new()
    {
        Category = "数据展示",
        Title = "Expander 折叠面板",
        Description = "头部可点击展开 / 收起，内容区用同一套边框和圆角。一页看全：展开 / 收起 / 禁用（展开·收起两种）/ 带图标的标题 / 内容里放表单控件。",
        CreatePreview = () => Gallery(
            Column(
                Variant("展开（默认）", ExpanderControl("高级选项", "这里是展开后的内容。可以放任意控件。", isExpanded: true)),
                Variant("收起", ExpanderControl("更多设置", "默认收起，点标题栏展开。", isExpanded: false))),
            Column(
                Variant("禁用 + 展开", ExpanderControl("高级选项", "禁用后标题栏不可点，内容保持展开。", true, isEnabled: false)),
                Variant("禁用 + 收起", ExpanderControl("更多设置", "禁用后无法展开。", false, isEnabled: false))),
            Column(
                Variant("带图标的标题", ExpanderControl("高级选项", "Header 里放图标 + 文字，图标跟随主题色。", true, headerContent: IconHeader("高级选项"))),
                Variant("内容里放表单控件", FormExpander()))),
        UsageXaml = """
            <Expander Classes="wui" Header="高级选项" IsExpanded="True">
              <TextBlock Text="展开后的内容" />
            </Expander>

            <Expander Classes="wui" Header="更多设置" IsExpanded="False" />
            <Expander Classes="wui" Header="高级选项" IsExpanded="True" IsEnabled="False" />

            <!-- 带图标：Header 放任意控件 -->
            <Expander Classes="wui" IsExpanded="True">
              <Expander.Header>
                <StackPanel Orientation="Horizontal" Spacing="8">
                  <Border Width="8" Height="8" CornerRadius="4"
                          Background="{DynamicResource Wui.Accent}" />
                  <TextBlock Classes="wui-body" Text="高级选项" />
                </StackPanel>
              </Expander.Header>
              <TextBlock Classes="wui-body" Text="内容" />
            </Expander>
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial bool IsExpanded { get; set; } = true;

            [ObservableProperty]
            public partial bool IsCollapsed { get; set; }
            """,
    };

    private static DemoPage CardAndBadge() => new()
    {
        Category = "数据展示",
        Title = "Card 卡片 / Badge 徽标",
        Description = "卡片用圆角 + 边框 + 阴影分组内容；徽标用于状态标记。一页看全：四种徽标色（灰 / 强调 / 成功 / 危险）、状态列表卡片、标题 + 徽标、卡片内操作按钮。",
        CreatePreview = () => Gallery(
            Column(
                Variant("徽标四态", BadgeMatrix()),
                Variant("卡片 · 标题 + 徽标", TitleBadgeCard())),
            Column(
                Variant("状态列表卡片", JobCard()),
                Variant("卡片 · 操作按钮", ActionCard()))),
        UsageXaml = """
            <Border Classes="wui-card">
              <StackPanel Spacing="10">
                <Border Classes="wui-badge">
                  <TextBlock Text="草稿" />
                </Border>
                <Border Classes="wui-badge accent">
                  <TextBlock Text="进行中" />
                </Border>
                <Border Classes="wui-badge success">
                  <TextBlock Text="成功" />
                </Border>
                <Border Classes="wui-badge danger">
                  <TextBlock Text="失败" />
                </Border>
              </StackPanel>
            </Border>
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial List<JobItem> Jobs { get; set; } =
            [
                new() { Title = "复制任务 · 3 / 26 项", Badge = "进行中", Class = "accent" },
                new() { Title = "校验完成 · BLAKE3",    Badge = "成功",   Class = "success" },
                new() { Title = "移动失败 · 目标被占用", Badge = "失败",   Class = "danger" }
            ];
            """,
    };

    private static DemoPage ProgressBar() => new()
    {
        Category = "数据展示",
        Title = "ProgressBar 进度条",
        Description = "4px 圆角进度条，跟随强调色。一页看全：0 / 35 / 72 / 100% 四种进度、不确定进度（IsIndeterminate 循环动画）、禁用（50%）、无标签的裸进度条。",
        CreatePreview = () => Gallery(
            Column(
                Variant("0% · 未开始", BarRow(0)),
                Variant("35% · 进行中", BarRow(35)),
                Variant("72% · 进行中", BarRow(72)),
                Variant("100% · 完成", BarRow(100))),
            Column(
                Variant("不确定进度（IsIndeterminate）", IndeterminateBar()),
                Variant("禁用（50%）", DisabledBar()),
                Variant("无标签的裸进度条", Bar(72)))),
        UsageXaml = """
            <ProgressBar Classes="wui" Minimum="0" Maximum="100" Value="72" />
            <ProgressBar Classes="wui" IsIndeterminate="True" />
            <ProgressBar Classes="wui" Value="50" IsEnabled="False" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial double Progress { get; set; } = 72;   // 演示里的 72%

            [ObservableProperty]
            public partial bool IsBusy { get; set; }             // true → IsIndeterminate
            """,
    };

    // ---------------------------------------------------------------- 布局

    private static DemoPage CirclePanelPage() => new()
    {
        Category = "数据展示",
        Title = "CirclePanel 环形布局",
        Description = "圆周排布的五种组合：8 / 4 / 12 / 6 个节点、顺时针与逆时针、起始角 -90（正上方）与 0（正右方）；子元素按自身大小居中放在圆周点上。",
        CreatePreview = () =>
        {
            Control Ring(int count, double radius, double chip, double startAngle, bool clockwise, string center)
            {
                var panel = new CirclePanel
                {
                    Radius = radius,
                    StartAngle = startAngle,
                    IsClockwise = clockwise
                };

                for (var i = 0; i < count; i++)
                {
                    var color = LayoutPalette[i % LayoutPalette.Length];
                    panel.Children.Add(PanelChip((i + 1).ToString(), color.Fill, color.Text, chip));
                }

                var layer = new Grid();
                layer.Children.Add(panel);

                if (center.Length > 0)
                {
                    layer.Children.Add(new TextBlock
                    {
                        Text = center,
                        Classes = { "wui-caption" },
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    });
                }

                return Frame(layer, 260, 232);
            }

            var hint = new TextBlock
            {
                Text = "不写 Radius 时自动取 min(宽, 高) / 2；StartAngle -90 是正上方，0 是正右方；IsClockwise 控制编号方向。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("8 节点 · 顺时针", Ring(8, 92, 44, -90, true, "8 个节点")),
                    Variant("8 节点 · 逆时针", Ring(8, 92, 44, -90, false, "逆时针"))),
                Column(
                    Variant("4 节点 · 大色块", Ring(4, 86, 60, -90, true, "")),
                    Variant("12 节点 · 小色块", Ring(12, 94, 34, -90, true, "12"))),
                Column(
                    Variant("起始角 0° · 正右方", Ring(6, 90, 44, 0, true, "")),
                    Variant("半径与起点说明", hint)));
        },
        UsageXaml = """
            <!-- 不写 Radius 时自动取 min(宽, 高) / 2 -->
            <Border Width="260" Height="232">
              <CirclePanel Radius="92" StartAngle="-90" IsClockwise="True">
                <Border Width="44" Height="44" CornerRadius="8"
                        Background="{DynamicResource Wui.Accent}">
                  <TextBlock Text="1" FontSize="20" FontWeight="SemiBold"
                             Foreground="{DynamicResource Wui.OnAccent}"
                             HorizontalAlignment="Center" VerticalAlignment="Center" />
                </Border>
                <!-- 其余节点照写；子元素按自身大小居中放在圆周点上 -->
              </CirclePanel>
            </Border>
            """,
        UsageCsharp = """
            var panel = new CirclePanel
            {
                Radius = 92,         // 省略（NaN）时自动取 min(宽, 高) / 2
                StartAngle = -90,    // -90 = 正上方，0 = 正右方
                IsClockwise = true
            };

            panel.Children.Add(new Border
            {
                Width = 44,
                Height = 44,
                CornerRadius = new CornerRadius(8),
                Background = accentBrush,
                Child = new TextBlock { Text = "1", FontSize = 20 }
            });
            """,
    };


    private static DemoPage HoneycombPanelPage() => new()
    {
        Category = "数据展示",
        Title = "HoneycombPanel 蜂窝布局",
        Description = "六边形网格的五种排法：3 列 / 4 列、稀疏间距、窄容器换行、大单元；奇数行右移半个单元，宽度不够时自动换行。",
        CreatePreview = () =>
        {
            Control Hive(int count, double itemWidth, double itemHeight, double chip, double horizontal, double vertical, double width = 260, double height = 200)
            {
                var panel = new HoneycombPanel
                {
                    ItemWidth = itemWidth,
                    ItemHeight = itemHeight,
                    HorizontalSpacing = horizontal,
                    VerticalSpacing = vertical
                };

                for (var i = 0; i < count; i++)
                {
                    var color = LayoutPalette[i % LayoutPalette.Length];
                    panel.Children.Add(PanelChip((i + 1).ToString(), color.Fill, color.Text, chip));
                }

                return Frame(panel, width, height);
            }

            var hint = new TextBlock
            {
                Text = "行距按 0.75 × 单元高计算，奇数行右移水平步距的一半，正好嵌进上一行的空隙；宽度不够自动换行。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("3 列 · 5 项", Hive(5, 82, 100, 68, 4, 8)),
                    Variant("4 列 · 7 项", Hive(7, 60, 78, 50, 4, 6, height: 160))),
                Column(
                    Variant("稀疏间距", Hive(5, 78, 96, 64, 10, 16)),
                    Variant("窄容器 · 自动换行", Hive(4, 84, 100, 66, 4, 8, width: 190, height: 200))),
                Column(
                    Variant("大单元 · 3 项", Hive(3, 118, 130, 100, 6, 10, height: 240)),
                    Variant("行距与换行", hint)));
        },
        UsageXaml = """
            <!-- 单元 84×100：水平步距 84+4=88；行距 0.75×100+8=83，
                 奇数行再右移 44，正好嵌进上一行的空隙 -->
            <HoneycombPanel Width="260" Height="200"
                            ItemWidth="84" ItemHeight="100"
                            HorizontalSpacing="4" VerticalSpacing="8">
              <Border Width="70" Height="70" CornerRadius="8"
                      Background="{DynamicResource Wui.Success}">
                <TextBlock Text="1" FontSize="20" FontWeight="SemiBold"
                           Foreground="{DynamicResource Wui.OnAccent}"
                           HorizontalAlignment="Center" VerticalAlignment="Center" />
              </Border>
              <!-- 其余项照写；宽度不够时自动换到下一行 -->
            </HoneycombPanel>
            """,
        UsageCsharp = """
            var panel = new HoneycombPanel
            {
                ItemWidth = 84,           // 默认 64
                ItemHeight = 100,         // 默认 72；行距按 0.75 × 单元高计算
                HorizontalSpacing = 4,
                VerticalSpacing = 8
            };

            panel.Children.Add(item);     // 子元素按自身大小居中放进单元
            """,
    };


    private static DemoPage UniformSpacingPanelPage() => new()
    {
        Category = "数据展示",
        Title = "UniformSpacingPanel 等距布局",
        Description = "等间距排布的几种组合：水平 / 垂直、换行 / 不换行、不同 ItemSpacing 与 LineSpacing、宽高不一的块；一行放不下时自动换行。",
        CreatePreview = () =>
        {
            Control Blocks(double itemSpacing, double lineSpacing, bool wrap, Orientation orientation,
                (double Width, double Height)[] sizes, double height = 120)
            {
                var panel = new UniformSpacingPanel
                {
                    Orientation = orientation,
                    ItemSpacing = itemSpacing,
                    LineSpacing = lineSpacing,
                    Wrap = wrap,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                for (var i = 0; i < sizes.Length; i++)
                {
                    var color = BlockPalette[i % BlockPalette.Length];
                    panel.Children.Add(PanelBlock(
                        (i + 1).ToString(), color.Fill, color.Text, sizes[i].Width, sizes[i].Height, 14));
                }

                return Frame(panel, 260, height);
            }

            var hint = new TextBlock
            {
                Text = "ItemSpacing 是同一行相邻元素的间距，LineSpacing 是行距；Orientation=Vertical 时按高度换列。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            var even = new[] { (56d, 36d), (56, 36), (56, 36), (56, 36), (56, 36), (56, 36) };
            var mixed = new[] { (70d, 30d), (46, 46), (60, 34), (84, 40), (52, 50) };

            return Gallery(
                Column(
                    Variant("水平 · 间距 10 / 行距 12", Blocks(10, 12, true, Orientation.Horizontal, even, 100)),
                    Variant("不换行 · 只排一行", Blocks(10, 12, false, Orientation.Horizontal, even[..4], 80)),
                    Variant("自定义间距 20 / 24", Blocks(20, 24, true, Orientation.Horizontal, even, 140))),
                Column(
                    Variant("宽高不一 · 保留自身尺寸", Blocks(8, 10, true, Orientation.Horizontal, mixed, 160)),
                    Variant("垂直方向 · 按高度换列", Blocks(8, 14, true, Orientation.Vertical, even[..4], 150))),
                Column(
                    Variant("间距规则", hint)));
        },
        UsageXaml = """
            <UniformSpacingPanel ItemSpacing="10" LineSpacing="12" Wrap="True">
              <Border Width="56" Height="36" CornerRadius="8"
                      Background="{DynamicResource Wui.Accent}" />
              <!-- 其余块照写；一行放不下时自动换到下一行 -->
            </UniformSpacingPanel>

            <!-- 垂直方向：按高度换列 -->
            <UniformSpacingPanel Orientation="Vertical"
                                 ItemSpacing="8" LineSpacing="14" Wrap="True" />
            """,
        UsageCsharp = """
            var panel = new UniformSpacingPanel
            {
                Orientation = Orientation.Horizontal,   // Vertical 时按高度换列
                ItemSpacing = 10,                      // 同一行相邻元素间距
                LineSpacing = 12,                      // 行距
                Wrap = true                            // false 时只排一行
            };

            panel.Children.Add(block);                 // 子元素保留自身宽高
            """,
    };


    private static DemoPage WaterfallPanelPage() => new()
    {
        Category = "数据展示",
        Title = "WaterfallPanel 瀑布流",
        Description = "瀑布流的几种配置：自动列数 / 固定 2 列 / 固定 4 列、不同列间距与行间距；高度不一的卡片按最短列优先落位。",
        CreatePreview = () =>
        {
            Border Card(int number, string fillKey, string textKey, double height)
            {
                var label = new TextBlock
                {
                    Text = number.ToString("00"),
                    FontSize = 16,
                    FontWeight = FontWeight.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                label.Bind(TextBlock.ForegroundProperty, label.GetResourceObservable(textKey).ToBinding());

                var card = new Border
                {
                    Height = height,
                    CornerRadius = new CornerRadius(6),
                    Child = label
                };
                card.Bind(Border.BackgroundProperty, card.GetResourceObservable(fillKey).ToBinding());
                return card;
            }

            Control Fall(int columns, double minColumnWidth, double columnSpacing, double rowSpacing,
                double[] heights, double height = 220)
            {
                var panel = new WaterfallPanel
                {
                    Columns = columns,
                    MinColumnWidth = minColumnWidth,
                    ColumnSpacing = columnSpacing,
                    RowSpacing = rowSpacing,
                    VerticalAlignment = VerticalAlignment.Top
                };

                for (var i = 0; i < heights.Length; i++)
                {
                    var color = BlockPalette[i % BlockPalette.Length];
                    panel.Children.Add(Card(i + 1, color.Fill, color.Text, heights[i]));
                }

                return Frame(panel, 260, height);
            }

            var hint = new TextBlock
            {
                Text = "卡片高度决定落点：每次都补进当前最矮的列，所以最后各列高度接近；Columns=0 时按 MinColumnWidth 自动算列数。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("自动列数 · 3 列", Fall(0, 78, 8, 8, [70, 90, 60, 80, 100, 75])),
                    Variant("固定 2 列", Fall(2, 78, 10, 10, [70, 90, 60, 80, 50]))),
                Column(
                    Variant("固定 4 列 · 高密度", Fall(4, 50, 6, 6, [46, 60, 40, 54, 50, 62, 44, 58], 160)),
                    Variant("列间距 16 / 行距 8", Fall(0, 70, 16, 8, [70, 90, 60, 80, 100, 75]))),
                Column(
                    Variant("单列 · 按顺序堆叠", Fall(1, 50, 0, 10, [50, 60, 70])),
                    Variant("落位规则", hint)));
        },
        UsageXaml = """
            <WaterfallPanel Width="680" Columns="0" MinColumnWidth="180"
                            ColumnSpacing="12" RowSpacing="12">
              <Border Height="120" CornerRadius="8"
                      Background="{DynamicResource Wui.Accent}">
                <TextBlock Text="01" FontSize="26" FontWeight="SemiBold"
                           Foreground="{DynamicResource Wui.OnAccent}" Margin="14,8" />
              </Border>
              <!-- 其余卡片照写；高度不同，自动补进当前最矮的列 -->
            </WaterfallPanel>
            """,
        UsageCsharp = """
            var panel = new WaterfallPanel
            {
                Columns = 0,              // 0 = 按最小列宽自动算列数
                MinColumnWidth = 180,
                ColumnSpacing = 12,
                RowSpacing = 12
            };

            panel.Children.Add(card);     // 卡片高度决定瀑布流的落点
            """,
    };


    // ---------------------------------------------------------------- 反馈

    private static DemoPage ToolTipsDemo() => new()
    {
        Category = "反馈",
        Title = "ToolTip 提示",
        Description = "悬停浮层的几种用法：按钮 / 输入框 / 纯图标按钮、长文本、指定方向（右 / 下）；浮层只在悬停或聚焦时出现。",
        CreatePreview = () =>
        {
            Button TipButton(string text, string tip, PlacementMode placement = PlacementMode.Bottom)
            {
                var button = Btn(text, "wui");
                Avalonia.Controls.ToolTip.SetTip(button, tip);
                Avalonia.Controls.ToolTip.SetPlacement(button, placement);
                return button;
            }

            var input = new TextBox { Text = "输入框也有提示" };
            input.Classes.Add("wui");
            Avalonia.Controls.ToolTip.SetTip(input, "聚焦或悬停时显示提示");

            var icon = Btn("?", "wui", "subtle");
            icon.Width = 32;
            Avalonia.Controls.ToolTip.SetTip(icon, "帮助");

            var note = new TextBlock
            {
                Text = "提示浮层只在悬停 / 聚焦时出现，静态截图里看不到；运行 demo 把鼠标移上去即可。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("按钮 · 默认下方", TipButton("悬停我看提示", "这里是按钮的提示文字")),
                    Variant("纯图标按钮", icon),
                    Variant("长文本提示", TipButton("长提示", "这是一段比较长的提示文字，用来演示浮层会自动换行，并且在窗口边缘时自动翻转方向。"))),
                Column(
                    Variant("输入框提示", input),
                    Variant("提示在右侧", TipButton("右侧提示", "浮层出现在按钮右边", PlacementMode.Right))),
                Column(
                    Variant("提示在下方", TipButton("下方提示", "浮层出现在按钮下方", PlacementMode.Bottom)),
                    Variant("出现方式", note)));
        },
        UsageXaml = """
            <Button Classes="wui accent"
                    Content="悬停我看提示"
                    ToolTip.Tip="这里是按钮的提示文字" />

            <!-- 指定浮层方向 -->
            <Button Classes="wui"
                    Content="右侧提示"
                    ToolTip.Tip="浮层出现在按钮右边"
                    ToolTip.Placement="Right" />
            """,
        UsageCsharp = """
            ToolTip.SetTip(button, "这里是按钮的提示文字");
            ToolTip.SetPlacement(button, PlacementMode.Right);
            """,
    };



    private static DemoPage ConfettiCannonPage() => new()
    {
        Category = "反馈",
        Title = "ConfettiCannon 彩带粒子",
        Description = "彩带粒子的几种喷射参数：标准、窄角度高初速、低重力、自定义配色、高粒子数；受重力下落、旋转、渐隐，落完 timer 自动停。",
        CreatePreview = () =>
        {
            Control Party(int count, double velocity, double angle, double spread, double gravity, double lifetime,
                IReadOnlyList<Color>? colors = null)
            {
                var cannon = new ConfettiCannon
                {
                    ParticleCount = count,
                    StartVelocity = velocity,
                    Angle = angle,
                    Spread = spread,
                    Gravity = gravity,
                    Lifetime = lifetime
                };

                if (colors is not null)
                    cannon.Colors = colors;

                var fire = Btn("发射彩带", "wui", "accent");
                fire.HorizontalAlignment = HorizontalAlignment.Center;
                fire.VerticalAlignment = VerticalAlignment.Bottom;
                fire.Margin = new Thickness(0, 0, 0, 14);
                fire.Classes.Add("sm");
                fire.Click += (_, _) => cannon.Fire();

                var layer = new Grid();
                layer.Children.Add(cannon);
                layer.Children.Add(fire);

                var card = new Border
                {
                    Classes = { "wui-card" },
                    Width = 260,
                    Height = 200,
                    Padding = new Thickness(0),
                    ClipToBounds = true,
                    Child = layer
                };

                // 进页面自动放一次：等布局给出接近最终的宽高后再发射，
                // 连续补几发让静态截图里也能看到散开的粒子（手动点按钮会再追加）
                var fired = false;

                void TryFire(int attempt)
                {
                    if (fired)
                        return;

                    if (cannon.Bounds.Width >= 200 && cannon.Bounds.Height >= 150)
                    {
                        fired = true;
                        cannon.Fire();

                        for (var i = 1; i <= 3; i++)
                            DispatcherTimer.RunOnce(cannon.Fire, TimeSpan.FromMilliseconds(i * 120));

                        return;
                    }

                    if (attempt < 20)
                        DispatcherTimer.RunOnce(() => TryFire(attempt + 1), TimeSpan.FromMilliseconds(30));
                }

                card.AttachedToVisualTree += (_, _) =>
                    DispatcherTimer.RunOnce(() => TryFire(0), TimeSpan.FromMilliseconds(10));

                return card;
            }

            var note = new TextBlock
            {
                Text = "点「发射彩带」或进页面时自动喷一次；粒子受重力下落、旋转、渐隐，落完 timer 自动停，可重复发射。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            var palette = new[]
            {
                Color.Parse("#FF5A5F"),
                Color.Parse("#FFB400"),
                Color.Parse("#2ECC71"),
                Color.Parse("#3B82F6"),
                Color.Parse("#A855F7")
            };

            return Gallery(
                Column(
                    Variant("标准 · 90° 向上", Party(120, 640, 90, 58, 980, 2.4)),
                    Variant("窄角度 · 高初速", Party(70, 880, 90, 20, 980, 2.0))),
                Column(
                    Variant("低重力 · 慢慢落下", Party(90, 520, 90, 70, 260, 3.0)),
                    Variant("自定义配色", Party(110, 680, 90, 65, 900, 2.4, palette))),
                Column(
                    Variant("高粒子数 · 200", Party(200, 720, 90, 75, 980, 2.6)),
                    Variant("参数说明", note)));
        },
        UsageXaml = """
            <Border Classes="wui-card" Width="520" Height="300" ClipToBounds="True">
              <Grid>
                <kit:ConfettiCannon x:Name="Cannon"
                                    ParticleCount="120"
                                    StartVelocity="640"
                                    Angle="90"
                                    Spread="58"
                                    Gravity="980"
                                    Lifetime="2.4" />
                <Button Classes="wui accent" Content="发射彩带"
                        HorizontalAlignment="Center" VerticalAlignment="Bottom"
                        Margin="0,0,0,20"
                        Click="OnFire" />
              </Grid>
            </Border>
            """,
        UsageCsharp = """
            private void OnFire(object? sender, RoutedEventArgs e) => Cannon.Fire();

            // 也可以完全用代码创建：
            var cannon = new ConfettiCannon
            {
                ParticleCount = 120,   // 1~300，默认 80
                StartVelocity = 640,   // px/s
                Angle = 90,            // 90 = 正上方
                Spread = 58,           // 角度抖动
                Gravity = 980,         // px/s²
                Lifetime = 2.4         // 秒
            };
            cannon.Colors = [Color.Parse("#FF5A5F"), Color.Parse("#FFB400")];
            cannon.Fire();
            """,
    };


    private static DemoPage DialogPage() => new()
    {
        Category = "反馈",
        Title = "Dialog 对话框",
        Description = "对话框的几种入口：双按钮确认框、单按钮信息框 / 错误框（MessageBox），以及返回值；弹层是交互的，点按钮才会出现。",
        CreatePreview = () =>
        {
            var host = new Grid { MinHeight = 300, HorizontalAlignment = HorizontalAlignment.Stretch };

            var result = new TextBlock
            {
                Text = "确认框的返回值会显示在这里。",
                TextWrapping = TextWrapping.Wrap,
                Classes = { "wui-hint" }
            };

            var confirm = new Dialog
            {
                Title = "删除这个文件？",
                Content = new TextBlock
                {
                    Text = "「报表_2026_01.xlsx」删除后无法恢复。",
                    TextWrapping = TextWrapping.Wrap,
                    Classes = { "wui-body" }
                },
                PrimaryButtonText = "删除",
                SecondaryButtonText = "取消",
                CloseOnMaskClick = true,
                IsPrimaryDefault = true
            };

            var choice = string.Empty;

            confirm.PrimaryClicked += (_, _) => choice = "确定";
            confirm.SecondaryClicked += (_, _) => choice = "取消";
            confirm.Closed += (_, _) =>
            {
                result.Text = string.IsNullOrEmpty(choice)
                    ? "确认框返回值：false（ESC 或点遮罩关闭）"
                    : $"确认框返回值：{(choice == "确定" ? "true" : "false")}（{choice}）";
            };

            var confirmButton = Btn("打开确认框", "wui", "accent");
            confirmButton.Click += (_, _) =>
            {
                choice = string.Empty;
                result.Text = "等待选择…";
                confirm.IsOpen = true;
            };

            var infoButton = Btn("打开信息框", "wui");
            infoButton.Click += async (_, _) =>
            {
                if (TopLevel.GetTopLevel(host) is Window owner)
                    await MessageBox.ShowInfoAsync(owner, "操作完成", "设置已保存，新的外观已经生效。");
            };

            var errorButton = Btn("打开错误框", "wui", "danger");
            errorButton.Click += async (_, _) =>
            {
                if (TopLevel.GetTopLevel(host) is Window owner)
                    await MessageBox.ShowErrorAsync(owner, "保存失败", "无法写入目标文件夹，请检查权限后重试。");
            };

            var note = new TextBlock
            {
                Text = "弹层是交互的：点按钮才出现，静态截图里看不到。确认框支持 ESC / 点遮罩关闭，焦点默认在 Primary。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            var gallery = Gallery(
                Column(
                    Variant("双按钮确认框", confirmButton),
                    Variant("单按钮信息框", infoButton)),
                Column(
                    Variant("单按钮错误框", errorButton),
                    Variant("返回值", result)),
                Column(
                    Variant("交互说明", note)));

            host.Children.Add(gallery);

            // Dialog 是页面最外层 Grid 的最后一个子元素：自带遮罩，铺满父容器
            host.Children.Add(confirm);

            return host;
        },
        UsageXaml = """
            <!-- 放在页面最外层 Grid 的最后一个子元素：自带遮罩，铺满父容器 -->
            <Grid>
              <StackPanel Spacing="12">
                <StackPanel Orientation="Horizontal" Spacing="8">
                  <Button Classes="wui accent" Content="打开确认框" Click="OnConfirm" />
                  <Button Classes="wui" Content="打开信息框" Click="OnInfo" />
                  <Button Classes="wui danger" Content="打开错误框" Click="OnError" />
                </StackPanel>
                <TextBlock x:Name="Result" Classes="wui-hint"
                           Text="确认框的返回值会显示在这里。" />
              </StackPanel>

              <Dialog x:Name="ConfirmDialog"
                      Title="删除这个文件？"
                      PrimaryButtonText="删除"
                      SecondaryButtonText="取消"
                      CloseOnMaskClick="True"
                      IsPrimaryDefault="True">
                <TextBlock Classes="wui-body"
                           Text="删除后无法恢复。"
                           TextWrapping="Wrap" />
              </Dialog>
            </Grid>

            <!-- 单按钮的信息框/错误框不用自己摆 Dialog，MessageBox 一行调用 -->
            <Button Classes="wui" Content="打开信息框" Click="OnInfo" />
            """,
        UsageCsharp = """
            // 方式一：直接摆一个 Dialog（IsOpen 可以双向绑定到 ViewModel）
            ConfirmDialog.PrimaryClicked += (_, _) => Result.Text = "确定";
            ConfirmDialog.SecondaryClicked += (_, _) => Result.Text = "取消";
            ConfirmDialog.IsOpen = true;

            // 也可以用命令代替事件
            ConfirmDialog.PrimaryCommand = new RelayCommand(DeleteFile);

            // 方式二：MessageBox（内部把 Dialog 挂到窗口覆盖层，await 直接拿结果）
            // 在控件里取窗口：var owner = TopLevel.GetTopLevel(this) as Window;
            var ok = await MessageBox.ShowAsync(owner, "删除文件", "确定要删除吗？", "删除", "取消");
            Result.Text = ok ? "确定" : "取消";
            await MessageBox.ShowInfoAsync(owner, "操作完成", "设置已保存。");
            await MessageBox.ShowErrorAsync(owner, "保存失败", "无法写入目标文件夹，请检查权限。");
            """
    };


    private static DemoPage MessagePage()
    {
        var service = new MessageService();

        Button Button(string text, Action action)
        {
            var button = new Button
            {
                Content = text,
                Classes = { "wui" },
                Padding = new Thickness(14, 6),
                Margin = new Thickness(0, 0, 8, 0)
            };
            button.Click += (_, _) => action();
            return button;
        }

        var buttons = new WrapPanel
        {
            Children =
            {
                Button("普通消息", () => service.Show("这是一条消息提示")),
                Button("成功", () => service.Success("操作成功")),
                Button("警告", () => service.Warning("注意：剩余空间不足")),
                Button("错误", () => service.Error("复制失败，请重试")),
                Button("可关闭", () => service.Success("已保存，可手动关闭", showClose: true)),
                Button("不自动关闭", () => service.Warning("这条不会自动消失", duration: 0, showClose: true)),
                Button("关闭全部", service.CloseAll)
            }
        };

        var stage = new Border
        {
            Height = 260,
            Margin = new Thickness(0, 16, 0, 0),
            CornerRadius = new CornerRadius(8),
            Background = new SolidColorBrush(Color.Parse("#0D000000")),
            BorderBrush = new SolidColorBrush(Color.Parse("#14000000")),
            BorderThickness = new Thickness(1),
            Child = new TextBlock
            {
                Text = "点上面的按钮，消息会从页面顶部居中弹出并自动消失",
                Classes = { "wui-hint" },
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };

        var host = new MessageHost { ItemsSource = service.Items };

        var grid = new Grid
        {
            Height = 320,
            RowDefinitions = new RowDefinitions("Auto,*"),
            Children =
            {
                buttons,
                stage,
                host
            }
        };

        Grid.SetRow(stage, 1);
        Grid.SetRow(host, 1);

        // 截图模式：自动弹两条，方便出文档图（正常运行时不受影响）
        if (Environment.GetEnvironmentVariable("NPT_MESSAGE") is { Length: > 0 })
        {
            Dispatcher.UIThread.Post(() =>
            {
                service.Info("这是一条消息提示", duration: 0);
                service.Success("操作成功", duration: 0, showClose: true);
            }, DispatcherPriority.Loaded);
        }

        return new DemoPage
        {
            Category = "反馈",
            Title = "Message 消息提示",
            Description = "参考 Element UI 的顶部居中全局消息：信息 / 成功 / 警告 / 错误，自动消失、可手动关闭、可堆叠、closeAll 一次清空。",
            CreatePreview = () => grid,
            UsageXaml = """
                <Grid>
                  <!-- 放在页面最外层 Grid 的最后一个子元素，盖在页面顶部中央 -->
                  <kit:MessageHost ItemsSource="{Binding Messages.Items}" />
                </Grid>
                """,
            UsageCsharp = """
                var messages = new MessageService();
                Messages = messages;

                messages.Show("这是一条消息提示");
                messages.Success("操作成功");
                messages.Warning("剩余空间不足", duration: 5);
                messages.Error("复制失败", duration: 0, showClose: true);

                // 手动关闭单条 / 一次清空全部
                var item = messages.Info("处理中…", duration: 0);
                if (item is not null) messages.Close(item);
                messages.CloseAll();
                """
        };
    }

    private static DemoPage InfoBarPage() => new()
    {
        Category = "反馈",
        Title = "InfoBar 信息条",
        Description = "四态信息条（信息 / 成功 / 警告 / 错误）、带操作按钮、可关闭、只有正文、以及关闭后重新展开，都在这一页。",
        CreatePreview = () =>
        {
            InfoBar Make(InfoBarSeverity severity, string? title, string message, bool closable = false, Control? action = null) => new()
            {
                Width = 260,
                Severity = severity,
                Title = title,
                Message = message,
                IsClosable = closable,
                Action = action
            };

            var closable = Make(
                InfoBarSeverity.Info,
                "新功能提示",
                "这一条可以点右侧 × 关闭。",
                closable: true);

            var reopen = Btn("重新展开", "wui");
            reopen.Classes.Add("sm");
            reopen.Click += (_, _) => closable.IsOpen = true;

            var hint = new TextBlock
            {
                Text = "出现时 180ms 展开淡入，关闭反向播完才隐藏；多条直接放进 StackPanel 自然堆叠。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("信息 Info", Make(InfoBarSeverity.Info, "有可用更新", "nptuikit 0.4.0 已发布。")),
                    Variant("成功 Success", Make(InfoBarSeverity.Success, null, "草稿已保存到「我的文档」。" ))),
                Column(
                    Variant("警告 Warning + 操作", Make(
                        InfoBarSeverity.Warning,
                        "存储空间不足",
                        "剩余 120 MB。",
                        action: Btn("详情", "wui", "sm"))),
                    Variant("错误 Error + 操作", Make(
                        InfoBarSeverity.Error,
                        "同步失败",
                        "无法连接服务器。",
                        action: Btn("重试", "wui", "sm")))),
                Column(
                    Variant("可关闭 · 点 × 收起", new StackPanel
                    {
                        Spacing = 8,
                        Children = { closable, reopen }
                    }),
                    Variant("仅正文 · 没有标题", Make(InfoBarSeverity.Info, null, "这一条只有正文，标题区域自动收起。")),
                    Variant("动画与堆叠", hint)));
        },
        UsageXaml = """
            <StackPanel Spacing="8">
              <InfoBar Severity="Info"
                       Title="有可用更新"
                       Message="nptuikit 0.4.0 已发布：InfoBar、Shimmer、Tag、UniformGrid 四个新控件。" />

              <!-- 只有正文，不占标题的位置 -->
              <InfoBar Severity="Success"
                       Message="草稿已保存到「我的文档 / 报表」。" />

              <!-- 右侧操作区用 InfoBar.Action 内容槽，按钮建议 wui + sm -->
              <InfoBar Severity="Warning"
                       Title="存储空间不足"
                       Message="剩余 120 MB，继续导入可能失败。">
                <InfoBar.Action>
                  <Button Classes="wui sm" Content="查看详情" />
                </InfoBar.Action>
              </InfoBar>

              <!-- 可关闭：点 × 把 IsOpen 置 false，淡出播完才隐藏（可双向绑定） -->
              <InfoBar Severity="Info"
                       IsClosable="True"
                       IsOpen="{Binding IsTipOpen, Mode=TwoWay}"
                       Title="新功能提示"
                       Message="这一条可以手动关闭。" />
            </StackPanel>
            """,
        UsageCsharp = """
            // 1. 直接创建：Severity / Title / Message / IsClosable / ShowIcon
            var detail = new Button { Content = "查看详情" };
            detail.Classes.AddRange(["wui", "sm"]);

            var bar = new InfoBar
            {
                Severity = InfoBarSeverity.Warning,
                Title = "存储空间不足",
                Message = "剩余 120 MB，继续导入可能失败。",
                Action = detail,     // 右侧操作区，不放就自动收掉
                IsClosable = true,   // 右侧出现关闭按钮
                ShowIcon = true      // 左侧状态图标
            };

            // 2. MVVM：Severity 和 IsOpen 都能绑定（IsOpen 默认 TwoWay）
            [ObservableProperty]
            public partial InfoBarSeverity Severity { get; set; } = InfoBarSeverity.Warning;

            [ObservableProperty]
            public partial bool IsTipOpen { get; set; } = true;

            // 点关闭按钮 = IsOpen 置 false；也可以在 VM 里主动收起 / 再展开
            IsTipOpen = false;   // 180ms 淡出结束后隐藏
            IsTipOpen = true;    // 重新展开，再播一次出现动画
            """,
    };


    private static DemoPage SearchBarPage() => new()
    {
        Category = "输入",
        Title = "SearchBar 搜索框",
        Description = "32px 高、左侧放大镜、右侧清除按钮（有文字才淡入）；回车触发 Search。占位符 / 有文字（清除按钮）/ 禁用 / 无清除按钮 / 窄宽度 / 长占位符 / 整列宽度 / 回车搜索演示八种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("占位符（空内容）", SearchBarControl("搜索文件、设置或帮助…")),
                Variant("有文字（清除按钮淡入）", SearchBarControl("搜索文件、设置或帮助…", text: "季度报告")),
                Variant("回车搜索演示", SearchDemo())),
            Column(
                Variant("禁用", SearchBarControl("搜索不可用", isEnabled: false)),
                Variant("无清除按钮", SearchBarControl("这里不会出现清除按钮", showClear: false)),
                Variant("窄宽度 200", NarrowSearchBar())),
            Column(
                Variant("长占位符", SearchBarControl("搜索文件、设置、帮助或团队成员的名字…")),
                Variant("整列宽度", StretchSearchBar()))),
        UsageXaml = """
            <SearchBar Width="260"
                       PlaceholderText="搜索文件、设置或帮助…"
                       Text="{Binding Keyword, Mode=TwoWay}" />

            <!-- 有文字时右侧清除按钮才淡入；不想要就关掉 -->
            <SearchBar PlaceholderText="搜索…" ShowClearButton="False" />

            <!-- 也可以直接用命令代替事件 -->
            <SearchBar PlaceholderText="搜索…"
                       Text="{Binding Keyword, Mode=TwoWay}"
                       SearchCommand="{Binding SearchCommand}" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial string Keyword { get; set; } = string.Empty;

            [ObservableProperty]
            public partial string ResultText { get; set; } = "回车后结果显示在这里";

            // 回车触发（参数是当前文本）；清除按钮清空后会把焦点还给输入框
            bar.Search += (_, text) => ResultText = $"搜索：{text}";

            // 不想监听事件时，也可以绑 SearchCommand（参数仍是当前文本）
            [RelayCommand]
            private void Search(string text) => ResultText = $"搜索：{text}";
            """,
    };

    private static SearchBar SearchBarControl(
        string placeholder,
        string text = "",
        bool showClear = true,
        bool isEnabled = true)
    {
        return new SearchBar
        {
            Width = 260,
            PlaceholderText = placeholder,
            Text = text,
            ShowClearButton = showClear,
            IsEnabled = isEnabled
        };
    }

    private static SearchBar NarrowSearchBar()
    {
        var bar = SearchBarControl("搜索");
        bar.Width = 200;
        return bar;
    }

    /// <summary>默认就是整列宽度（不写 Width 时 Stretch）。</summary>
    private static SearchBar StretchSearchBar()
    {
        var bar = SearchBarControl("整列宽度，随容器伸缩");
        bar.Width = double.NaN;
        bar.HorizontalAlignment = HorizontalAlignment.Stretch;
        return bar;
    }

    /// <summary>输入 → 回车 → 结果回显。</summary>
    private static Control SearchDemo()
    {
        var result = new TextBlock
        {
            Text = "回车后结果显示在这里",
            Classes = { "wui-caption" }
        };

        var bar = SearchBarControl("试试输入「预算」再回车");
        bar.Search += (_, text) => result.Text = string.IsNullOrWhiteSpace(text)
            ? "回车后结果显示在这里"
            : $"搜索：{text}";

        return new StackPanel
        {
            Spacing = 8,
            Children = { bar, result }
        };
    }

    private static DemoPage ToggleBlockPage() => new()
    {
        Category = "输入",
        Title = "ToggleBlock 可选卡片",
        Description = "整卡可点、Space/Enter 可切；选中显示强调色描边 + 6% 强调底色 + 右上角对勾（120ms 淡入缩放）。未选中 / 已选中 / 无图标 / 禁用（选中与未选）/ 聚焦 / 无描述 / 长描述 / 单选组 九种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("未选中", Card("性能优先", "只备份源码与配置，跳过缓存和构建产物。", BoltIcon, false)),
                Variant("已选中", Card("标准保护", "每日增量备份，保留最近 30 天。", ShieldIcon, true)),
                Variant("无图标", Card("手动备份", "只在点击「立即备份」时执行一次。", null, false))),
            Column(
                Variant("禁用 · 未选中", Card("长期归档", "每月完整快照，保留一年。", DiamondIcon, false, isEnabled: false)),
                Variant("禁用 · 已选中", Card("标准保护", "每日增量备份，保留最近 30 天。", ShieldIcon, true, isEnabled: false)),
                Variant("聚焦（自动获得焦点）", Focused(Card("tab 进来有焦点框", "整卡可点，键盘 Space / Enter 也能切。", null, false)))),
            Column(
                Variant("无描述（只有标题）", Card("纯标题卡片", null, null, true)),
                Variant("长描述自动换行", Card(
                    "冷备份",
                    "手动触发，写入外部存储后自动校验一次完整性，适合归档不常改动的项目。",
                    ShieldIcon,
                    false)),
                Variant("单选组（互斥 + 回显）", SingleChoiceCards()))),
        UsageXaml = """
            <!-- 单张卡片：IsChecked 双向绑定 -->
            <ToggleBlock Title="标准保护"
                         Description="每日增量备份，保留最近 30 天。"
                         IsChecked="{Binding IsStandard, Mode=TwoWay}" />

            <!-- 带图标（24 viewBox 的 Geometry） -->
            <ToggleBlock Title="性能优先"
                         Description="只备份源码与配置。"
                         Icon="{StaticResource BoltIcon}"
                         IsChecked="{Binding IsFast, Mode=TwoWay}" />

            <!-- 禁用 -->
            <ToggleBlock Title="长期归档" IsEnabled="False"
                         IsChecked="{Binding IsArchive, Mode=TwoWay}" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial bool IsStandard { get; set; } = true;

            [ObservableProperty]
            public partial bool IsFast { get; set; }

            // 单选：任意一张选中后，把同组其余卡片关掉
            private void OnCardChanged(object? sender, RoutedEventArgs e)
            {
                if (sender is not ToggleBlock { IsChecked: true } selected)
                    return;

                foreach (var card in Cards)
                {
                    if (!ReferenceEquals(card, selected))
                        card.IsChecked = false;
                }
            }
            """,
    };

    private const string ShieldIcon = "M12,2 L20,5.5 V12 C20,16.5 16.7,20.4 12,22 C7.3,20.4 4,16.5 4,12 V5.5 Z";
    private const string BoltIcon = "M13,2 L4,14 H10 L9,22 L20,9 H13 Z";
    private const string DiamondIcon = "M12,2 L22,12 L12,22 L2,12 Z";

    private static ToggleBlock Card(
        string title,
        string? description,
        string? icon = null,
        bool isChecked = false,
        bool isEnabled = true)
    {
        var card = new ToggleBlock
        {
            Title = title,
            Description = description,
            IsChecked = isChecked,
            IsEnabled = isEnabled,
            Width = 260
        };

        if (icon is not null)
            card.Icon = Geometry.Parse(icon);

        return card;
    }

    /// <summary>两张卡片的单选组：点中一张自动取消另一张，再点当前卡可取消。</summary>
    private static Control SingleChoiceCards()
    {
        var status = new TextBlock { Classes = { "wui-caption" } };
        var standard = Card("标准保护", "每日增量备份，保留 30 天。", ShieldIcon, true);
        var fast = Card("性能优先", "只备份源码与配置。", BoltIcon, false);

        void Refresh() =>
            status.Text = $"当前：{new[] { standard, fast }.FirstOrDefault(card => card.IsChecked == true)?.Title ?? "未选择"}";

        foreach (var card in new[] { standard, fast })
        {
            card.IsCheckedChanged += (_, _) =>
            {
                if (card.IsChecked == true)
                {
                    foreach (var other in new[] { standard, fast })
                    {
                        if (!ReferenceEquals(other, card))
                            other.IsChecked = false;
                    }
                }

                Refresh();
            };
        }

        Refresh();

        return new StackPanel
        {
            Spacing = 8,
            Children = { standard, fast, status }
        };
    }

    private static DemoPage DateTimePickersPage() => new()
    {
        Category = "输入",
        Title = "DatePicker 日期时间",
        Description = "原生 DatePicker / TimePicker / CalendarDatePicker 的 WinUI 外观：32px 高、圆角 4、ControlFill 底 + ControlBorder 边；弹出层 Layer 底、圆角 8、卡片阴影。已选 / 占位符 / 只显示年月 / 禁用（日期与时间）/ 带秒 / 内嵌日历 九种形态都在这一页。",
        CreatePreview = () => Gallery(
            Column(
                Variant("DatePicker 已选日期", DateField(new DateTime(2026, 11, 29))),
                Variant("DatePicker 只显示年月（隐藏日）", MonthYearField()),
                Variant("TimePicker 已选 14:30", TimeField(new TimeSpan(14, 30, 0)))),
            Column(
                Variant("CalendarDatePicker 占位符", CalendarField(null, "选择日期")),
                Variant("CalendarDatePicker 已选", CalendarField(new DateTime(2026, 11, 29), "选择日期")),
                Variant("DatePicker 禁用", DisabledDateField())),
            Column(
                Variant("TimePicker 禁用", TimeField(new TimeSpan(9, 0, 0), isEnabled: false)),
                Variant("TimePicker 带秒（UseSeconds）", TimeFieldWithSeconds()),
                Variant("内嵌日历（可直接点一天）", CalendarPreview()))),
        UsageXaml = """
            <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Pickers.axaml" />

            <DatePicker Classes="wui" SelectedDate="{Binding DueDate, Mode=TwoWay}" />
            <DatePicker Classes="wui" DayVisible="False" />          <!-- 只要年月 -->
            <DatePicker Classes="wui" IsEnabled="False" />

            <TimePicker Classes="wui" SelectedTime="{Binding AlarmTime, Mode=TwoWay}" />
            <TimePicker Classes="wui" UseSeconds="True" />            <!-- 多一列秒 -->

            <CalendarDatePicker Classes="wui" SelectedDate="{Binding DueDate, Mode=TwoWay}"
                                PlaceholderText="选择日期" />
            <Calendar Classes="wui" SelectedDate="{Binding DueDate, Mode=TwoWay}" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial DateTimeOffset? DueDate { get; set; } = new(2026, 11, 29, 0, 0, 0, TimeSpan.Zero);

            [ObservableProperty]
            public partial TimeSpan? AlarmTime { get; set; } = new(14, 30, 0);

            // CalendarDatePicker / Calendar 之间可以互相同步选中日
            calendarPicker.SelectedDateChanged += (_, _) =>
                calendar.SelectedDate = calendarPicker.SelectedDate?.DateTime;
            """,
    };

    private static DatePicker DateField(DateTime? date, bool isEnabled = true, bool showDay = true)
    {
        var picker = new DatePicker
        {
            Width = 260,
            SelectedDate = date is null ? null : new DateTimeOffset(date.Value),
            IsEnabled = isEnabled,
            DayVisible = showDay
        };
        picker.Classes.Add("wui");
        return picker;
    }

    private static TimePicker TimeField(TimeSpan? time, bool isEnabled = true, bool useSeconds = false)
    {
        var picker = new TimePicker
        {
            Width = 220,
            SelectedTime = time,
            IsEnabled = isEnabled,
            UseSeconds = useSeconds
        };
        picker.Classes.Add("wui");
        return picker;
    }

    private static CalendarDatePicker CalendarField(DateTime? date, string placeholder, bool isEnabled = true)
    {
        var picker = new CalendarDatePicker
        {
            Width = 260,
            SelectedDate = date,
            PlaceholderText = placeholder,
            IsEnabled = isEnabled
        };
        picker.Classes.Add("wui");
        return picker;
    }

    private static DatePicker MonthYearField() => DateField(new DateTime(2026, 11, 29), showDay: false);

    private static DatePicker DisabledDateField()
    {
        var picker = DateField(new DateTime(2026, 11, 29), isEnabled: false);
        picker.MinYear = new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero);
        picker.MaxYear = new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero);
        return picker;
    }

    private static TimePicker TimeFieldWithSeconds()
    {
        var picker = TimeField(new TimeSpan(14, 30, 15), useSeconds: true);
        picker.Width = 260;
        return picker;
    }

    private static Calendar CalendarPreview()
    {
        var calendar = new Calendar { SelectedDate = new DateTime(2026, 11, 29), Width = 280 };
        calendar.Classes.Add("wui");
        return calendar;
    }

    private static DemoPage LoadingPage() => new()
    {
        Category = "反馈",
        Title = "Loading 加载",
        Description = "不确定进度转圈：三种尺寸（16 / 24 / 40）、强调色、卡片内居中；Size 12–48 线宽自适应，隐藏或离开可视树自动停。",
        CreatePreview = () =>
        {
            Control Spin(double size, string? accent = null)
            {
                var loading = new Loading
                {
                    Size = size,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                if (accent is not null)
                    loading.Bind(TemplatedControl.ForegroundProperty, loading.GetResourceObservable(accent).ToBinding());

                var block = new StackPanel
                {
                    Spacing = 6,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Children =
                    {
                        loading,
                        new TextBlock
                        {
                            Text = $"Size = {size:0}",
                            Classes = { "wui-caption" },
                            HorizontalAlignment = HorizontalAlignment.Center
                        }
                    }
                };

                return Frame(block, 260, 110);
            }

            var hint = new TextBlock
            {
                Text = "用于不确定时长的等待；确定进度请用 ProgressBar。旋转由 Style.Animations 里的 RotateTransform 无限循环驱动，控件不可见时自动暂停。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("小号 · 16", Spin(16)),
                    Variant("默认 · 24", Spin(24)),
                    Variant("大号 · 40", Spin(40))),
                Column(
                    Variant("强调色 · 32", Spin(32, "Wui.Accent")),
                    Variant("卡片内居中", Frame(new Loading
                    {
                        Size = 32,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    }, 260, 140))),
                Column(
                    Variant("尺寸与动画", hint)));
        },
        UsageXaml = """
            <Loading Size="24" />
            <Loading Size="40" Foreground="{DynamicResource Wui.Accent}" />
            """,
        UsageCsharp = """
            var loading = new Loading
            {
                Size = 32   // 12–48，默认 24；线宽自动 = Size / 8（夹在 1.5–4）
            };
            """,
    };


    private static DemoPage EmptyPage() => new()
    {
        Category = "反馈",
        Title = "Empty 空状态",
        Description = "空状态的几种组合：默认带操作按钮、紧凑 Compact、无操作、自定义图标；大号几何图标 30% 透明，说明与操作槽为空时自动收起。",
        CreatePreview = () =>
        {
            var normal = new Empty
            {
                Title = "还没有反馈",
                Description = "使用中遇到问题，或有想加的功能，都可以在这里告诉我们。",
                Action = Btn("写第一条反馈", "wui", "accent")
            };

            var compact = new Empty
            {
                Compact = true,
                Title = "没有匹配结果",
                Description = "换个关键词试试。",
                Action = Btn("清空筛选", "wui", "sm")
            };

            var plain = new Empty
            {
                Title = "暂无数据",
                Description = "同步完成后会自动出现在这里。"
            };

            var custom = new Empty
            {
                Compact = true,
                Title = "没有搜索结果",
                Description = "试试「表格」或「按钮」。",
                Icon = StreamGeometry.Parse("M40,16 A24,24 0 1 1 40,64 A24,24 0 1 1 40,16 M57,57 L78,78")
            };

            var hint = new TextBlock
            {
                Text = "Empty 不固定高度：放进卡片的剩余区域会自动居中；操作槽可以是按钮、链接或一整行操作。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("默认 · 带操作按钮", Frame(normal, 260, 260)),
                    Variant("无操作 · 纯说明", Frame(plain, 260, 240))),
                Column(
                    Variant("紧凑 Compact", Frame(compact, 260, 190)),
                    Variant("自定义图标 · 放大镜", Frame(custom, 260, 190))),
                Column(
                    Variant("尺寸与占位", hint)));
        },
        UsageXaml = """
            <Empty Title="还没有反馈"
                   Description="使用中遇到问题，或有想加的功能，都可以在这里告诉我们。">
              <Empty.Action>
                <Button Classes="wui accent" Content="写第一条反馈" />
              </Empty.Action>
            </Empty>

            <!-- Compact：尺寸减半；Icon 换成任意 Geometry（这里是个放大镜） -->
            <Empty Compact="True"
                   Title="没有匹配结果"
                   Description="换个关键词试试。"
                   Icon="M40,16 A24,24 0 1 1 40,64 A24,24 0 1 1 40,16 M57,57 L78,78">
              <Empty.Action>
                <Button Classes="wui sm" Content="清空筛选" />
              </Empty.Action>
            </Empty>
            """,
        UsageCsharp = """
            var empty = new Empty
            {
                Title = "还没有反馈",
                Description = "使用中遇到问题，都可以告诉我们。",
                Action = new Button { Content = "写第一条反馈", Classes = { "wui", "accent" } }
            };

            empty.Compact = true;   // 或者直接在 XAML 里写 Compact="True"

            // 图标默认是内置的文件夹描边；换成任意 Geometry 即可
            empty.Icon = StreamGeometry.Parse("M40,16 A24,24 0 1 1 40,64 A24,24 0 1 1 40,16 M57,57 L78,78");
            """,
    };


    private static DemoPage ShimmerPage() => new()
    {
        Category = "反馈",
        Title = "Shimmer 骨架屏",
        Description = "骨架屏的几种形态：文本行、头像圆、卡片块、列表卡片骨架，以及加载完成后的真实内容切换；扫光 1.6s 循环。",
        CreatePreview = () =>
        {
            Control Skeleton()
            {
                var avatar = ShimmerBar(40, 40, 20);
                var right = new StackPanel
                {
                    Spacing = 8,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children = { ShimmerBar(110, 12), ShimmerBar(null, 12), ShimmerBar(150, 12) }
                };
                var grid = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("40,*"),
                    ColumnSpacing = 10,
                    VerticalAlignment = VerticalAlignment.Center
                };
                grid.Children.Add(avatar);
                Grid.SetColumn(right, 1);
                grid.Children.Add(right);

                return new Border
                {
                    Classes = { "wui-card" },
                    Width = 260,
                    Padding = new Thickness(14),
                    Child = grid
                };
            }

            Control Loaded()
            {
                var badge = new Border
                {
                    Width = 40,
                    Height = 40,
                    CornerRadius = new CornerRadius(20),
                    VerticalAlignment = VerticalAlignment.Top
                };
                badge.Bind(Border.BackgroundProperty, badge.GetResourceObservable("Wui.Accent").ToBinding());

                var initial = new TextBlock
                {
                    Text = "林",
                    FontSize = 15,
                    FontWeight = FontWeight.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                initial.Bind(TextBlock.ForegroundProperty, initial.GetResourceObservable("Wui.OnAccent").ToBinding());
                badge.Child = initial;

                var right = new StackPanel
                {
                    Spacing = 4,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children =
                    {
                        new TextBlock { Text = "林小满", Classes = { "wui-body-strong" } },
                        new TextBlock { Text = "产品设计 · 3 小时前", Classes = { "wui-caption" } },
                        new TextBlock
                        {
                            Text = "切换主题后图标偶尔闪一下。",
                            Classes = { "wui-caption" },
                            TextWrapping = TextWrapping.Wrap
                        }
                    }
                };

                var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("40,*"), ColumnSpacing = 10 };
                grid.Children.Add(badge);
                Grid.SetColumn(right, 1);
                grid.Children.Add(right);

                return new Border
                {
                    Classes = { "wui-card" },
                    Width = 260,
                    Padding = new Thickness(14),
                    Child = grid
                };
            }

            var card = new ContentControl { Width = 260 };
            var status = new TextBlock
            {
                Text = "正在加载…",
                Classes = { "wui-caption" },
                VerticalAlignment = VerticalAlignment.Center
            };

            var toggle = Btn("显示结果", "wui", "accent");
            toggle.Classes.Add("sm");
            var loading = true;

            void Render()
            {
                card.Content = loading ? Skeleton() : Loaded();
                toggle.Content = loading ? "显示结果" : "重新加载";
                status.Text = loading ? "正在加载…" : "已加载 · 1 条反馈";
            }

            toggle.Click += (_, _) =>
            {
                loading = !loading;
                Render();
            };

            Render();

            var toggleRow = new StackPanel
            {
                Spacing = 8,
                Children = { toggle, status }
            };

            var hint = new TextBlock
            {
                Text = "扫光由 Style.Animations 里的 TranslateTransform 无限循环驱动，控件代码没有 timer，隐藏或离开可视树时自动暂停。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("文本行", new StackPanel
                    {
                        Spacing = 8,
                        Children = { ShimmerBar(180, 12), ShimmerBar(120, 12) }
                    }),
                    Variant("头像圆 · 48×48 / 圆角 24", ShimmerBar(48, 48, 24)),
                    Variant("卡片块 · 148×76 / 圆角 8", ShimmerBar(148, 76, 8))),
                Column(
                    Variant("拼成列表卡片骨架", Skeleton()),
                    Variant("加载完成 · 切换到真实内容", new StackPanel
                    {
                        Spacing = 10,
                        Children = { card, toggleRow }
                    })),
                Column(
                    Variant("动画与性能", hint)));
        },
        UsageXaml = """
            <!-- 文本行 -->
            <Shimmer Height="12" Width="180" />

            <!-- 头像圆：圆角 = 高度的一半 -->
            <Shimmer Width="48" Height="48" CornerRadius="24" />

            <!-- 卡片块 -->
            <Shimmer Width="148" Height="76" CornerRadius="8" />

            <!-- 拼成加载中的列表卡片 -->
            <Grid ColumnDefinitions="48,*" ColumnSpacing="12">
              <Shimmer Width="48" Height="48" CornerRadius="24" />
              <StackPanel Grid.Column="1" Spacing="8" VerticalAlignment="Center">
                <Shimmer Height="14" Width="148" HorizontalAlignment="Left" />
                <Shimmer Height="12" />
                <Shimmer Height="12" Width="300" HorizontalAlignment="Left" />
              </StackPanel>
            </Grid>
            """,
        UsageCsharp = """
            var avatar = new Shimmer
            {
                Width = 48,
                Height = 48,
                CornerRadius = new CornerRadius(24)   // 圆角 = 高度的一半
            };

            // 换底色 / 高亮色（默认跟随主题）
            avatar.BaseColor = new SolidColorBrush(Color.Parse("#1FFFFFFF"));
            avatar.HighlightColor = new SolidColorBrush(Color.Parse("#4DFFFFFF"));

            // 真实切换：加载中显示骨架，加载完成换成内容
            cardHost.Child = isLoading ? Skeleton() : LoadedContent();
            """,
    };

    /// <summary>Shimmer 演示用的小占位块；width 为 null 时横向拉伸。</summary>
    private static Shimmer ShimmerBar(double? width, double height, double radius = 4)
    {
        var bar = new Shimmer
        {
            Height = height,
            CornerRadius = new CornerRadius(radius),
            HorizontalAlignment = width is null ? HorizontalAlignment.Stretch : HorizontalAlignment.Left
        };

        if (width is { } value)
            bar.Width = value;

        return bar;
    }

    /// <summary>TableView 演示用的可编辑行（普通 POCO 即可）。</summary>
    public sealed class EditableRow
    {
        public string Name { get; set; } = string.Empty;

        public string Kind { get; set; } = string.Empty;

        public string Size { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;
    }

    private static DemoPage PaginationPage() => new()
    {
        Category = "数据展示",
        Title = "Pagination 分页",
        Description = "上一页 / 下一页箭头 + 页码按钮，页数多时自动用「…」折叠；当前页强调色实心，箭头到边界自动禁用。一页看全：中间页（左右省略号）/ 首页 / 末页 / 循环 / 少页 / 单页 / 禁用，另有一段翻页联动列表的交互演示。",
        CreatePreview = () => Gallery(
            Column(360,
                Variant("12 页 · 第 4 页（右侧省略）", Pager(12, 4), 352),
                Variant("12 页 · 第 10 页（左侧省略）", Pager(12, 10), 352),
                Variant("首页（上一页禁用）", Pager(12, 1), 352),
                Variant("禁用（整条不可点）", Dim(Pager(6, 3)), 352)),
            Column(360,
                Variant("末页（下一页禁用）", Pager(12, 12), 352),
                Variant("循环模式 IsLoop（首尾可绕）", Pager(6, 3, loop: true), 352),
                Variant("单页（PageCount=1，两箭头都禁用）", Pager(1, 1), 352)),
            Variant("交互：翻页联动下面的任务列表", PagedTaskList(), 700)),
        UsageXaml = """
            <Pagination PageCount="12"
                        PageIndex="{Binding CurrentPage, Mode=TwoWay}"
                        IsLoop="True"
                        PageChanged="OnPageChanged" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial int CurrentPage { get; set; } = 1;

            public int PageCount { get; } = 12;

            private void OnPageChanged(object? sender, int page)
            {
                // page 是新的页码（从 1 开始）；如果只做数据加载，也可以只用 TwoWay 绑定。
                LoadPage(page);
            }
            """,
    };

    private static DemoPage StepBarPage() => new()
    {
        Category = "数据展示",
        Title = "StepBar 步骤条",
        Description = "横向步骤条：已完成是强调色实心圆 + 对勾，当前是强调色实心 + 白色序号，未开始为灰色；连接线跟着当前步变色。一页看全：进行中 / 起始 / 最后一步 / 两步 / 单步 / 禁用，另有一段四步可点击上一步 / 下一步的交互演示。",
        CreatePreview = () => Gallery(
            Column(300,
                Variant("进行中 · 第 2 步 / 3", StepBarDemo(1, ThreeSteps), 288),
                Variant("起始 · 第 1 步 / 3", StepBarDemo(0, ThreeSteps), 288),
                Variant("最后一步 · 前两步已完成", StepBarDemo(2, ThreeSteps), 288)),
            Column(300,
                Variant("两步流程 · 第 1 步", StepBarDemo(0, ["确认订单", "完成开通"]), 288),
                Variant("单步流程（只有一个步骤）", StepBarDemo(0, ["提交申请"]), 288),
                Variant("禁用（整条不可交互）", Dim(StepBarDemo(1, ThreeSteps)), 288)),
            Variant("交互：上一步 / 下一步，连接线与标题一起变", StepBarInteractive(), 700)),
        UsageXaml = """
            <StepBar Steps="{Binding StepTitles}"
                     CurrentIndex="{Binding CurrentStep, Mode=TwoWay}" />
            """,
        UsageCsharp = """
            public IList<string> StepTitles { get; } =
                new[] { "填写信息", "确认订单", "支付费用", "完成开通" };

            [ObservableProperty]
            public partial int CurrentStep { get; set; } = 1;

            // CurrentStep 从 0 开始，有效范围 0..StepTitles.Count-1；
            // 赋值越界或集合增删时会自动夹到有效范围。
            """,
    };

    // ---------------------------------------------------------------- 辅助

    /// <summary>布局演示页用的语义色组合：背景资源 + 文字资源。</summary>
    private static readonly (string Fill, string Text)[] LayoutPalette =
    [
        ("Wui.Accent", "Wui.OnAccent"),
        ("Wui.LayerAlt", "Wui.Text"),
        ("Wui.ItemSelected", "Wui.Text"),
        ("Wui.Layer", "Wui.Text"),
        ("Wui.ItemHover", "Wui.Text"),
        ("Wui.Accent", "Wui.OnAccent"),
        ("Wui.LayerAlt", "Wui.Text"),
        ("Wui.ItemSelected", "Wui.Text")
    ];

    /// <summary>等距 / 瀑布流演示的配色：只用强调、成功、警告、危险四种语义色，深浅主题下都看得清。</summary>
    private static readonly (string Fill, string Text)[] BlockPalette =
    [
        ("Wui.Accent", "Wui.OnAccent"),
        ("Wui.LayerAlt", "Wui.Text"),
        ("Wui.ItemSelected", "Wui.Text"),
        ("Wui.Layer", "Wui.Text"),
        ("Wui.Accent", "Wui.OnAccent"),
        ("Wui.LayerAlt", "Wui.Text"),
        ("Wui.ItemSelected", "Wui.Text"),
        ("Wui.Layer", "Wui.Text")
    ];

    /// <summary>布局演示的小色块：固定大小、圆角 8，中间一个短文字；颜色跟随主题切换。</summary>
    private static Border PanelChip(string text, string fillKey, string textKey, double size) =>
        PanelBlock(text, fillKey, textKey, size, size, 20);

    /// <summary>布局演示的矩形色块：宽高可以不同，中间一个短文字；颜色跟随主题切换。</summary>
    private static Border PanelBlock(string text, string fillKey, string textKey, double width, double height, double fontSize = 18)
    {
        var label = new TextBlock
        {
            Text = text,
            FontSize = fontSize,
            FontWeight = FontWeight.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        label.Bind(TextBlock.ForegroundProperty, label.GetResourceObservable(textKey).ToBinding());

        var block = new Border
        {
            Width = width,
            Height = height,
            CornerRadius = new CornerRadius(8),
            Child = label
        };
        block.Bind(Border.BackgroundProperty, block.GetResourceObservable(fillKey).ToBinding());
        return block;
    }

    /// <summary>画廊里的小尺寸演示框：固定宽高 + 1px 边框，面板类控件的变体都放这里面。</summary>
    private static Border Frame(Control content, double width, double height)
    {
        var frame = new Border
        {
            Width = width,
            Height = height,
            CornerRadius = new CornerRadius(8),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Child = content
        };
        frame.Bind(Border.BorderBrushProperty, frame.GetResourceObservable("Wui.ControlBorder").ToBinding());
        return frame;
    }

    /// <summary>轮播画廊里的小幻灯片：渐变底 + 白色标题；底部留出指示点的位置。</summary>
    private static Border CarouselMiniSlide(string number, string title, string subtitle, Color from, Color to)
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(from, 0),
                new GradientStop(to, 1)
            }
        };

        var caption = new TextBlock { Text = $"{number} / 04", FontSize = 11, Foreground = Brushes.White, Opacity = 0.85 };
        var heading = new TextBlock { Text = title, FontSize = 18, FontWeight = FontWeight.SemiBold, Foreground = Brushes.White };
        var note = new TextBlock { Text = subtitle, FontSize = 11, Foreground = Brushes.White, Opacity = 0.8 };

        return new Border
        {
            Padding = new Thickness(48, 14, 48, 54),
            Background = gradient,
            Child = new StackPanel
            {
                Spacing = 4,
                VerticalAlignment = VerticalAlignment.Bottom,
                Children = { caption, heading, note }
            }
        };
    }

    private static DemoPage TagPage() => new()
    {
        Category = "反馈",
        Title = "Tag 标签",
        Description = "标签的五种语义色（默认 / 强调 / 成功 / 警告 / 危险）、可关闭、禁用、可选中与组合用法，以及关闭回调，都在这一页。",
        CreatePreview = () =>
        {
            var tones = new WrapPanel();
            foreach (var (tone, label) in new[]
            {
                (TagTone.Default, "默认"),
                (TagTone.Accent, "强调"),
                (TagTone.Success, "成功"),
                (TagTone.Warning, "警告"),
                (TagTone.Danger, "危险")
            })
            {
                tones.Children.Add(new Tag
                {
                    Text = label,
                    Tone = tone,
                    Margin = new Thickness(0, 0, 8, 8)
                });
            }

            var closeHint = new TextBlock
            {
                Text = "点标签右侧的 × 试试",
                Classes = { "wui-caption" },
                TextWrapping = TextWrapping.Wrap
            };

            var closable = new WrapPanel();
            foreach (var text in new[] { "C#", "Avalonia", "WinUI 3", "XAML" })
            {
                var tag = new Tag
                {
                    Text = text,
                    Tone = TagTone.Accent,
                    IsClosable = true,
                    Margin = new Thickness(0, 0, 8, 8)
                };
                tag.Closed += (_, _) => closeHint.Text = $"已关闭「{text}」：120ms 动画播完才移除";
                closable.Children.Add(tag);
            }

            var disabled = new WrapPanel();
            disabled.Children.Add(new Tag
            {
                Text = "禁用 · 默认",
                IsEnabled = false,
                Margin = new Thickness(0, 0, 8, 8)
            });
            disabled.Children.Add(new Tag
            {
                Text = "禁用 · 危险",
                Tone = TagTone.Danger,
                IsEnabled = false,
                Margin = new Thickness(0, 0, 8, 8)
            });

            var selectHint = new TextBlock
            {
                Text = "当前选中：全部",
                Classes = { "wui-caption" },
                TextWrapping = TextWrapping.Wrap
            };

            var filters = new WrapPanel();
            var filterTags = new List<Tag>();

            foreach (var text in new[] { "全部", "未读", "已归档" })
            {
                var tag = new Tag
                {
                    Text = text,
                    IsSelectable = true,
                    IsSelected = text == "全部",
                    Margin = new Thickness(0, 0, 8, 8)
                };

                tag.PropertyChanged += (_, e) =>
                {
                    if (e.Property != Tag.IsSelectedProperty)
                        return;

                    if (tag.IsSelected)
                    {
                        foreach (var other in filterTags)
                        {
                            if (!ReferenceEquals(other, tag))
                                other.IsSelected = false;
                        }

                        selectHint.Text = $"当前选中：{text}（再点一次取消）";
                    }
                    else if (filterTags.All(item => !item.IsSelected))
                    {
                        selectHint.Text = "当前选中：无（单选样式）";
                    }
                };

                filterTags.Add(tag);
                filters.Children.Add(tag);
            }

            var combined = new Tag
            {
                Text = "可选中 + 可关闭",
                Tone = TagTone.Success,
                IsSelectable = true,
                IsClosable = true
            };

            return Gallery(
                Column(
                    Variant("五种语义色", tones),
                    Variant("禁用 · 默认 / 危险", disabled)),
                Column(
                    Variant("可关闭 · 点 × 移除", new StackPanel { Spacing = 8, Children = { closable, closeHint } }),
                    Variant("可选中 · 单选筛选", new StackPanel { Spacing = 8, Children = { filters, selectHint } })),
                Column(
                    Variant("可选中 + 可关闭", new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Children = { combined }
                    }),
                    Variant("组合说明", new TextBlock
                    {
                        Text = "IsSelectable 让标签可点选（Space / Enter 也行），IsClosable 显示 ×；两种能力可以同时打开。",
                        Classes = { "wui-hint" },
                        TextWrapping = TextWrapping.Wrap
                    })));
        },
        UsageXaml = """
            <Tag Text="默认" />
            <Tag Text="强调" Tone="Accent" />
            <Tag Text="成功" Tone="Success" />
            <Tag Text="警告" Tone="Warning" />
            <Tag Text="危险" Tone="Danger" />

            <Tag Text="Avalonia" IsClosable="True" Closed="OnTagClosed" />
            <Tag Text="未读" IsSelectable="True"
                 IsSelected="{Binding OnlyUnread, Mode=TwoWay}" />
            <Tag Text="禁用" IsEnabled="False" />
            """,
        UsageCsharp = """
            var tag = new Tag
            {
                Text = "WinUI 3",
                Tone = TagTone.Accent,
                IsClosable = true
            };

            // 关闭动画播完、已从父容器移除时触发
            tag.Closed += (_, _) => Debug.WriteLine("标签已关闭");

            // 也可以不点 ×，直接关
            tag.Close();

            [ObservableProperty]
            public partial bool OnlyUnread { get; set; } = true;
            """,
    };


    private static DemoPage AvatarPage() => new()
    {
        Category = "数据展示",
        Title = "Avatar 头像",
        Description = "尺寸 24–64、圆形与圆角方形、图片 / 文字 / 无内容占位、状态点（在线/离开/忙碌/无）、以及 AvatarGroup 叠放组，都在这一页。",
        CreatePreview = () =>
        {
            var sizes = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 16,
                VerticalAlignment = VerticalAlignment.Bottom
            };

            foreach (var size in new double[] { 24, 32, 40, 48, 64 })
            {
                sizes.Children.Add(AvatarCell(size.ToString("0"), new Avatar
                {
                    Size = size,
                    Text = "林晚",
                    Status = AvatarStatus.Online
                }));
            }

            var statuses = new WrapPanel();
            statuses.Children.Add(AvatarCell("在线", new Avatar { Text = "林晚", Size = 40, Status = AvatarStatus.Online }));
            statuses.Children.Add(AvatarCell("离开", new Avatar { Text = "陈默", Size = 40, Status = AvatarStatus.Away }));
            statuses.Children.Add(AvatarCell("忙碌", new Avatar { Text = "Ada Lovelace", Size = 40, Status = AvatarStatus.Busy }));
            statuses.Children.Add(AvatarCell("无状态", new Avatar { Text = "Alan Turing", Size = 40 }));

            var letters = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 12,
                Children =
                {
                    new Avatar { Size = 48, Text = "张伟" },
                    new Avatar { Size = 48, Text = "Ada Lovelace" },
                    new Avatar { Size = 48, Initials = "NPT" }
                }
            };

            AvatarGroup Group(double overlap)
            {
                var group = new AvatarGroup { Overlap = overlap, VerticalAlignment = VerticalAlignment.Center };
                group.Children.Add(new Avatar { Size = 40, Text = "林晚" });
                group.Children.Add(new Avatar { Size = 40, Text = "陈默" });
                group.Children.Add(new Avatar
                {
                    Size = 40,
                    Text = "Ada Lovelace",
                    Source = AvatarPhoto(Color.Parse("#11998E"), Color.Parse("#38EF7D"))
                });
                group.Children.Add(new Avatar { Size = 40, Text = "Alan Turing" });
                group.Children.Add(new Avatar { Size = 40, Text = "+3", Initials = "+3" });
                return group;
            }

            var ruleHint = new TextBlock
            {
                Text = "字母规则：多词取首字母（Ada Lovelace → AL），单词取前两个字母（Ada → AD），中文取第一个字；Initials 可直接指定文字。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("尺寸 24 / 32 / 40 / 48 / 64", sizes),
                    Variant("文字头像 · 中文 / 英文 / 指定 Initials", letters),
                    Variant("无内容 · 灰色占位", new Avatar { Size = 48 })),
                Column(
                    Variant("图片头像 · 圆形", new Avatar
                    {
                        Size = 56,
                        Source = AvatarPhoto(Color.Parse("#2B5876"), Color.Parse("#4E4376"))
                    }),
                    Variant("图片头像 · 圆角方形", new Avatar
                    {
                        Size = 56,
                        Source = AvatarPhoto(Color.Parse("#DA22FF"), Color.Parse("#9733EE")),
                        Shape = AvatarShape.Square
                    }),
                    Variant("状态点 · 在线 / 离开 / 忙碌 / 无", statuses)),
                Column(
                    Variant("头像组 · Overlap 12", Group(12)),
                    Variant("头像组 · 不重叠", Group(0)),
                    Variant("字母规则", ruleHint)));
        },
        UsageXaml = """
            <Avatar Text="张三" Size="40" Status="Online" />
            <Avatar Text="Ada Lovelace" Size="32" Status="Away" />
            <Avatar Source="{Binding Photo}" Size="48" Shape="Square" />

            <!-- 头像组：Overlap 是相邻头像的重叠像素 -->
            <AvatarGroup Overlap="12">
              <Avatar Text="张三" />
              <Avatar Text="李四" />
              <Avatar Text="Ada Lovelace" />
              <Avatar Text="+3" Initials="+3" />
            </AvatarGroup>
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial IImage? Photo { get; set; }

            var avatar = new Avatar
            {
                Text = "Ada Lovelace",
                Size = 48,                        // 任意尺寸，文字和状态点跟着缩放
                Shape = AvatarShape.Square,
                Status = AvatarStatus.Online
            };

            // 没有 Text 也没有 Source 时显示灰色占位，不会出现看不见的头像
            var empty = new Avatar { Size = 24 };
            """,
    };


    private static DemoPage CarouselPage() => new()
    {
        Category = "数据展示",
        Title = "SlideCarousel 轮播",
        Description = "自动播放、手动切换、循环与交互方式：箭头、指示点、鼠标拖拽和键盘 ← → 都能切换；自动播放每 4 秒一张，悬停暂停。",
        CreatePreview = () =>
        {
            // Avalonia 12 自带一个同名的 SlideCarousel，这里显式写全名避免歧义
            Npt.UiKit.SlideCarousel Make(bool autoPlay, int selected = 0)
            {
                var carousel = new Npt.UiKit.SlideCarousel
                {
                    Width = 280,
                    Height = 150,
                    AutoPlay = autoPlay,
                    AutoPlayInterval = TimeSpan.FromSeconds(4)
                };

                carousel.ItemsSource = new Control[]
                {
                    CarouselMiniSlide("01", "设计系统", "色板 · 字体 · 栅格", Color.Parse("#2B5876"), Color.Parse("#4E4376")),
                    CarouselMiniSlide("02", "数据可视化", "指标卡 · 趋势图", Color.Parse("#11998E"), Color.Parse("#38EF7D")),
                    CarouselMiniSlide("03", "团队协作", "评论 · 任务 · 通知", Color.Parse("#DA22FF"), Color.Parse("#9733EE")),
                    CarouselMiniSlide("04", "版本发布", "灰度 · 回滚 · 追踪", Color.Parse("#C0392B"), Color.Parse("#E67E22"))
                };

                carousel.SelectedIndex = selected;
                return carousel;
            }

            var howto = new TextBlock
            {
                Text = "自动播放每 4 秒切换（悬停暂停）；也可以点箭头、指示点，或按住鼠标左右拖拽、按 ← → 键切换。",
                Classes = { "wui-hint" },
                TextWrapping = TextWrapping.Wrap
            };

            return Gallery(
                Column(
                    Variant("自动播放 · 4 秒一张", Make(true)),
                    Variant("手动切换 · 停在第二张", Make(false, 1)),
                    Variant("停在第 3 张 · 指示点同步", Make(false, 2))),
                Column(
                    Variant("卡片式内容 · 256×150", Make(true)),
                    Variant("无自动播放 · 只响应交互", Make(false))),
                Column(
                    Variant("交互方式", howto)));
        },
        UsageXaml = """
            <!-- Window 上声明 xmlns:npt="using:Npt.UiKit"
                 Avalonia 12 自带同名控件，必须用前缀指定 NptUiKit 的 SlideCarousel -->
            <npt:SlideCarousel Width="720" Height="320"
                               ItemsSource="{Binding Banners}"
                               SelectedIndex="{Binding BannerIndex, Mode=TwoWay}"
                               AutoPlay="True"
                               AutoPlayInterval="0:0:4">
              <npt:SlideCarousel.ItemTemplate>
                <DataTemplate x:DataType="vm:Banner">
                  <Image Source="{Binding Image}" Stretch="UniformToFill" />
                </DataTemplate>
              </npt:SlideCarousel.ItemTemplate>
            </npt:SlideCarousel>
            """,
        UsageCsharp = """
            // 同时 using Avalonia.Controls 时写全名，避免和框架自带的 SlideCarousel 冲突
            var carousel = new Npt.UiKit.SlideCarousel
            {
                AutoPlay = true,
                AutoPlayInterval = TimeSpan.FromSeconds(4)   // 默认 4s，最小 500ms
            };

            // ItemsSource 里可以直接放控件（Border / Image / 卡片），也可以放数据配合 ItemTemplate
            carousel.ItemsSource = new Control[]
            {
                new Border { Background = ..., Child = ... },
                new Border { Background = ..., Child = ... }
            };

            carousel.SelectedIndex = 1;   // 手动定位到第 2 张
            carousel.SelectionChanged += (_, index) => Debug.WriteLine($"第 {index + 1} 张");
            """,
    };


    /// <summary>轮播演示卡片：语义色底 + 大号索引水印 + 标题 / 说明，文字用 OnAccent 保证深浅主题都清楚。</summary>
    private static Border CarouselSlide(string number, string title, string description, ICollection<TextBlock> texts)
    {
        var caption = new TextBlock { Text = $"{number} / 04", FontSize = 12, Opacity = 0.8 };
        var heading = new TextBlock { Text = title, FontSize = 28, FontWeight = FontWeight.SemiBold };
        var body = new TextBlock
        {
            Text = description,
            FontSize = 14,
            LineHeight = 22,
            MaxWidth = 460,
            TextWrapping = TextWrapping.Wrap,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        var watermark = new TextBlock
        {
            Text = number,
            FontSize = 96,
            FontWeight = FontWeight.SemiBold,
            Opacity = 0.18,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, -18, 0, 0)
        };

        texts.Add(caption);
        texts.Add(heading);
        texts.Add(body);
        texts.Add(watermark);

        return new Border
        {
            Padding = new Thickness(64, 28, 64, 56),
            Child = new Grid
            {
                Children =
                {
                    watermark,
                    new StackPanel
                    {
                        Spacing = 8,
                        VerticalAlignment = VerticalAlignment.Bottom,
                        Children = { caption, heading, body }
                    }
                }
            }
        };
    }

    /// <summary>从 Wui.* 令牌里取画刷；令牌缺失时退回透明，不让演示页直接崩掉。</summary>
    private static IBrush ThemeBrush(string key) =>
        Application.Current is { } app &&
        app.TryFindResource(key, app.ActualThemeVariant, out var value) &&
        value is IBrush brush
            ? brush
            : Brushes.Transparent;

    /// <summary>演示用的“照片”：渐变 + 人像剪影，不往仓库里塞二进制图片。</summary>
    private static IImage AvatarPhoto(Color from, Color to)
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(from, 0),
                new GradientStop(to, 1)
            }
        };

        var drawing = new DrawingGroup
        {
            Children =
            {
                new GeometryDrawing
                {
                    Brush = gradient,
                    Geometry = new RectangleGeometry(new Rect(0, 0, 64, 64))
                },
                new GeometryDrawing
                {
                    Brush = new SolidColorBrush(Color.Parse("#B3FFFFFF")),
                    Geometry = new EllipseGeometry(new Rect(21, 13, 22, 22))
                },
                new GeometryDrawing
                {
                    Brush = new SolidColorBrush(Color.Parse("#99FFFFFF")),
                    Geometry = new EllipseGeometry(new Rect(13, 39, 38, 34))
                }
            }
        };

        return new DrawingImage { Drawing = drawing };
    }

    private static StackPanel AvatarCell(string label, Avatar avatar)
    {
        avatar.HorizontalAlignment = HorizontalAlignment.Center;

        var cell = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Bottom };
        cell.Children.Add(avatar);
        cell.Children.Add(new TextBlock
        {
            Text = label,
            Classes = { "wui-caption" },
            HorizontalAlignment = HorizontalAlignment.Center
        });

        return cell;
    }

    private static TextBlock Styled(string @class, string text)
    {
        var block = new TextBlock { Text = text };
        block.Classes.Add(@class);
        return block;
    }

    private static TextBlock Text(string text) => new() { Text = text, Classes = { "wui-label" } };

    private static Button Btn(string text, params string[] classes)
    {
        var button = new Button { Content = text };
        button.Classes.AddRange(classes);
        return button;
    }

    private static ToggleButton Toggle(string text, bool checkedState = false, bool isEnabled = true)
    {
        var toggle = new ToggleButton { Content = text, IsChecked = checkedState, IsEnabled = isEnabled };
        toggle.Classes.Add("wui");

        if (checkedState && isEnabled)
            toggle.Classes.Add("accent");

        return toggle;
    }

    private static ToggleButton Switch(bool on)
    {
        var knob = new ToggleButton { IsChecked = on };
        knob.Classes.AddRange(["wui", "switch"]);
        return knob;
    }

    private static CheckBox Check(string text, bool? isChecked = false, bool isEnabled = true)
    {
        var check = new CheckBox { Content = text, IsChecked = isChecked, IsEnabled = isEnabled };
        check.Classes.Add("wui");
        return check;
    }

    /// <summary>长文本的复选框：文字按列宽换行（方框随内容垂直居中）。</summary>
    private static CheckBox LongCheck()
    {
        var check = Check(string.Empty);
        check.Content = new TextBlock
        {
            Text = "导出时同时包含隐藏文件与只读文件（这段文字会按列宽自动换行）",
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 210
        };
        return check;
    }

    /// <summary>一组互不影响的复选框（多选场景，各自独立）。</summary>
    private static Control CheckList()
    {
        var panel = new StackPanel { Spacing = 6 };
        panel.Children.Add(Check("备份数据库", isChecked: true));
        panel.Children.Add(Check("备份附件", isChecked: true));
        panel.Children.Add(Check("备份日志"));
        return panel;
    }

    private static RadioButton Radio(string text, bool checkedState = false, bool isEnabled = true, string groupName = "")
    {
        var radio = new RadioButton
        {
            Content = text,
            IsChecked = checkedState,
            IsEnabled = isEnabled,
            GroupName = groupName
        };
        radio.Classes.Add("wui");
        return radio;
    }

    /// <summary>纵向的一组单选项（同一个 GroupName，互斥）。</summary>
    private static Control RadioGroup(string groupName, string[] items, int selectedIndex)
    {
        var panel = new StackPanel { Spacing = 6 };

        for (var i = 0; i < items.Length; i++)
            panel.Children.Add(Radio(items[i], checkedState: i == selectedIndex, groupName: groupName));

        return panel;
    }

    /// <summary>横向排列的一组单选项。</summary>
    private static Control RadioRow(string groupName, string[] items, int selectedIndex)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18 };

        for (var i = 0; i < items.Length; i++)
            row.Children.Add(Radio(items[i], checkedState: i == selectedIndex, groupName: groupName));

        return row;
    }

    /// <summary>长文本的单选项：文字按列宽换行（圆点随内容垂直居中）。</summary>
    private static RadioButton LongRadio()
    {
        var radio = Radio(string.Empty, checkedState: true);
        radio.Content = new TextBlock
        {
            Text = "每次启动时检查更新，并自动下载安装包（这段文字会按列宽自动换行）",
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 210
        };
        return radio;
    }

    private static ComboBox Combo(params string[] items)
    {
        var combo = new ComboBox { ItemsSource = items, SelectedIndex = 0, Width = 260 };
        combo.Classes.Add("wui");
        return combo;
    }

    /// <summary>未选择的下拉框：显示 PlaceholderText。</summary>
    private static ComboBox ComboEmpty(string placeholder, params string[] items)
    {
        var combo = Combo(items);
        combo.SelectedIndex = -1;
        combo.PlaceholderText = placeholder;
        return combo;
    }

    private static ComboBox DisabledCombo()
    {
        var combo = Combo("仅复制", "仅移动", "覆盖");
        combo.IsEnabled = false;
        return combo;
    }

    /// <summary>必填项没选：红色下边框 + 下方红色提示。</summary>
    private static Control InvalidCombo()
    {
        var combo = ComboEmpty("请选择备份策略", "每日", "每周", "手动");
        combo.Classes.Add("invalid");
        return Invalid(combo, "这一项必须选择");
    }

    /// <summary>可编辑下拉框：可以在选项之外自己输入。</summary>
    private static ComboBox EditableCombo()
    {
        var combo = Combo("按名称", "按大小", "按类型");
        combo.IsEditable = true;
        combo.Text = "按文件扩展名";
        return combo;
    }

    private static ComboBox NarrowCombo()
    {
        var combo = Combo("是", "否");
        combo.Width = 180;
        return combo;
    }

    private static TextBox Input(string text, string placeholder, bool isReadOnly = false)
    {
        var input = new TextBox
        {
            Text = text,
            PlaceholderText = placeholder,
            Width = 260,
            HorizontalAlignment = HorizontalAlignment.Left,
            IsReadOnly = isReadOnly
        };
        input.Classes.Add("wui");
        return input;
    }

    private static NumericUpDown Number(
        double value,
        double minimum = 0,
        double maximum = 100,
        double increment = 1,
        string? format = null,
        bool isEnabled = true,
        bool isReadOnly = false)
    {
        var number = new NumericUpDown
        {
            Value = (decimal)value,
            Minimum = (decimal)minimum,
            Maximum = (decimal)maximum,
            Increment = (decimal)increment,
            Width = 260,
            IsEnabled = isEnabled,
            IsReadOnly = isReadOnly
        };

        if (format is not null)
            number.FormatString = format;

        number.Classes.Add("wui");
        return number;
    }

    /// <summary>校验失败：端口号不在允许范围内。</summary>
    private static Control InvalidNumber()
    {
        var number = Number(80, minimum: 1024, maximum: 65535);
        number.Classes.Add("invalid");
        return Invalid(number, "端口必须在 1024–65535 之间");
    }

    /// <summary>没有值时的占位提示。</summary>
    private static NumericUpDown EmptyNumber()
    {
        var number = Number(0);
        number.Value = null;
        number.PlaceholderText = "输入端口号";
        return number;
    }

    private static Slider SliderControl(double value, double minimum = 0, double maximum = 100, bool isEnabled = true)
    {
        var slider = new Slider
        {
            Minimum = minimum,
            Maximum = maximum,
            Value = value,
            Width = 260,
            IsEnabled = isEnabled
        };
        slider.Classes.Add("wui");
        return slider;
    }

    private static Expander ExpanderControl(string header, string content, bool isExpanded, bool isEnabled = true, Control? headerContent = null)
    {
        var expander = new Expander
        {
            Header = headerContent ?? (object)header,
            IsExpanded = isExpanded,
            IsEnabled = isEnabled,
            Content = new TextBlock
            {
                Text = content,
                Margin = new Thickness(12, 4, 12, 8),
                TextWrapping = TextWrapping.Wrap,
                Classes = { "wui-body" }
            }
        };
        expander.Classes.Add("wui");
        return expander;
    }
    /// <summary>带刻度、只能落在刻度上的滑块。</summary>
    private static Slider TickedSlider()
    {
        var slider = SliderControl(50);
        slider.TickFrequency = 10;
        slider.IsSnapToTickEnabled = true;
        return slider;
    }

    /// <summary>竖向滑块：高度撑开，把样式里的 MinWidth 让开。</summary>
    private static Slider VerticalSlider()
    {
        var slider = new Slider
        {
            Orientation = Orientation.Vertical,
            Minimum = 0,
            Maximum = 100,
            Value = 65,
            Height = 120,
            Width = 32,
            MinWidth = 0
        };
        slider.Classes.Add("wui");
        return slider;
    }

    /// <summary>反向滑块：值从右往左增长。</summary>
    private static Slider ReversedSlider()
    {
        var slider = SliderControl(30);
        slider.IsDirectionReversed = true;
        return slider;
    }

    /// <summary>0–10 的整数滑块。</summary>
    private static Slider IntegerSlider()
    {
        var slider = SliderControl(3, maximum: 10);
        slider.TickFrequency = 1;
        slider.IsSnapToTickEnabled = true;
        return slider;
    }

    /// <summary>
    /// 让控件在进入可视树时自动获得焦点（模拟 tab 键进入），
    /// 用 <see cref="NavigationMethod.Tab"/> 才会点亮 :focus-visible 的焦点框。
    /// </summary>
    private static T Focused<T>(T control) where T : Control
    {
        control.AttachedToVisualTree += (_, _) => control.Focus(NavigationMethod.Tab);
        return control;
    }

    /// <summary>校验失败的输入控件：红边 + 下方红色提示文字。</summary>
    private static Control Invalid(Control field, string message) => new StackPanel
    {
        Spacing = 6,
        Children =
        {
            field,
            new TextBlock { Text = message, Classes = { "wui-hint", "invalid" } }
        }
    };


    private static Control IconHeader(string text) => new StackPanel
    {
        Orientation = Orientation.Horizontal,
        Spacing = 8,
        Children =
        {
            Dot(),
            new TextBlock { Text = text, Classes = { "wui-body" }, VerticalAlignment = VerticalAlignment.Center }
        }
    };

    private static Expander FormExpander()
    {
        var input = PlainInput(string.Empty, "输出目录");
        var save = Btn("保存设置", "wui", "accent");

        var expander = new Expander
        {
            Header = "导出设置",
            IsExpanded = true,
            Content = new StackPanel
            {
                Spacing = 8,
                Margin = new Thickness(12, 4, 12, 8),
                Children = { input, save }
            }
        };
        expander.Classes.Add("wui");
        return expander;
    }

    private static Border Badge(string text, string? variant = null)
    {
        var badge = new Border
        {
            Classes = { "wui-badge", variant ?? "default" },
            Child = new TextBlock { Text = text }
        };

        return badge;
    }

    private static StackPanel Row(Control badge, string text) => new()
    {
        Orientation = Orientation.Horizontal,
        Spacing = 10,
        Children =
        {
            badge,
            new TextBlock
            {
                Text = text,
                Classes = { "wui-label" },
                VerticalAlignment = VerticalAlignment.Center
            }
        }
    };

    private static ProgressBar Bar(double value, double width = 240)
    {
        var bar = new ProgressBar
        {
            Minimum = 0,
            Maximum = 100,
            Value = value,
            Width = width,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        bar.Classes.Add("wui");
        return bar;
    }

    /// <summary>带百分比标签的进度条：标签定宽，几条的左缘对齐。</summary>
    private static StackPanel BarRow(double value) => new()
    {
        Orientation = Orientation.Horizontal,
        Spacing = 8,
        HorizontalAlignment = HorizontalAlignment.Left,
        Children =
        {
            new TextBlock
            {
                Text = $"{value:0}%",
                Width = 36,
                Classes = { "wui-label" },
                VerticalAlignment = VerticalAlignment.Center
            },
            Bar(value, 228)
        }
    };

    private static ProgressBar IndeterminateBar()
    {
        var bar = Bar(0);
        bar.IsIndeterminate = true;
        return bar;
    }

    private static ProgressBar DisabledBar()
    {
        var bar = Bar(50);
        bar.IsEnabled = false;
        bar.Opacity = 0.45;
        return bar;
    }

    // ---------------------------------------------------------------- 数据展示画廊的构件

    private static readonly string[] ThreeSteps = ["填写信息", "确认订单", "完成开通"];

    private static readonly string[] DemoFiles =
    [
        "报表_2026_01.xlsx",
        "报表_2026_02.xlsx",
        "日志_2026-11-28.txt",
        "备份.zip"
    ];

    /// <summary>定宽的一列变体（数据展示页需要比默认 300 更宽 / 更窄的列时用）。</summary>
    private static Control Column(double width, params Control[] variants)
    {
        var stack = new StackPanel { Spacing = 16, Width = width };

        foreach (var variant in variants)
            stack.Children.Add(variant);

        return stack;
    }

    /// <summary>禁用态的视觉补偿：wui 样式未给每个控件写 :disabled 外观时，整块降到约 45% 透明度。</summary>
    private static Control Dim(Control control)
    {
        control.Opacity = 0.45;
        return control;
    }

    /// <summary>跟随主题的重点色小圆点，用来给自定义条目 / 标题当图标。</summary>
    private static Border Dot(string brushKey = "Wui.Accent")
    {
        var dot = new Border
        {
            Width = 8,
            Height = 8,
            CornerRadius = new CornerRadius(4),
            VerticalAlignment = VerticalAlignment.Center
        };

        dot.Bind(Border.BackgroundProperty, dot.GetResourceObservable(brushKey).ToBinding());
        return dot;
    }

    private static ListBox FileList(int selectedIndex = -1, double height = 148)
    {
        var list = new ListBox
        {
            Height = height,
            ItemsSource = DemoFiles,
            SelectedIndex = selectedIndex
        };
        list.Classes.Add("wui");
        return list;
    }

    private static ListBox MultiFileList()
    {
        var list = new ListBox { Height = 148, SelectionMode = SelectionMode.Multiple };
        list.Classes.Add("wui");

        foreach (var name in DemoFiles)
        {
            var item = new ListBoxItem { Content = name };
            list.Items.Add(item);

            if (name is "报表_2026_02.xlsx" or "备份.zip")
                item.IsSelected = true;
        }

        return list;
    }

    private static ListBox IconFileList()
    {
        var entries = new[]
        {
            ("报表_2026_01.xlsx", "128 KB · 今天 09:12"),
            ("日志_2026-11-28.txt", "2.4 MB · 昨天"),
            ("备份.zip", "1.8 GB · 上周")
        };

        var list = new ListBox { Height = 170 };
        list.Classes.Add("wui");

        foreach (var (name, meta) in entries)
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            row.Children.Add(Dot());

            var text = new StackPanel { Spacing = 1, Margin = new Thickness(10, 0, 0, 0) };
            text.Children.Add(new TextBlock { Text = name, Classes = { "wui-body" } });
            text.Children.Add(new TextBlock { Text = meta, Classes = { "wui-hint" } });
            Grid.SetColumn(text, 1);
            row.Children.Add(text);

            list.Items.Add(new ListBoxItem { Content = row });
        }

        return list;
    }

    private static Control EmptyFileList()
    {
        var list = new ListBox { Height = 148, ItemsSource = Array.Empty<string>() };
        list.Classes.Add("wui");

        var panel = new Panel
        {
            Children =
            {
                list,
                new TextBlock
                {
                    Text = "暂无文件",
                    Classes = { "wui-hint" },
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            }
        };

        var box = new Border
        {
            Height = 148,
            CornerRadius = new CornerRadius(4),
            BorderThickness = new Thickness(1),
            Child = panel
        };
        box.Bind(Border.BackgroundProperty, box.GetResourceObservable("Wui.LayerAlt").ToBinding());
        box.Bind(Border.BorderBrushProperty, box.GetResourceObservable("Wui.ControlBorder").ToBinding());

        return box;
    }

    // ---------------------------------------------------------------- 树

    private static TreeViewItem TreeNode(string text, string kind, bool isExpanded, params TreeViewItem[] children)
    {
        var item = new TreeViewItem
        {
            Tag = text,
            IsExpanded = isExpanded,
            Classes = { "wui" },
            Header = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Children =
                {
                    TreeIcon(kind),
                    new TextBlock
                    {
                        Text = text,
                        Classes = { "wui-body" },
                        VerticalAlignment = VerticalAlignment.Center
                    }
                }
            }
        };

        foreach (var child in children)
            item.Items.Add(child);

        return item;
    }

    private static ShapePath TreeIcon(string kind) => new()
    {
        Data = Geometry.Parse(kind == "folder"
            ? "M1,3 L6,3 L7.5,5 L15,5 L15,13 L1,13 Z"
            : "M3,1 L10,1 L13,4 L13,15 L3,15 Z"),
        Classes = { "wui-tree-icon", kind }
    };

    private static TreeViewItem SampleTreeRoot(bool expanded) =>
        TreeNode("r2-trees", "folder", expanded,
            TreeNode("src", "folder", expanded,
                TreeNode("Themes", "folder", expanded,
                    TreeNode("WinUI", "folder", expanded,
                        TreeNode("TreeView.axaml", "file", false),
                        TreeNode("Pickers.axaml", "file", false)))));

    private static TreeView TreeDemo(params string[] selected) => BuildTree(true, false, selected);

    private static TreeView BuildTree(bool expanded, bool multiple, params string[] selected)
    {
        var root = SampleTreeRoot(expanded);

        var tree = new TreeView { Height = 200, AutoScrollToSelectedItem = false };
        tree.Classes.Add("wui");

        if (multiple)
            tree.SelectionMode = SelectionMode.Multiple;

        tree.Items.Add(root);

        foreach (var name in selected)
            SelectTreeNode(root, name);

        return tree;
    }

    private static void SelectTreeNode(TreeViewItem item, string name)
    {
        if (item.Tag is string tag && string.Equals(tag, name, StringComparison.Ordinal))
            item.IsSelected = true;

        foreach (var child in item.Items.OfType<TreeViewItem>())
            SelectTreeNode(child, name);
    }

    private static Control EmptyTree()
    {
        var tree = new TreeView { Height = 200 };
        tree.Classes.Add("wui");

        var panel = new Panel
        {
            Children =
            {
                tree,
                new TextBlock
                {
                    Text = "暂无节点",
                    Classes = { "wui-hint" },
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            }
        };

        var box = new Border
        {
            Height = 200,
            CornerRadius = new CornerRadius(4),
            BorderThickness = new Thickness(1),
            Child = panel
        };
        box.Bind(Border.BackgroundProperty, box.GetResourceObservable("Wui.LayerAlt").ToBinding());
        box.Bind(Border.BorderBrushProperty, box.GetResourceObservable("Wui.ControlBorder").ToBinding());

        return box;
    }

    private static TreeView DisabledTree()
    {
        var tree = BuildTree(true, false, "TreeView.axaml");

        // TreeViewItem:disabled 会把每一层子项的 Opacity 再乘一次，深层节点会淡到看不见；
        // 这里改成整棵树统一降透明度 + 关掉命中测试，视觉一致且点不动。
        tree.IsHitTestVisible = false;
        tree.Focusable = false;
        tree.Opacity = 0.45;
        return tree;
    }

    // ---------------------------------------------------------------- 页签

    private static TabControl TabDemo(string[] headers, int selected = 0, bool icons = false, int? disabledIndex = null, double height = 140)
    {
        var tabs = new TabControl { Height = height };
        tabs.Classes.Add("wui");

        for (var i = 0; i < headers.Length; i++)
        {
            var item = new TabItem
            {
                Header = icons ? TabHeader(headers[i]) : headers[i],
                Classes = { "wui" },
                Content = new TextBlock
                {
                    Text = $"这是「{headers[i]}」页签的内容，只演示排布与选中态。",
                    Margin = new Thickness(12),
                    TextWrapping = TextWrapping.Wrap,
                    Classes = { "wui-body" }
                }
            };

            if (disabledIndex == i)
            {
                item.IsEnabled = false;
                // wui 没有 TabItem:disabled 置灰样式，这里局部降透明度，让禁用态看得出来
                item.Opacity = 0.45;
            }

            tabs.Items.Add(item);
        }

        // 必须在 Items 就绪后设置：构造时设 SelectedIndex 会被空集合重置成 0
        tabs.SelectedIndex = selected;

        return tabs;
    }

    private static Control TabHeader(string text) => new StackPanel
    {
        Orientation = Orientation.Horizontal,
        Spacing = 6,
        Children =
        {
            Dot(),
            new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center }
        }
    };

    private static Control SlidingTabInteractive()
    {
        var headers = new[] { "概览", "详细设置", "日志与诊断", "关于" };
        var bodies = new[]
        {
            "选中的页签下面只有一条指示条，切换时从旧位置滑过来。",
            "位置由 Margin.Left 过渡，长度由 Width 过渡，两者同时进行。",
            "指示条盖在标题层上，不参与布局，所以页签文字不会被挤动。",
            "想换页签宽度？改 Header 内容即可，下一次布局会自动跟上。"
        };

        var tabs = new TabControl { Width = 520, Height = 120 };
        tabs.Classes.Add("wui");

        for (var i = 0; i < headers.Length; i++)
        {
            tabs.Items.Add(new TabItem
            {
                Header = headers[i],
                Classes = { "wui" },
                Content = new TextBlock
                {
                    Text = bodies[i],
                    Margin = new Thickness(12),
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = 460,
                    Classes = { "wui-body" }
                }
            });
        }

        var next = Btn("下一个页签", "wui", "accent");
        next.Click += (_, _) => tabs.SelectedIndex = (tabs.SelectedIndex + 1) % tabs.Items.Count;

        return new StackPanel { Spacing = 12, Children = { tabs, next } };
    }

    // ---------------------------------------------------------------- 卡片 / 徽标

    private static Border Card(double width, Control content) => new()
    {
        Width = width,
        Padding = new Thickness(16),
        Classes = { "wui-card" },
        Child = content
    };

    private static Control BadgeMatrix()
    {
        var rows = new StackPanel { Spacing = 10 };

        rows.Children.Add(Row(Badge("草稿"), "默认 · 灰色徽标"));
        rows.Children.Add(Row(Badge("进行中", "accent"), "强调色 · 正在处理"));
        rows.Children.Add(Row(Badge("成功", "success"), "成功色 · 已完成"));
        rows.Children.Add(Row(Badge("失败", "danger"), "危险色 · 出错了"));

        return Card(276, rows);
    }

    private static Control TitleBadgeCard()
    {
        var title = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        title.Children.Add(new TextBlock { Text = "增量备份", Classes = { "wui-body-strong" } });

        var badge = Badge("成功", "success");
        Grid.SetColumn(badge, 1);
        title.Children.Add(badge);

        return Card(276, new StackPanel
        {
            Spacing = 8,
            Children =
            {
                title,
                new TextBlock { Text = "最后运行 10:42 · 128 个文件", Classes = { "wui-hint" } },
                new Separator { Classes = { "wui" }, Margin = new Thickness(0) },
                new TextBlock { Text = "下次自动运行 18:00", Classes = { "wui-caption" } }
            }
        });
    }

    private static Control JobCard() => Card(276, new StackPanel
    {
        Spacing = 10,
        Children =
        {
            Row(Badge("进行中", "accent"), "复制任务 · 3 / 26 项"),
            Row(Badge("成功", "success"), "校验完成 · BLAKE3"),
            Row(Badge("失败", "danger"), "移动失败 · 目标被占用")
        }
    });

    private static Control ActionCard() => Card(276, new StackPanel
    {
        Spacing = 10,
        Children =
        {
            new TextBlock { Text = "同步设计令牌", Classes = { "wui-body-strong" } },
            new TextBlock
            {
                Text = "深浅两套色值都会更新到 styles/tokens.json。",
                TextWrapping = TextWrapping.Wrap,
                Classes = { "wui-hint" }
            },
            new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Children = { Btn("立即同步", "wui", "accent"), Btn("稍后", "wui") }
            }
        }
    });

    // ---------------------------------------------------------------- 表格

    private static List<EditableRow> DemoCompactRows() =>
    [
        new() { Name = "报表_01.xlsx", Kind = "表格", Size = "128 KB", Note = "短名便于窄列" },
        new() { Name = "日志_28.txt", Kind = "文本", Size = "2.4 MB", Note = "点表头排序" },
        new() { Name = "备份.zip", Kind = "压缩包", Size = "1.8 GB", Note = "拖动分隔条" },
        new() { Name = "配置.json", Kind = "文本", Size = "6 KB", Note = "Enter 提交" }
    ];

    private static TableView CompactTable(List<EditableRow> rows, double height, bool editable = true, bool centerHeaders = false)
    {
        var alignment = centerHeaders ? HorizontalAlignment.Center : HorizontalAlignment.Left;

        var table = new TableView { Height = height, ItemsSource = rows };

        table.Columns.Add(editable
            ? TableColumns.Editable("名称", nameof(EditableRow.Name), TableColumns.Star(), headerAlignment: alignment)
            : TableColumns.Text("名称", nameof(EditableRow.Name), TableColumns.Star(), headerAlignment: alignment));

        table.Columns.Add(TableColumns.Text("类型", nameof(EditableRow.Kind), TableColumns.Pixels(70), headerAlignment: alignment));
        table.Columns.Add(TableColumns.Text("大小", nameof(EditableRow.Size), TableColumns.Pixels(76), headerAlignment: alignment));

        return table;
    }

    private static Control EmptyTable()
    {
        var table = CompactTable(new List<EditableRow>(), 140);

        // 空态由控件自己画（TableLayout.EmptyText），不需要在外面再补一行文字
        Npt.UiKit.Table.TableLayout.SetEmptyText(table, "没有匹配的记录");

        return table;
    }

    // ---------------------------------------------------------------- 分页 / 步骤条

    private static Pagination Pager(int pageCount, int pageIndex, bool loop = false) => new()
    {
        PageCount = pageCount,
        PageIndex = pageIndex,
        IsLoop = loop
    };

    private static Control PagedTaskList()
    {
        const int pageCount = 12;
        const int pageSize = 3;

        var taskNames = new[]
        {
            "同步设计令牌", "整理图标资源", "补充控件文档", "检查深浅色对比",
            "录制演示动效", "修复表格排序", "更新示例截图", "复核无障碍焦点"
        };

        var rows = new StackPanel();
        var summary = new TextBlock { Classes = { "wui-caption" }, VerticalAlignment = VerticalAlignment.Center };

        void RenderPage(int page)
        {
            rows.Children.Clear();
            var start = (page - 1) * pageSize;

            for (var i = 0; i < pageSize; i++)
            {
                var index = start + i;
                var row = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("40,*,Auto"),
                    Height = 40
                };

                row.Children.Add(new TextBlock
                {
                    Text = (index + 1).ToString("00"),
                    Classes = { "wui-caption" },
                    VerticalAlignment = VerticalAlignment.Center
                });

                var title = new TextBlock
                {
                    Text = $"{taskNames[index % taskNames.Length]} · 批次 {index + 1:00}",
                    Classes = { "wui-body" },
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(title, 1);
                row.Children.Add(title);

                var badge = new Border
                {
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = new TextBlock { Text = index % 3 == 0 ? "进行中" : "已归档" }
                };
                badge.Classes.Add("wui-badge");

                if (index % 3 == 0)
                    badge.Classes.Add("accent");

                Grid.SetColumn(badge, 2);
                row.Children.Add(badge);

                rows.Children.Add(row);

                if (i < pageSize - 1)
                    rows.Children.Add(new Separator { Classes = { "wui" }, Margin = new Thickness(0) });
            }

            summary.Text = $"共 {pageCount * pageSize} 条 · 每页 {pageSize} 条 · 第 {page} / {pageCount} 页";
        }

        var pagination = Pager(pageCount, 6);
        pagination.PageChanged += (_, page) => RenderPage(page);
        RenderPage(pagination.PageIndex);

        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        head.Children.Add(new TextBlock { Text = "最近任务", Classes = { "wui-body-strong" } });
        Grid.SetColumn(summary, 1);
        head.Children.Add(summary);

        return new StackPanel
        {
            Spacing = 16,
            Width = 700,
            Children = { head, rows, pagination }
        };
    }

    private static StepBar StepBarDemo(int currentIndex, IList<string>? steps = null) => new()
    {
        Steps = steps ?? ["填写信息", "确认订单", "支付费用", "完成开通"],
        CurrentIndex = currentIndex
    };

    private static Control StepBarInteractive()
    {
        var steps = new[] { "填写信息", "确认订单", "支付费用", "完成开通" };
        var details = new[]
        {
            "填写联系人、发票抬头与配送地址。",
            "核对商品数量、优惠券和应付金额。",
            "选择支付方式并完成付款。",
            "开通成功，可以开始使用服务。"
        };

        var bar = StepBarDemo(1, steps);
        var status = new TextBlock { Classes = { "wui-caption" }, VerticalAlignment = VerticalAlignment.Center };
        var detail = new TextBlock { Classes = { "wui-body" }, TextWrapping = TextWrapping.Wrap };
        var previous = Btn("上一步", "wui");
        var next = Btn("下一步", "wui", "accent");

        void Sync()
        {
            previous.IsEnabled = bar.CurrentIndex > 0;
            next.IsEnabled = bar.CurrentIndex < steps.Length - 1;
            status.Text = $"当前第 {bar.CurrentIndex + 1} 步 / 共 {steps.Length} 步：{steps[bar.CurrentIndex]}";
            detail.Text = details[bar.CurrentIndex];
        }

        previous.Click += (_, _) =>
        {
            if (bar.CurrentIndex > 0)
                bar.CurrentIndex--;

            Sync();
        };

        next.Click += (_, _) =>
        {
            if (bar.CurrentIndex < steps.Length - 1)
                bar.CurrentIndex++;

            Sync();
        };

        Sync();

        return new StackPanel
        {
            Spacing = 20,
            Children =
            {
                bar,
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    Children = { previous, next, status }
                },
                detail
            }
        };
    }
}
