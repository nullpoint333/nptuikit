using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using NptUiKit.Demo.Views;

namespace NptUiKit.Demo;

/// <summary>所有演示页。加控件只需要在 <see cref="All"/> 里追加一项。</summary>
public static class DemoPages
{
    public static IReadOnlyList<DemoPage> All { get; } =
    [
        Typography(),
        Colors(),
        Separator(),
        NativeShowcase(),
        Button(),
        ToggleButton(),
        CheckBox(),
        ComboBox(),
        TextBox(),
        ListBox(),
        CardAndBadge(),
        ProgressBar(),
        ToolTipsDemo()
    ];

    // ---------------------------------------------------------------- 基础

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
        Usage = """
            <TextBlock Classes="wui-display" Text="显示文字" />
            <TextBlock Classes="wui-title-large" Text="大标题" />
            <TextBlock Classes="wui-title" Text="页面标题" />
            <TextBlock Classes="wui-subtitle" Text="小节标题" />
            <TextBlock Classes="wui-body-large" Text="较大正文" />
            <TextBlock Classes="wui-body-strong" Text="强调正文" />
            <TextBlock Classes="wui-body" Text="正文文字" />
            <TextBlock Classes="wui-caption" Text="说明文字" />
            """
    };

    private static DemoPage Colors() => new()
    {
        Category = "基础",
        Title = "颜色 Colors",
        Description = "Wui.* 色板与系统主题资源一一对应，深浅两套随主题切换。",
        CreatePreview = () => new ColorSwatchesView(),
        Usage = """
            <Border Background="{DynamicResource Wui.Accent}" />
            <TextBlock Classes="wui-body" Text="强调色文字" Foreground="{DynamicResource Wui.Accent}" />
            """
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
        Usage = """
            <Separator Classes="wui" />
            """
    };

    // ---------------------------------------------------------------- 原生控件

    private static DemoPage NativeShowcase() => new()
    {
        Category = "原生",
        Title = "Avalonia 原生控件",
        Description = "不加任何自定义样式时的默认外观（Fluent 主题），用来和 wui 样式对比。",
        CreatePreview = () =>
        {
            var wrap = new WrapPanel { Orientation = Orientation.Horizontal };

            void Add(Control control)
            {
                control.Margin = new Thickness(0, 0, 12, 12);
                wrap.Children.Add(control);
            }

            Add(new Button { Content = "Button" });

            var toggle = new ToggleButton { Content = "ToggleButton" };
            Add(toggle);

            Add(new CheckBox { Content = "CheckBox", IsChecked = true });
            Add(new RadioButton { Content = "RadioButton", IsChecked = true, GroupName = "native" });

            Add(new ComboBox { ItemsSource = new[] { "ComboBox", "第二项" }, SelectedIndex = 0, MinWidth = 140 });
            Add(new TextBox { Text = "TextBox", Width = 150 });
            Add(new NumericUpDown { Value = 3, Width = 130 });

            Add(new Slider { Width = 150, Minimum = 0, Maximum = 10, Value = 4 });
            Add(new ProgressBar { Width = 150, Minimum = 0, Maximum = 100, Value = 45, VerticalAlignment = VerticalAlignment.Center });

            Add(new ListBox
            {
                Width = 160,
                Height = 80,
                ItemsSource = new[] { "ListBox 1", "ListBox 2" },
                SelectedIndex = 0
            });

            Add(new Expander
            {
                Width = 220,
                Header = "Expander",
                Content = new TextBlock { Text = "展开后的内容", Margin = new Thickness(8) }
            });

            var tabs = new TabControl { Width = 240, Height = 110 };
            tabs.Items.Add(new TabItem { Header = "页签 1", Content = new TextBlock { Text = "内容 1", Margin = new Thickness(8) } });
            tabs.Items.Add(new TabItem { Header = "页签 2", Content = new TextBlock { Text = "内容 2", Margin = new Thickness(8) } });
            Add(tabs);

            Add(new CalendarDatePicker { Width = 180, PlaceholderText = "选择日期" });

            return wrap;
        },
        Usage = """
            <!-- 不加 Classes，就是 Avalonia 默认（Fluent）外观 -->
            <Button Content="Button" />
            <CheckBox Content="CheckBox" IsChecked="True" />
            <ComboBox SelectedIndex="0">
              <ComboBoxItem Content="ComboBox" />
            </ComboBox>
            <Slider Width="150" Maximum="10" Value="4" />
            <TabControl Width="240" Height="110">
              <TabItem Header="页签 1" />
            </TabControl>
            """
    };

    // ---------------------------------------------------------------- 按钮

    private static DemoPage Button() => new()
    {
        Category = "按钮",
        Title = "Button 按钮",
        Description = "默认 / 强调 / 危险 / 无边框 / 链接 / 图标六种外观，另有 sm、lg 两种尺寸；下面是同款原生按钮对比。",
        CreatePreview = () =>
        {
            var styled = new WrapPanel { Orientation = Orientation.Horizontal };

            void Add(Control control)
            {
                control.Margin = new Thickness(0, 0, 8, 8);
                styled.Children.Add(control);
            }

            Add(Btn("默认", "wui"));
            Add(Btn("强调", "wui", "accent"));
            Add(Btn("危险", "wui", "danger"));
            Add(Btn("无边框", "wui", "subtle"));
            Add(Btn("链接", "wui", "link"));
            Add(Btn("小号", "wui", "sm"));
            Add(Btn("大号", "wui", "lg"));

            var icon = new Button { Content = "+" };
            icon.Classes.AddRange(["wui", "icon"]);
            Add(icon);

            var disabled = new Button { Content = "禁用", IsEnabled = false };
            disabled.Classes.Add("wui");
            Add(disabled);

            var native = new WrapPanel { Orientation = Orientation.Horizontal };
            foreach (var text in new[] { "Button", "Accent", "Disabled" })
            {
                var b = new Button
                {
                    Content = text,
                    Margin = new Thickness(0, 0, 8, 8),
                    IsEnabled = text != "Disabled"
                };
                native.Children.Add(b);
            }

            return Compare(styled, native);
        },
        Usage = """
            <Button Classes="wui" Content="默认" />
            <Button Classes="wui accent" Content="强调" />
            <Button Classes="wui danger" Content="危险" />
            <Button Classes="wui subtle" Content="无边框" />
            <Button Classes="wui link" Content="链接" />
            <Button Classes="wui icon" Content="+" />
            <Button Classes="wui sm" Content="小号" />
            <Button Classes="wui lg" Content="大号" />

            <!-- 对比：原生 -->
            <Button Content="Button" />
            """
    };

    private static DemoPage ToggleButton() => new()
    {
        Category = "按钮",
        Title = "ToggleButton 开关按钮",
        Description = "普通模式选中变强调色；switch 变体是开关。",
        CreatePreview = () =>
        {
            var styled = new StackPanel { Spacing = 12 };

            var toggle = new ToggleButton { Content = "普通开关" };
            toggle.Classes.Add("wui");

            var on = new ToggleButton { Content = "已选中", IsChecked = true };
            on.Classes.AddRange(["wui", "accent"]);

            var knob = new ToggleButton { IsChecked = true };
            knob.Classes.AddRange(["wui", "switch"]);

            styled.Children.Add(toggle);
            styled.Children.Add(on);
            styled.Children.Add(knob);

            var native = new StackPanel { Spacing = 12 };
            native.Children.Add(new ToggleButton { Content = "ToggleButton" });
            native.Children.Add(new ToggleButton { Content = "Checked", IsChecked = true });

            return Compare(styled, native);
        },
        Usage = """
            <ToggleButton Classes="wui" Content="普通开关" />
            <ToggleButton Classes="wui accent" Content="已选中" IsChecked="True" />
            <ToggleButton Classes="wui switch" IsChecked="True" />

            <!-- 对比：原生 -->
            <ToggleButton Content="ToggleButton" />
            """
    };

    // ---------------------------------------------------------------- 输入

    private static DemoPage CheckBox() => new()
    {
        Category = "输入",
        Title = "CheckBox 复选框",
        Description = "20px 圆角方框 + 强调色对勾，支持禁用状态。",
        CreatePreview = () =>
        {
            var styled = new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    Check("未选中"),
                    Check("已选中", isChecked: true),
                    Check("已选中且禁用", isChecked: true, isEnabled: false),
                    Check("未选中且禁用", isChecked: false, isEnabled: false)
                }
            };

            var native = new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    new CheckBox { Content = "CheckBox" },
                    new CheckBox { Content = "Checked", IsChecked = true },
                    new CheckBox { Content = "Disabled", IsChecked = true, IsEnabled = false }
                }
            };

            return Compare(styled, native);
        },
        Usage = """
            <CheckBox Classes="wui" Content="未选中" />
            <CheckBox Classes="wui" Content="已选中" IsChecked="True" />
            <CheckBox Classes="wui" Content="禁用" IsEnabled="False" IsChecked="True" />

            <!-- 对比：原生 -->
            <CheckBox Content="CheckBox" />
            """
    };

    private static DemoPage ComboBox() => new()
    {
        Category = "输入",
        Title = "ComboBox 下拉框",
        Description = "圆角边框 + 阴影弹层，选项悬停与选中都有反馈。",
        CreatePreview = () =>
        {
            var combo = new ComboBox
            {
                ItemsSource = new[] { "仅复制", "仅移动", "覆盖", "跳过同名" },
                SelectedIndex = 0
            };
            combo.Classes.Add("wui");

            var wide = new ComboBox
            {
                ItemsSource = new[] { "按名称", "按大小", "按类型", "按修改时间" },
                SelectedIndex = 2
            };
            wide.Classes.Add("wui");

            var styled = new StackPanel { Spacing = 12, Children = { combo, wide } };

            var native = new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new ComboBox { ItemsSource = new[] { "ComboBox", "第二项" }, SelectedIndex = 0 },
                    new ComboBox { ItemsSource = new[] { "ComboBox 2" }, SelectedIndex = 0 }
                }
            };

            return Compare(styled, native);
        },
        Usage = """
            <ComboBox Classes="wui" SelectedIndex="0">
              <ComboBoxItem Content="仅复制" />
            </ComboBox>

            <!-- 对比：原生 -->
            <ComboBox SelectedIndex="0">
              <ComboBoxItem Content="ComboBox" />
            </ComboBox>
            """
    };

    private static DemoPage TextBox() => new()
    {
        Category = "输入",
        Title = "TextBox 输入框",
        Description = "32px 高、圆角 4；聚焦时背景与底部强调线变化。",
        CreatePreview = () =>
        {
            var styled = new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    Input("普通输入框", "这里输入内容"),
                    Input(string.Empty, "搜索文件…")
                }
            };

            var native = new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    new TextBox { Text = "TextBox", Width = 260 },
                    new TextBox { PlaceholderText = "Watermark", Width = 260 }
                }
            };

            return Compare(styled, native);
        },
        Usage = """
            <TextBox Classes="wui" Text="这里输入内容" />
            <TextBox Classes="wui" PlaceholderText="搜索文件…" />

            <!-- 对比：原生 -->
            <TextBox Text="TextBox" />
            """
    };

    // ---------------------------------------------------------------- 数据展示

    private static DemoPage ListBox() => new()
    {
        Category = "数据展示",
        Title = "ListBox 列表",
        Description = "条目圆角、悬停高亮、选中淡强调色（左侧 3px 强调条）。",
        CreatePreview = () =>
        {
            var list = new ListBox
            {
                Height = 150,
                ItemsSource = new[] { "报表_2026_01.xlsx", "报表_2026_02.xlsx", "日志_2026-11-28.txt", "备份.zip" },
                SelectedIndex = 1
            };
            list.Classes.Add("wui");

            var native = new ListBox
            {
                Height = 150,
                ItemsSource = new[] { "报表_2026_01.xlsx", "报表_2026_02.xlsx", "日志_2026-11-28.txt", "备份.zip" },
                SelectedIndex = 1
            };

            return Compare(new StackPanel { Children = { list } }, new StackPanel { Children = { native } });
        },
        Usage = """
            <ListBox Classes="wui" SelectedIndex="1">
              <ListBoxItem Content="报表_2026_01.xlsx" />
            </ListBox>

            <!-- 对比：原生 -->
            <ListBox SelectedIndex="1">
              <ListBoxItem Content="报表_2026_01.xlsx" />
            </ListBox>
            """
    };

    private static DemoPage CardAndBadge() => new()
    {
        Category = "数据展示",
        Title = "Card 卡片 / Badge 徽标",
        Description = "卡片用圆角 + 边框 + 阴影分组内容；徽标用于状态标记（原生没有对应控件）。",
        CreatePreview = () =>
        {
            var card = new Border
            {
                Classes = { "wui-card" },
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
        Usage = """
            <Border Classes="wui-card">
              <StackPanel Spacing="10">
                <Border Classes="wui-badge accent">
                  <TextBlock Text="进行中" />
                </Border>
              </StackPanel>
            </Border>
            """
    };

    private static DemoPage ProgressBar() => new()
    {
        Category = "数据展示",
        Title = "ProgressBar 进度条",
        Description = "4px 圆角进度条，跟随强调色。",
        CreatePreview = () =>
        {
            var styled = new StackPanel { Spacing = 14, Children = { Bar(35), Bar(72), Bar(100) } };
            var native = new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    new ProgressBar { Minimum = 0, Maximum = 100, Value = 35, Width = 300 },
                    new ProgressBar { Minimum = 0, Maximum = 100, Value = 72, Width = 300 }
                }
            };

            return Compare(styled, native);
        },
        Usage = """
            <ProgressBar Classes="wui" Minimum="0" Maximum="100" Value="72" />

            <!-- 对比：原生 -->
            <ProgressBar Minimum="0" Maximum="100" Value="72" />
            """
    };

    // ---------------------------------------------------------------- 反馈

    private static DemoPage ToolTipsDemo() => new()
    {
        Category = "反馈",
        Title = "ToolTip 提示",
        Description = "鼠标悬停时出现的圆角浮层，任意控件都可以设置 ToolTip.Tip。",
        CreatePreview = () =>
        {
            var button = Btn("悬停我看提示", "wui", "accent");

            var input = new TextBox { Text = "输入框也有提示", Width = 220 };
            input.Classes.Add("wui");

            var native = new Button { Content = "原生按钮提示" };

            Avalonia.Controls.ToolTip.SetTip(button, "这里是按钮的提示文字");
            Avalonia.Controls.ToolTip.SetTip(input, "这里是输入框的提示文字");
            Avalonia.Controls.ToolTip.SetTip(native, "原生控件的提示");

            return Compare(
                new StackPanel { Spacing = 12, Children = { button, input } },
                new StackPanel { Spacing = 12, Children = { native } });
        },
        Usage = """
            <Button Classes="wui accent"
                    Content="悬停我看提示"
                    ToolTip.Tip="这里是按钮的提示文字" />
            """
    };

    // ---------------------------------------------------------------- 辅助

    /// <summary>「wui 样式」和「原生」上下对照。</summary>
    private static Control Compare(Control styled, Control native)
    {
        var panel = new StackPanel { Spacing = 10 };

        panel.Children.Add(SectionTitle("wui 样式"));
        panel.Children.Add(styled);
        panel.Children.Add(new Separator { Classes = { "wui" }, Margin = new Thickness(0, 6) });
        panel.Children.Add(SectionTitle("Avalonia 原生"));
        panel.Children.Add(native);

        return panel;
    }

    private static TextBlock SectionTitle(string text)
    {
        var block = new TextBlock { Text = text };
        block.Classes.Add("wui-caption");
        return block;
    }

    private static TextBlock Text(string text) => new() { Text = text, Classes = { "wui-label" } };

    private static Button Btn(string text, params string[] classes)
    {
        var button = new Button { Content = text };
        button.Classes.AddRange(classes);
        return button;
    }

    private static CheckBox Check(string text, bool isChecked = false, bool isEnabled = true)
    {
        var check = new CheckBox { Content = text, IsChecked = isChecked, IsEnabled = isEnabled };
        check.Classes.Add("wui");
        return check;
    }

    private static TextBox Input(string text, string placeholder)
    {
        var input = new TextBox { Text = text, PlaceholderText = placeholder, Width = 260 };
        input.Classes.Add("wui");
        return input;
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
        var bar = new ProgressBar { Minimum = 0, Maximum = 100, Value = value, Width = 300 };
        bar.Classes.Add("wui");
        return bar;
    }
}
