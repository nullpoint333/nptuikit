using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using ShapePath = Avalonia.Controls.Shapes.Path;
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
        InfoBarPage()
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
        Description = "20px 圆角方框 + 强调色对勾；勾选时用 StrokeDashOffset 把对勾“画”出来（180ms），禁用态不播动画。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 10,
            Children =
            {
                Check("未选中"),
                Check("已选中", isChecked: true),
                Check("已选中且禁用", isChecked: true, isEnabled: false),
                Check("未选中且禁用", isChecked: false, isEnabled: false)
            }
        },
        UsageXaml = """
            <CheckBox Classes="wui" Content="未选中" />
            <CheckBox Classes="wui" Content="已选中" IsChecked="True" />
            <CheckBox Classes="wui" Content="禁用" IsEnabled="False" IsChecked="True" />
            """,
        UsageCsharp = """
            // 复选框页演示外观；绑定时用 IsChecked="{Binding ShowHidden}"。
            """,
    };

    private static DemoPage RadioButton() => new()
    {
        Category = "输入",
        Title = "RadioButton 单选按钮",
        Description = "20px 圆形边框 + 强调色实心点。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 10,
            Children =
            {
                Radio("未选中"),
                Radio("已选中", checkedState: true),
                Radio("已选中且禁用", checkedState: true, isEnabled: false)
            }
        },
        UsageXaml = """
            <RadioButton Classes="wui" Content="选项 A" />
            <RadioButton Classes="wui" Content="选项 B" IsChecked="True" />
            """,
        UsageCsharp = """
            // 单选按钮页演示外观；绑定时各自对应一个 bool，或用枚举 + 转换器。
            """,
    };

    private static DemoPage ComboBox() => new()
    {
        Category = "输入",
        Title = "ComboBox 下拉框",
        Description = "圆角边框 + 阴影弹层，选项悬停与选中都有反馈。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 12,
            Children =
            {
                Combo("仅复制", "仅移动", "覆盖", "跳过同名"),
                Combo("按名称", "按大小", "按类型", "按修改时间")
            }
        },
        UsageXaml = """
            <ComboBox Classes="wui" SelectedIndex="0">
              <ComboBoxItem Content="仅复制" />
              <ComboBoxItem Content="仅移动" />
            </ComboBox>
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial IReadOnlyList<string> SortOptions { get; set; } =
            [
                "仅复制", "仅移动", "覆盖", "跳过同名"
            ];
            
            [ObservableProperty]
            public partial string SelectedOption { get; set; } = "仅复制";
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

    private static DemoPage NumericUpDown() => new()
    {
        Category = "输入",
        Title = "NumericUpDown 数字输入",
        Description = "和 TextBox 同款外框，右侧上下调节按钮。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 10,
            Children =
            {
                Number(3),
                Number(1024, minimum: 0, maximum: 4096, increment: 128)
            }
        },
        UsageXaml = """
            <NumericUpDown Classes="wui" Value="3" />
            <NumericUpDown Classes="wui" Minimum="0" Maximum="4096" Increment="128" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial decimal ChunkSizeKb { get; set; } = 3;
            """,
    };

    private static DemoPage Slider() => new()
    {
        Category = "输入",
        Title = "Slider 滑块",
        Description = "32px 高轨道、强调色已填充部分、圆形滑块。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 16,
            Children = { SliderControl(25), SliderControl(60), SliderControl(90) }
        },
        UsageXaml = """
            <Slider Classes="wui" Minimum="0" Maximum="100" Value="60" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial double Volume { get; set; } = 60;   // 0-100
            """,
    };

    // ---------------------------------------------------------------- 数据展示

    private static DemoPage RatePage() => new()
    {
        Category = "输入",
        Title = "Rate 星级评分",
        Description = "半星、再点清零、悬停放大 1.12（120ms 过渡）；键盘 ← → 也能打分。",
        CreatePreview = () =>
        {
            var stack = new StackPanel { Spacing = 16 };

            var half = new Rate { AllowHalf = true, Value = 3.5, ItemSize = 28 };
            var whole = new Rate { Value = 4 };
            var readOnly = new Rate { AllowHalf = true, Value = 2.5, IsReadOnly = true, ItemSize = 20 };

            stack.Children.Add(Group("半星 3.5 / 可清空", half));
            stack.Children.Add(Group("整数 4 / 只能整颗", whole));
            stack.Children.Add(Group("只读 2.5（悬停也不放大）", readOnly));

            return stack;
        },
        UsageXaml = """
            <Rate Value="{Binding Score, Mode=TwoWay}" AllowHalf="True" ItemSize="28" />
            <Rate Value="4" />
            <Rate Value="2.5" AllowHalf="True" IsReadOnly="True" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial double Score { get; set; } = 3.5;

            // 值变化（点击或键盘）
            rate.ValueChanged += (_, score) => Debug.WriteLine($"评分 {score}");
            """,
    };


    private static DemoPage ColorPickerPage() => new()
    {
        Category = "输入",
        Title = "ColorPicker 取色器",
        Description = "48×48 预览 + 十六进制输入 + H/S/V（可选 A）渐变滑条 + 20 个预设色板；拖动实时改色，色块切换 120ms 过渡。",
        CreatePreview = () =>
        {
            var status = new TextBlock { Classes = { "wui-body" } };

            var picker = new ColorPicker
            {
                Width = 320,
                HorizontalAlignment = HorizontalAlignment.Left,
                Color = Color.Parse("#0A84FF"),
                ShowHexInput = true,
                IsAlphaEnabled = true
            };

            void UpdateStatus(Color color) =>
                status.Text = $"当前颜色：#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";

            picker.ColorChanged += (_, color) => UpdateStatus(color);
            UpdateStatus(picker.Color);

            return new StackPanel
            {
                Spacing = 16,
                Children = { picker, status }
            };
        },
        UsageXaml = """
            <ColorPicker Width="320"
                         Color="{Binding PickedColor, Mode=TwoWay}"
                         ShowHexInput="True"
                         IsAlphaEnabled="False" />
            <TextBlock Classes="wui-body" Text="{Binding PickedColorText}" />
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
        Description = "条目 32px、悬停高亮、选中淡强调色（左侧 3px 强调条）。",
        CreatePreview = () =>
        {
            var list = new ListBox
            {
                Height = 170,
                ItemsSource = new[] { "报表_2026_01.xlsx", "报表_2026_02.xlsx", "日志_2026-11-28.txt", "备份.zip" },
                SelectedIndex = 1
            };
            list.Classes.Add("wui");
            return list;
        },
        UsageXaml = """
            <ListBox Classes="wui" SelectedIndex="1">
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
            """,
    };

    private static DemoPage TreeViewPage() => new()
    {
        Category = "数据展示",
        Title = "TreeView 树",
        Description = "原生 TreeView 的 WinUI 外观：32px 行高、圆角 4、悬停高亮、选中淡强调色 + 左侧 3px 强调条；展开箭头 120ms 旋转，16px/级缩进。",
        CreatePreview = () =>
        {
            var status = new TextBlock { Classes = { "wui-body" } };

            static ShapePath Icon(string kind) => new()
            {
                Data = Geometry.Parse(kind == "folder"
                    ? "M1,3 L6,3 L7.5,5 L15,5 L15,13 L1,13 Z"
                    : "M3,1 L10,1 L13,4 L13,15 L3,15 Z"),
                Classes = { "wui-tree-icon", kind }
            };

            TreeViewItem Node(string text, string kind, bool isExpanded, params TreeViewItem[] children)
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
                            Icon(kind),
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

            var treeViewFile = Node("TreeView.axaml", "file", false);
            var pickersFile = Node("Pickers.axaml", "file", false);

            var root = Node("r2-trees", "folder", true,
                Node("src", "folder", true,
                    Node("Controls", "folder", false,
                        Node("TreeView.cs", "file", false),
                        Node("Pickers.cs", "file", false)),
                    Node("Themes", "folder", true,
                        Node("WinUI", "folder", true, treeViewFile, pickersFile))),
                Node("docs", "folder", false,
                    Node("README.md", "file", false),
                    Node("treeview.png", "file", false)),
                Node("samples", "folder", false,
                    Node("NptUiKit.Demo", "folder", false)),
                Node("tests", "folder", false,
                    Node("NptUiKit.Tests", "folder", false)));

            var tree = new TreeView { Width = 480, Height = 340 };
            tree.Classes.Add("wui");
            tree.Items.Add(root);

            treeViewFile.IsSelected = true;
            status.Text = "已选中：TreeView.axaml";

            tree.SelectionChanged += (_, _) => status.Text = tree.SelectedItem is TreeViewItem { Tag: string name }
                ? $"已选中：{name}"
                : "未选中任何节点";

            static void SetExpanded(TreeViewItem item, bool expanded)
            {
                item.IsExpanded = expanded;

                foreach (var child in item.Items.OfType<TreeViewItem>())
                    SetExpanded(child, expanded);
            }

            var expandAll = Btn("全部展开", "wui", "sm");
            expandAll.Click += (_, _) => SetExpanded(root, true);

            var collapseAll = Btn("全部折叠", "wui", "sm");
            collapseAll.Click += (_, _) => SetExpanded(root, false);

            var card = new Border
            {
                Classes = { "wui-card" },
                Padding = new Thickness(12),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = new StackPanel { Spacing = 6, Children = { tree, status } }
            };

            return new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    card,
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Spacing = 8,
                        Children = { expandAll, collapseAll }
                    }
                }
            };
        },
        UsageXaml = """
            <StyleInclude Source="avares://NptUiKit/Themes/WinUI/TreeView.axaml" />

            <TreeView Classes="wui">
              <TreeViewItem Classes="wui" Header="源码" IsExpanded="True">
                <TreeViewItem Classes="wui" Header="Controls" />
                <TreeViewItem Classes="wui" Header="Themes" />
              </TreeViewItem>
            </TreeView>
            """,
        UsageCsharp = """
            var root = new TreeViewItem { Header = "源码", IsExpanded = true };
            root.Classes.Add("wui");

            var child = new TreeViewItem { Header = "Controls" };
            child.Classes.Add("wui");
            root.Items.Add(child);

            var tree = new TreeView();
            tree.Classes.Add("wui");
            tree.Items.Add(root);
            """,
    };

    private static DemoPage TableViewPage() => new()
    {
        Category = "数据展示",
        Title = "TableView 自制表格",
        Description = "上半部分是可编辑表格（一行一个 TableColumn）；下半部分复刻 ProxyBridge 的只读连接列表：SortMemberPath、模板列、右键菜单、Ctrl+C、行高/字号。",
        CreatePreview = () => new TableViewDemoView(),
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
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial List<EditableRow> Rows { get; set; } =
            [
                new() { Name = "报表_2026_01.xlsx", Kind = "表格",  Size = "128 KB", Note = "直接点进来输入" },
                new() { Name = "日志_2026-11-28.txt", Kind = "文本",  Size = "2.4 MB", Note = "点表头排序" },
                new() { Name = "备份.zip",            Kind = "压缩包", Size = "1.8 GB", Note = "拖动分隔条" },
                new() { Name = "配置.json",           Kind = "文本",  Size = "6 KB",   Note = "Enter 规整文本" },
                new() { Name = "截图.png",            Kind = "图片",  Size = "340 KB", Note = "Esc 撤销修改" }
            ];
            """
    };

    private static DemoPage TabControlPage() => new()
    {
        Category = "数据展示",
        Title = "TabControl 页签",
        Description = "选中页签下方 3px 强调色下划线。",
        CreatePreview = () =>
        {
            var tabs = new TabControl { Width = 360, Height = 150 };
            tabs.Classes.Add("wui");

            for (var i = 1; i <= 3; i++)
            {
                tabs.Items.Add(new TabItem
                {
                    Header = $"页签 {i}",
                    Classes = { "wui" },
                    Content = new TextBlock
                    {
                        Text = $"这是第 {i} 个页签的内容。",
                        Margin = new Thickness(12),
                        Classes = { "wui-body" }
                    }
                });
            }

            return tabs;
        },
        UsageXaml = """
            <TabControl Classes="wui">
              <TabItem Header="页签 1" Classes="wui">
                <TextBlock Text="内容" />
              </TabItem>
            </TabControl>
            """,
        UsageCsharp = """
            // 页签页演示外观；实际使用时绑 ItemsSource / SelectedIndex 即可。
            """,
    };

    private static DemoPage SlidingTabPage() => new()
    {
        Category = "数据展示",
        Title = "SlidingTab 滑动页签",
        Description = "一条 3px 指示条在页签之间滑动（位置 + 宽度 220ms 过渡）；窗口尺寸和字体变化时跟着重新测量，不闪烁。",
        CreatePreview = () =>
        {
            var tabs = new TabControl { Width = 520, Height = 190 };
            tabs.Classes.Add("wui");

            var headers = new[] { "概览", "详细设置", "日志与诊断", "关于" };
            var bodies = new[]
            {
                "选中的页签下面只有一条指示条，切换时从旧位置滑过来。",
                "位置由 Margin.Left 过渡，长度由 Width 过渡，两者同时进行。",
                "指示条盖在标题层上，不参与布局，所以页签文字不会被挤动。",
                "想换页签宽度？改 Header 内容即可，下一次布局会自动跟上。"
            };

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

            var next = Btn("下一个页签", "wui");
            next.Click += (_, _) => tabs.SelectedIndex = (tabs.SelectedIndex + 1) % tabs.Items.Count;

            var root = new StackPanel
            {
                Spacing = 12,
                Children = { tabs, next }
            };

            return root;
        },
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
        Description = "头部可点击展开 / 收起，内容区用同一套边框和圆角。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 10,
            Children =
            {
                ExpanderControl("高级选项", "这里是展开后的内容。可以放任意控件。", isExpanded: true),
                ExpanderControl("更多设置", "默认收起。", isExpanded: false)
            }
        },
        UsageXaml = """
            <Expander Classes="wui" Header="高级选项" IsExpanded="True">
              <TextBlock Text="展开后的内容" />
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
        Description = "卡片用圆角 + 边框 + 阴影分组内容；徽标用于状态标记。",
        CreatePreview = () =>
        {
            var card = new Border
            {
                Background = (IBrush?)Application.Current?.FindResource("Wui.LayerAlt"),
                BorderBrush = (IBrush?)Application.Current?.FindResource("Wui.CardBorder"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16),
                Child = new StackPanel
                {
                    Spacing = 10,
                    Children =
                    {
                        Row(Badge("进行中", "accent"), "复制任务 · 3 / 26 项"),
                        Row(Badge("成功", "success"), "校验完成 · BLAKE3"),
                        Row(Badge("失败", "danger"), "移动失败 · 目标被占用")
                    }
                }
            };

            return card;
        },
        UsageXaml = """
            <Border Classes="wui-card">
              <StackPanel Spacing="10">
                <Border Classes="wui-badge accent">
                  <TextBlock Text="进行中" />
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
        Description = "4px 圆角进度条，跟随强调色。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 14,
            Children = { BarRow(35), BarRow(72), BarRow(100) }
        },
        UsageXaml = """
            <ProgressBar Classes="wui" Minimum="0" Maximum="100" Value="72" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial double Progress { get; set; } = 72;   // 演示里的 72%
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
        Description = "32px 高、左侧放大镜、右侧清除按钮（有文字才淡入）；输入后按回车触发 Search，结果直接显示在页面上。",
        CreatePreview = () =>
        {
            var result = new TextBlock
            {
                Text = "输入文字后按回车搜索",
                Classes = { "wui-caption" }
            };

            var bar = new SearchBar
            {
                Width = 380,
                PlaceholderText = "搜索文件、设置或帮助…"
            };

            bar.Search += (_, text) => result.Text = string.IsNullOrWhiteSpace(text)
                ? "输入文字后按回车搜索"
                : $"搜索：{text}";

            var noClear = new SearchBar
            {
                Width = 380,
                PlaceholderText = "这里不会出现清除按钮",
                ShowClearButton = false
            };

            return new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    bar,
                    result,
                    new TextBlock
                    {
                        Text = "ShowClearButton=\"False\" 的另一种设置",
                        Classes = { "wui-caption" },
                        Margin = new Thickness(0, 6, 0, 0)
                    },
                    noClear
                }
            };
        },
        UsageXaml = """
            <SearchBar Width="380"
                       PlaceholderText="搜索文件、设置或帮助…"
                       Text="{Binding Keyword, Mode=TwoWay}" />

            <!-- 也可以直接用命令代替事件 -->
            <SearchBar PlaceholderText="搜索…"
                       Text="{Binding Keyword, Mode=TwoWay}"
                       SearchCommand="{Binding SearchCommand}" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial string Keyword { get; set; } = string.Empty;

            // 回车触发（参数是当前文本）；清除按钮清空后会把焦点还给输入框
            bar.Search += (_, text) => ResultText = $"搜索：{text}";

            // 不想监听事件时，也可以绑 SearchCommand（参数仍是当前文本）
            [RelayCommand]
            private void Search(string text) => ResultText = $"搜索：{text}";
            """,
    };

    private static DemoPage ToggleBlockPage() => new()
    {
        Category = "输入",
        Title = "ToggleBlock 可选卡片",
        Description = "整卡可点、Space/Enter 可切；选中显示强调色描边 + 6% 强调底色 + 右上角对勾（120ms 淡入缩放）。",
        CreatePreview = () =>
        {
            var cards = new List<ToggleBlock>();
            var current = new TextBlock { Classes = { "wui-caption" } };

            void Refresh() => current.Text =
                $"当前选择：{cards.FirstOrDefault(card => card.IsChecked == true)?.Title ?? "无（再点当前卡可取消）"}";

            ToggleBlock Card(string title, string description, string icon, bool isChecked)
            {
                var card = new ToggleBlock
                {
                    Title = title,
                    Description = description,
                    Icon = Geometry.Parse(icon),
                    IsChecked = isChecked,
                    Width = 420
                };

                // 单选：点中一张时把同组其余卡片关掉；再点当前卡则取消选中
                card.IsCheckedChanged += (_, _) =>
                {
                    if (card.IsChecked == true)
                    {
                        foreach (var other in cards)
                        {
                            if (!ReferenceEquals(other, card))
                                other.IsChecked = false;
                        }
                    }

                    Refresh();
                };

                cards.Add(card);
                return card;
            }

            var stack = new StackPanel { Spacing = 10 };
            stack.Children.Add(Card(
                "标准保护",
                "每日增量备份，保留最近 30 天，适合大多数项目。",
                "M12,2 L20,5.5 V12 C20,16.5 16.7,20.4 12,22 C7.3,20.4 4,16.5 4,12 V5.5 Z",
                true));
            stack.Children.Add(Card(
                "性能优先",
                "只备份源码与配置，跳过缓存和构建产物。",
                "M13,2 L4,14 H10 L9,22 L20,9 H13 Z",
                false));
            stack.Children.Add(Card(
                "长期归档",
                "每月完整快照，保留一年，占用空间较大。",
                "M12,2 L22,12 L12,22 L2,12 Z",
                false));

            Refresh();
            stack.Children.Add(current);

            return stack;
        },
        UsageXaml = """
            <!-- 一组单选项：点中一张后把其余卡片 IsChecked 置 false（见 C#） -->
            <ToggleBlock Title="标准保护"
                         Description="每日增量备份，保留最近 30 天。"
                         IsChecked="{Binding IsStandard, Mode=TwoWay}" />

            <ToggleBlock Title="性能优先"
                         Description="只备份源码与配置。"
                         Icon="{StaticResource BoltIcon}"
                         IsChecked="{Binding IsFast, Mode=TwoWay}" />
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

    private static DemoPage DateTimePickersPage() => new()
    {
        Category = "输入",
        Title = "DatePicker 日期时间",
        Description = "原生 DatePicker / TimePicker / CalendarDatePicker 的 WinUI 外观：32px 高、圆角 4、ControlFill 底 + ControlBorder 边，聚焦换强调色边框；弹出层 Layer 底、圆角 8、卡片阴影，选中项强调色实心。",
        CreatePreview = () =>
        {
            var status = new TextBlock { Classes = { "wui-body" } };

            var date = new DatePicker { Width = 300, SelectedDate = new DateTime(2026, 11, 29) };
            date.Classes.Add("wui");

            var time = new TimePicker { Width = 240, SelectedTime = new TimeSpan(14, 30, 0) };
            time.Classes.Add("wui");

            var calendarPicker = new CalendarDatePicker
            {
                Width = 240,
                SelectedDate = new DateTime(2026, 11, 29),
                PlaceholderText = "选择日期"
            };
            calendarPicker.Classes.Add("wui");

            var calendar = new Calendar { SelectedDate = new DateTime(2026, 11, 29) };
            calendar.Classes.Add("wui");

            void Refresh() => status.Text =
                $"已选：日期 {date.SelectedDate?.ToString("yyyy-MM-dd") ?? "（未选）"} · " +
                $"时间 {time.SelectedTime?.ToString(@"hh\:mm") ?? "（未选）"} · " +
                $"日历 {calendarPicker.SelectedDate?.ToString("yyyy-MM-dd") ?? "（未选）"}";

            date.SelectedDateChanged += (_, _) => Refresh();
            time.SelectedTimeChanged += (_, _) => Refresh();

            calendarPicker.SelectedDateChanged += (_, _) =>
            {
                calendar.SelectedDate = calendarPicker.SelectedDate;
                Refresh();
            };

            calendar.PropertyChanged += (_, e) =>
            {
                if (e.Property != Calendar.SelectedDateProperty)
                    return;

                calendarPicker.SelectedDate = calendar.SelectedDate;
                Refresh();
            };

            Refresh();

            var fields = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 16,
                Children =
                {
                    Group("DatePicker 日期", date),
                    Group("TimePicker 时间", time),
                    Group("CalendarDatePicker 日期", calendarPicker)
                }
            };

            return new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    fields,
                    status,
                    Group("弹出日历样式预览（可直接点一天）", calendar)
                }
            };
        },
        UsageXaml = """
            <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Pickers.axaml" />

            <DatePicker Classes="wui" SelectedDate="{Binding DueDate, Mode=TwoWay}" />
            <TimePicker Classes="wui" SelectedTime="{Binding AlarmTime, Mode=TwoWay}" />
            <CalendarDatePicker Classes="wui" SelectedDate="{Binding DueDate, Mode=TwoWay}"
                                PlaceholderText="选择日期" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial DateTime? DueDate { get; set; } = new(2026, 11, 29);

            [ObservableProperty]
            public partial TimeSpan? AlarmTime { get; set; } = new(14, 30, 0);
            """,
    };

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
        Description = "上一页 / 下一页箭头 + 页码按钮，页数多时自动用「…」折叠；当前页强调色实心，箭头到边界自动禁用。",
        CreatePreview = () =>
        {
            const int pageCount = 12;
            const int pageSize = 5;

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

            var pagination = new Pagination { PageCount = pageCount, PageIndex = 6 };
            pagination.PageChanged += (_, page) => RenderPage(page);
            RenderPage(pagination.PageIndex);

            var head = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            head.Children.Add(new TextBlock { Text = "最近任务", Classes = { "wui-body-strong" } });
            Grid.SetColumn(summary, 1);
            head.Children.Add(summary);

            return new StackPanel
            {
                Spacing = 16,
                Width = 720,
                Children = { head, rows, pagination }
            };
        },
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
        Description = "横向步骤条：已完成是强调色实心圆 + 对勾，当前是强调色描边 + 序号，未开始为灰色；连接线跟着当前步变色。",
        CreatePreview = () =>
        {
            var steps = new[] { "填写信息", "确认订单", "支付费用", "完成开通" };
            var details = new[]
            {
                "填写联系人、发票抬头与配送地址。",
                "核对商品数量、优惠券和应付金额。",
                "选择支付方式并完成付款。",
                "开通成功，可以开始使用服务。"
            };

            var bar = new StepBar { Steps = steps, CurrentIndex = 1 };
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

            var actions = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Children = { previous, next, status }
            };

            return new StackPanel
            {
                Spacing = 24,
                Width = 720,
                Children = { bar, actions, detail }
            };
        },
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

    private static CheckBox Check(string text, bool isChecked = false, bool isEnabled = true)
    {
        var check = new CheckBox { Content = text, IsChecked = isChecked, IsEnabled = isEnabled };
        check.Classes.Add("wui");
        return check;
    }

    private static RadioButton Radio(string text, bool checkedState = false, bool isEnabled = true)
    {
        var radio = new RadioButton { Content = text, IsChecked = checkedState, IsEnabled = isEnabled, GroupName = "demo" };
        radio.Classes.Add("wui");
        return radio;
    }

    private static ComboBox Combo(params string[] items)
    {
        var combo = new ComboBox { ItemsSource = items, SelectedIndex = 0 };
        combo.Classes.Add("wui");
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

    private static NumericUpDown Number(double value, double minimum = 0, double maximum = 100, double increment = 1)
    {
        var number = new NumericUpDown
        {
            Value = (decimal)value,
            Minimum = (decimal)minimum,
            Maximum = (decimal)maximum,
            Increment = (decimal)increment
        };
        number.Classes.Add("wui");
        return number;
    }

    private static Slider SliderControl(double value)
    {
        var slider = new Slider { Minimum = 0, Maximum = 100, Value = value, Width = 320 };
        slider.Classes.Add("wui");
        return slider;
    }

    private static Expander ExpanderControl(string header, string content, bool isExpanded)
    {
        var expander = new Expander
        {
            Header = header,
            IsExpanded = isExpanded,
            Width = 360,
            Content = new TextBlock
            {
                Text = content,
                Margin = new Thickness(12, 4, 12, 8),
                Classes = { "wui-body" }
            }
        };
        expander.Classes.Add("wui");
        return expander;
    }

    private static Border Badge(string text, string variant)
    {
        var badge = new Border
        {
            Classes = { "wui-badge", variant },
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

    private static ProgressBar Bar(double value)
    {
        var bar = new ProgressBar
        {
            Minimum = 0,
            Maximum = 100,
            Value = value,
            Width = 300,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        bar.Classes.Add("wui");
        return bar;
    }

    /// <summary>带百分比标签的进度条：标签定宽，三条的左缘对齐。</summary>
    private static StackPanel BarRow(double value) => new()
    {
        Orientation = Orientation.Horizontal,
        Spacing = 12,
        HorizontalAlignment = HorizontalAlignment.Left,
        Children =
        {
            new TextBlock
            {
                Text = $"{value:0}%",
                Width = 40,
                Classes = { "wui-label" },
                VerticalAlignment = VerticalAlignment.Center
            },
            Bar(value)
        }
    };
}
