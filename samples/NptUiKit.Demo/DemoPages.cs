using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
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
        CheckBox(),
        RadioButton(),
        ComboBox(),
        TextBox(),
        NumericUpDown(),
        Slider(),
        ListBox(),
        TableViewPage(),
        TabControlPage(),
        ExpanderPage(),
        CardAndBadge(),
        ProgressBar(),
        ToolTipsDemo()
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
        Description = "默认 / 强调 / 危险 / 无边框 / 链接 / 图标六种外观，另有 sm、lg 两种尺寸。",
        CreatePreview = () =>
        {
            var wrap = new WrapPanel { Orientation = Orientation.Horizontal };

            void Add(Control control)
            {
                control.Margin = new Thickness(0, 0, 8, 8);
                wrap.Children.Add(control);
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

            return wrap;
        },
        UsageXaml = """
            <Button Classes="wui" Content="默认" />
            <Button Classes="wui accent" Content="强调" />
            <Button Classes="wui danger" Content="危险" />
            <Button Classes="wui subtle" Content="无边框" />
            <Button Classes="wui link" Content="链接" />
            <Button Classes="wui icon" Content="+" />
            <Button Classes="wui sm" Content="小号" />
            <Button Classes="wui lg" Content="大号" />
            """,
        UsageCsharp = """
            // 按钮页只演示外观与鼠标状态，ViewModel 里对应的就是命令（XAML 绑定 Command）。
            """,
    };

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

    // ---------------------------------------------------------------- 输入

    private static DemoPage CheckBox() => new()
    {
        Category = "输入",
        Title = "CheckBox 复选框",
        Description = "20px 圆角方框 + 强调色对勾；演示分组 + 三态「全选」联动、禁用状态。",
        CreatePreview = () =>
        {
            var selectAll = new CheckBox { Content = "全选", IsThreeState = true };
            selectAll.Classes.Add("wui");

            var showHidden = Check("显示隐藏文件");
            var showSystem = Check("显示系统文件");
            var showExt = Check("显示扩展名");

            var children = new[] { showHidden, showSystem, showExt };

            void SyncParent()
            {
                var checkedCount = children.Count(item => item.IsChecked == true);
                selectAll.IsChecked = checkedCount == 0 ? false
                    : checkedCount == children.Length ? true
                    : null;
            }

            selectAll.IsCheckedChanged += (_, _) =>
            {
                if (selectAll.IsChecked is not { } value)
                    return;

                foreach (var child in children)
                    child.IsChecked = value;
            };

            foreach (var child in children)
                child.IsCheckedChanged += (_, _) => SyncParent();

            var advanced = new[]
            {
                Check("覆盖同名文件", isChecked: true),
                Check("保留时间戳"),
                Check("禁用且已选中", isChecked: true, isEnabled: false)
            };

            return new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    SectionTitle("常规（分组 + 三态全选）"),
                    selectAll,
                    new Border { Margin = new Thickness(24, 0, 0, 0), Child = new StackPanel { Spacing = 8, Children = { showHidden, showSystem, showExt } } },
                    SectionTitle("高级"),
                    new StackPanel { Spacing = 8, Children = { advanced[0], advanced[1], advanced[2] } }
                }
            };
        },
        UsageXaml = """
            <!-- 三态全选 -->
            <CheckBox Classes="wui" Content="全选" IsThreeState="True" IsChecked="{Binding AllChecked}" />

            <!-- 分组：缩进 + 小标题 -->
            <TextBlock Classes="wui-body-strong" Text="常规" />
            <CheckBox Classes="wui" Content="显示隐藏文件" IsChecked="{Binding ShowHidden}" />
            <CheckBox Classes="wui" Content="显示系统文件" IsChecked="{Binding ShowSystem}" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial bool? AllChecked { get; set; }

            [ObservableProperty]
            public partial bool ShowHidden { get; set; }

            partial void OnShowHiddenChanged(bool value) => RecomputeAll();
            """
    };

    private static DemoPage RadioButton() => new()
    {
        Category = "输入",
        Title = "RadioButton 单选按钮",
        Description = "20px 圆形边框 + 强调色实心点。",
        CreatePreview = () =>
        {
            var groupA = new[]
            {
                Radio("未选中"),
                Radio("已选中", checkedState: true),
                Radio("已选中且禁用", checkedState: true, isEnabled: false)
            };

            var groupB = new[]
            {
                Radio("分组二 · 选项 A", groupName: "demo-b"),
                Radio("分组二 · 选项 B", groupName: "demo-b", checkedState: true)
            };

            return new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    SectionTitle("分组一"),
                    new StackPanel { Spacing = 8, Children = { groupA[0], groupA[1], groupA[2] } },
                    SectionTitle("分组二（独立 GroupName）"),
                    new StackPanel { Spacing = 8, Children = { groupB[0], groupB[1] } }
                }
            };
        },
        UsageXaml = """
            <RadioButton Classes="wui" GroupName="g1" Content="分组一 · A" />
            <RadioButton Classes="wui" GroupName="g1" Content="分组一 · B" IsChecked="True" />
            <RadioButton Classes="wui" GroupName="g2" Content="分组二 · A" />
            """,
        UsageCsharp = """
            // 单选按钮页演示外观；绑定时各自对应一个 bool，或用枚举 + 转换器。
            """,
    };

    private static DemoPage ComboBox() => new()
    {
        Category = "输入",
        Title = "ComboBox 下拉框",
        Description = "普通下拉、可搜索下拉（带箭头：点箭头展开全部，输入即筛选）、禁用态。",
        CreatePreview = () =>
        {
            var search = new Npt.UiKit.Controls.SearchComboBox
            {
                PlaceholderText = "输入关键字搜索…",
                ItemsSource = new[] { "按名称", "按大小", "按类型", "按修改时间", "按扩展名" }
            };

            var disabled = new ComboBox { ItemsSource = new[] { "禁用状态" }, SelectedIndex = 0, IsEnabled = false };
            disabled.Classes.Add("wui");

            return new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    SectionTitle("普通下拉"),
                    Combo("仅复制", "仅移动", "覆盖", "跳过同名"),
                    SectionTitle("可搜索下拉（点箭头展开 / 输入即筛选）"),
                    search,
                    SectionTitle("禁用态"),
                    disabled
                }
            };
        },
        UsageXaml = """
            <!-- 普通下拉 -->
            <ComboBox Classes="wui" SelectedIndex="0">
              <ComboBoxItem Content="仅复制" />
              <ComboBoxItem Content="仅移动" />
            </ComboBox>

            <!-- 可搜索下拉：带箭头，点箭头展开全部，输入即筛选 -->
            <SearchComboBox ItemsSource="{Binding SortOptions}"
                            PlaceholderText="输入关键字搜索…" />

            <!-- 禁用 -->
            <ComboBox Classes="wui" IsEnabled="False" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial IReadOnlyList<string> SortOptions { get; set; } =
            [
                "按名称", "按大小", "按类型", "按修改时间", "按扩展名"
            ];
            """
    };

    private static DemoPage TextBox() => new()
    {
        Category = "输入",
        Title = "TextBox 输入框",
        Description = "32px 高、圆角 4；聚焦时背景与底部强调线变化。",
        CreatePreview = () =>
        {
            var multiline = new TextBox
            {
                Text = "多行文本输入框\n第二行",
                AcceptsReturn = true,
                Height = 84,
                Width = 300
            };
            multiline.Classes.Add("wui");

            var password = new TextBox { PasswordChar = '●', Text = "secret123", Width = 220 };
            password.Classes.Add("wui");

            var disabled = new TextBox { Text = "禁用状态", Width = 220, IsEnabled = false };
            disabled.Classes.Add("wui");

            return new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    SectionTitle("单行 / 占位符 / 只读"),
                    Input("普通输入框", "这里输入内容"),
                    Input(string.Empty, "搜索文件…"),
                    Input("只读输入框", string.Empty, isReadOnly: true),
                    SectionTitle("多行"),
                    multiline,
                    SectionTitle("密码 / 禁用"),
                    password,
                    disabled
                }
            };
        },
        UsageXaml = """
            <TextBox Classes="wui" Text="这里输入内容" />
            <TextBox Classes="wui" PlaceholderText="搜索文件…" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial string FileName { get; set; } = "这里输入内容";
            
            [ObservableProperty]
            public partial string Placeholder { get; set; } = "搜索文件…";
            """,
    };

    private static DemoPage NumericUpDown() => new()
    {
        Category = "输入",
        Title = "NumericUpDown 数字输入",
        Description = "和 TextBox 同款外框，右侧上下调节按钮。",
        CreatePreview = () =>
        {
            var formatted = Number(1234567, minimum: 0, maximum: 9999999, increment: 1000);
            formatted.FormatString = "N0";

            var disabled = Number(8);
            disabled.IsEnabled = false;

            return new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    SectionTitle("普通 / 带步进"),
                    Number(3),
                    Number(1024, minimum: 0, maximum: 4096, increment: 128),
                    SectionTitle("格式化（N0）"),
                    formatted,
                    SectionTitle("禁用"),
                    disabled
                }
            };
        },
        UsageXaml = """
            <NumericUpDown Classes="wui" Value="3" />
            <NumericUpDown Classes="wui" Minimum="0" Maximum="9999999"
                           Increment="1000" FormatString="N0" />
            <NumericUpDown Classes="wui" Value="8" IsEnabled="False" />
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

            var multi = new ListBox
            {
                Height = 120,
                SelectionMode = SelectionMode.Multiple,
                ItemsSource = new[] { "项目 A", "项目 B", "项目 C", "项目 D" }
            };
            multi.Classes.Add("wui");
            multi.SelectedItems?.Add("项目 B");
            multi.SelectedItems?.Add("项目 C");

            return new StackPanel
            {
                Spacing = 12,
                Children = { SectionTitle("单选"), list, SectionTitle("多选"), multi }
            };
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
                <TableColumn Header="名称" Property="Name" Width="*">
                  <!-- 表头右键菜单可以自定义并绑定命令 -->
                  <TableColumn.HeaderFlyout>
                    <MenuFlyout>
                      <MenuItem Header="按名称排序（命令）" Command="{Binding SortByNameCommand}" />
                      <MenuItem Header="清空所有备注（命令）" Command="{Binding ClearAllNotesCommand}" />
                    </MenuFlyout>
                  </TableColumn.HeaderFlyout>
                </TableColumn>
                <TableColumn Header="类型" Property="Kind" Width="120" />
                <TableColumn Header="大小" Property="Size" Width="110" />
                <TableColumn Header="备注" Property="Note" Width="200" IsReadOnly="True">
                  <!-- 单元格右键菜单（列级） -->
                  <TableColumn.CellFlyout>
                    <MenuFlyout>
                      <MenuItem Header="复制备注" Click="CopyNote" />
                      <MenuItem Header="清空备注" Click="ClearNote" />
                    </MenuFlyout>
                  </TableColumn.CellFlyout>
                </TableColumn>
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
                    IsEnabled = i != 3,
                    Content = new TextBlock
                    {
                        Text = i == 3 ? "这个页签是禁用状态。" : $"这是第 {i} 个页签的内容。",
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

    private static DemoPage ExpanderPage() => new()
    {
        Category = "数据展示",
        Title = "Expander 折叠面板",
        Description = "头部可点击展开 / 收起，内容区用同一套边框和圆角。",
        CreatePreview = () =>
        {
            var inner = ExpanderControl("内层折叠", "嵌套在里面的折叠面板。", isExpanded: false);
            inner.Width = double.NaN;
            inner.Margin = new Thickness(12, 8, 12, 8);

            var outer = new Expander
            {
                Header = "外层折叠（可嵌套）",
                IsExpanded = true,
                Width = 360,
                Content = new StackPanel
                {
                    Spacing = 8,
                    Children =
                    {
                        new TextBlock { Text = "外层内容", Margin = new Thickness(12, 4, 12, 0), Classes = { "wui-body" } },
                        inner
                    }
                }
            };
            outer.Classes.Add("wui");

            var disabled = ExpanderControl("禁用状态", "不可展开。", isExpanded: false);
            disabled.IsEnabled = false;

            return new StackPanel
            {
                Spacing = 10,
                Children =
                {
                    ExpanderControl("高级选项", "这里是展开后的内容。可以放任意控件。", isExpanded: true),
                    outer,
                    disabled
                }
            };
        },
        UsageXaml = """
            <Expander Classes="wui" Header="外层（可嵌套）" IsExpanded="True">
              <StackPanel Spacing="8" Margin="12,4">
                <TextBlock Text="外层内容" />
                <Expander Classes="wui" Header="内层" IsExpanded="False">
                  <TextBlock Text="内层内容" Margin="12,4" />
                </Expander>
              </StackPanel>
            </Expander>
            <Expander Classes="wui" Header="禁用状态" IsEnabled="False" />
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

            var selected = new Border
            {
                Classes = { "wui-card", "selected" },
                Margin = new Thickness(0, 12, 0, 0),
                Child = Row(Badge("已选中", "accent"), "选中态卡片（强调色边框）")
            };

            return new StackPanel { Spacing = 0, Children = { card, selected } };
        },
        UsageXaml = """
            <Border Classes="wui-card">
              <StackPanel Spacing="10">
                <Border Classes="wui-badge accent">
                  <TextBlock Text="进行中" />
                </Border>
              </StackPanel>
            </Border>

            <!-- 选中态卡片 -->
            <Border Classes="wui-card selected">
              <TextBlock Text="已选中" />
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
        Description = "4px 圆角进度条；另外演示带百分比数字的版本，以及与 Slider 联动（可拖动改进度）的版本。",
        CreatePreview = () =>
        {
            var plain = new StackPanel { Spacing = 12, Children = { Bar(35), Bar(72), Bar(100) } };

            var slider = SliderControl(45);
            var linked = Bar(45);
            slider.PropertyChanged += (_, args) =>
            {
                if (args.Property == Avalonia.Controls.Slider.ValueProperty)
                    linked.Value = slider.Value;
            };

            var linkedPanel = new StackPanel
            {
                Spacing = 10,
                Children = { slider, linked }
            };

            return new StackPanel
            {
                Spacing = 18,
                Children =
                {
                    SectionTitle("普通进度条"),
                    plain,
                    SectionTitle("带百分比数字"),
                    LabeledBar(35),
                    LabeledBar(72),
                    SectionTitle("与 Slider 联动（可拖动）"),
                    linkedPanel
                }
            };
        },
        UsageXaml = """
            <!-- 带数字：ProgressBar 上叠一个 TextBlock -->
            <Grid Width="300">
              <ProgressBar Classes="wui" Minimum="0" Maximum="100" Value="72" />
              <TextBlock Text="72%" FontSize="11"
                         HorizontalAlignment="Center" VerticalAlignment="Center" />
            </Grid>

            <!-- 与 Slider 联动：两者绑同一个值 -->
            <Slider Classes="wui" Minimum="0" Maximum="100" Value="{Binding Progress}" />
            <ProgressBar Classes="wui" Minimum="0" Maximum="100" Value="{Binding Progress}" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial double Progress { get; set; } = 72;   // Slider 与 ProgressBar 共用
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
            Avalonia.Controls.ToolTip.SetTip(button, "这里是按钮的提示文字");

            var input = new TextBox { Text = "输入框也有提示", Width = 220 };
            input.Classes.Add("wui");
            Avalonia.Controls.ToolTip.SetTip(input, "这里是输入框的提示文字");

            var placements = new WrapPanel { Orientation = Orientation.Horizontal };

            foreach (var placement in new[] { PlacementMode.Top, PlacementMode.Bottom, PlacementMode.Left, PlacementMode.Right })
            {
                var target = Btn($"{placement}", "wui");
                target.Margin = new Thickness(0, 0, 8, 8);
                Avalonia.Controls.ToolTip.SetTip(target, $"提示在{placement}方向");
                Avalonia.Controls.ToolTip.SetPlacement(target, placement);
                placements.Children.Add(target);
            }

            return new StackPanel
            {
                Spacing = 12,
                Children = { SectionTitle("普通提示"), button, input, SectionTitle("四个方向"), placements }
            };
        },
        UsageXaml = """
            <Button Classes="wui accent" Content="上方提示"
                    ToolTip.Tip="提示在上方" ToolTip.Placement="Top" />
            <Button Classes="wui" Content="右侧提示"
                    ToolTip.Tip="提示在右侧" ToolTip.Placement="Right" />
            """,
        UsageCsharp = """
            [ObservableProperty]
            public partial string CopyHint { get; set; } = "这里是按钮的提示文字";
            """,
    };

    /// <summary>TableView 演示用的可编辑行（普通 POCO 即可）。</summary>
    public sealed class EditableRow
    {
        public string Name { get; set; } = string.Empty;

        public string Kind { get; set; } = string.Empty;

        public string Size { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;
    }

    // ---------------------------------------------------------------- 辅助

    private static TextBlock Styled(string @class, string text)
    {
        var block = new TextBlock { Text = text };
        block.Classes.Add(@class);
        return block;
    }

    private static TextBlock Text(string text) => new() { Text = text, Classes = { "wui-label" } };

    private static TextBlock SectionTitle(string text)
    {
        var block = new TextBlock { Text = text };
        block.Classes.Add("wui-body-strong");
        return block;
    }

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

    private static RadioButton Radio(string text, bool checkedState = false, bool isEnabled = true, string groupName = "demo")
    {
        var radio = new RadioButton { Content = text, IsChecked = checkedState, IsEnabled = isEnabled, GroupName = groupName };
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

    private static Control LabeledBar(double value)
    {
        var grid = new Grid { Width = 300 };

        var text = new TextBlock
        {
            Text = $"{value:0}%",
            FontSize = 11,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Classes = { "wui-caption" }
        };

        grid.Children.Add(Bar(value));
        grid.Children.Add(text);
        return grid;
    }

    private static ProgressBar Bar(double value)
    {
        var bar = new ProgressBar { Minimum = 0, Maximum = 100, Value = value, Width = 300 };
        bar.Classes.Add("wui");
        return bar;
    }
}
