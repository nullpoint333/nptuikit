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
            public partial class DemoViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial string Title { get; set; } = "正文大号";
            
                [ObservableProperty]
                public partial string Hint { get; set; } = "补充说明文字";
            }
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
            public partial class DemoViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial string PageTitle { get; set; } = "页面标题";
            
                [ObservableProperty]
                public partial string Description { get; set; } = "说明文字";
            }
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
            public partial class ThemeViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial bool IsDark { get; set; }
            
                partial void OnIsDarkChanged(bool value)
                    => Application.Current!.RequestedThemeVariant =
                       value ? ThemeVariant.Dark : ThemeVariant.Light;
            }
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
            public partial class SectionListViewModel : ObservableObject
            {
                public ObservableCollection<string> Sections { get; } =
                    ["常规", "高级", "关于"];
            }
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
            public partial class ToolbarViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial bool IsBusy { get; set; }
            
                [RelayCommand(CanExecute = nameof(CanSave))]
                private async Task SaveAsync()
                {
                    IsBusy = true;
            
                    try { await _service.SaveAsync(); }
                    finally { IsBusy = false; }
                }
            
                private bool CanSave() => !IsBusy;
            }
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
            public partial class SettingsViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial bool IsEnabled { get; set; }
            
                partial void OnIsEnabledChanged(bool value)
                    => _service.SetEnabled(value);   // 选中状态直接写回业务
            }
            """,
    };

    // ---------------------------------------------------------------- 输入

    private static DemoPage CheckBox() => new()
    {
        Category = "输入",
        Title = "CheckBox 复选框",
        Description = "20px 圆角方框 + 强调色对勾，支持禁用状态。",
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
            public partial class OptionsViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial bool ShowHidden { get; set; }
            
                [ObservableProperty]
                public partial bool ConfirmDelete { get; set; } = true;
            }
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
            public enum CopyMode { Copy, Move }
            
            public partial class CopyViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial CopyMode Mode { get; set; } = CopyMode.Copy;
            }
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
            public partial class SortViewModel : ObservableObject
            {
                public IReadOnlyList<string> SortOptions { get; } =
                    ["按名称", "按大小", "按类型", "按修改时间"];
            
                [ObservableProperty]
                public partial string SelectedSort { get; set; } = "按名称";
            
                partial void OnSelectedSortChanged(string value) => Refresh();
            }
            """,
    };

    private static DemoPage TextBox() => new()
    {
        Category = "输入",
        Title = "TextBox 输入框",
        Description = "32px 高、圆角 4；聚焦时背景与底部强调线变化。",
        CreatePreview = () => new StackPanel
        {
            Spacing = 10,
            Children =
            {
                Input("普通输入框", "这里输入内容"),
                Input(string.Empty, "搜索文件…"),
                Input("只读输入框", string.Empty, isReadOnly: true)
            }
        },
        UsageXaml = """
            <TextBox Classes="wui" Text="这里输入内容" />
            <TextBox Classes="wui" PlaceholderText="搜索文件…" />
            """,
        UsageCsharp = """
            public partial class SearchViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial string SearchText { get; set; } = string.Empty;
            
                partial void OnSearchTextChanged(string value) => ApplyFilter(value);
            }
            """,
    };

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
            public partial class TransferViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial decimal ChunkSizeKb { get; set; } = 128;
            
                partial void OnChunkSizeKbChanged(decimal value) => Recalculate();
            }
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
            public partial class VolumeViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial double Volume { get; set; } = 60;   // 0-100
            }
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
            return list;
        },
        UsageXaml = """
            <ListBox Classes="wui" SelectedIndex="1">
              <ListBoxItem Content="报表_2026_01.xlsx" />
            </ListBox>
            """,
        UsageCsharp = """
            public partial class FileListViewModel : ObservableObject
            {
                public ObservableCollection<FileItem> Items { get; } = [];
            
                [ObservableProperty]
                public partial FileItem? SelectedItem { get; set; }
            
                [RelayCommand]
                private void Open(FileItem item) => _shell.Open(item.Path);
            }
            """,
    };

    private static DemoPage TableViewPage() => new()
    {
        Category = "数据展示",
        Title = "TableView 自制表格",
        Description = "单元格本身就是输入框：点进任意格子直接输入（无需双击），输入实时写回；表头可按列设置靠左/居中；点表头排序、拖分隔条改列宽（右侧列补偿），列可设最小宽度、可隐藏。",
        CreatePreview = () =>
        {
            var rows = new List<EditableRow>
            {
                new() { Name = "报表_2026_01.xlsx", Kind = "表格", Size = "128 KB", Note = "直接点进来输入" },
                new() { Name = "日志_2026-11-28.txt", Kind = "文本", Size = "2.4 MB", Note = "点表头排序" },
                new() { Name = "备份.zip", Kind = "压缩包", Size = "1.8 GB", Note = "拖动分隔条" },
                new() { Name = "配置.json", Kind = "文本", Size = "6 KB", Note = "Enter 规整文本" },
                new() { Name = "截图.png", Kind = "图片", Size = "340 KB", Note = "Esc 撤销修改" }
            };

            var table = new TableView
            {
                Width = 760,
                Height = 260,
                CanUserResizeColumns = true,
                ItemsSource = rows
            };

            // 表头默认全部靠左；需要居中可用 headerAlignment 参数或整表切换
            table.Columns.Add(TableColumns.Editable("名称", nameof(EditableRow.Name), TableColumns.Star()));
            table.Columns.Add(TableColumns.Editable("类型", nameof(EditableRow.Kind), TableColumns.Pixels(120)));
            table.Columns.Add(TableColumns.Editable("大小", nameof(EditableRow.Size), TableColumns.Pixels(110)));
            // 单列只读（列级开关）
            table.Columns.Add(TableColumns.Editable("备注", nameof(EditableRow.Note), TableColumns.Pixels(200), readOnly: true));

            var allowEdit = new CheckBox { Content = "允许编辑", IsChecked = true };
            allowEdit.Classes.Add("wui");
            allowEdit.IsCheckedChanged += (_, _) => TableViewEdit.SetIsEnabled(table, allowEdit.IsChecked == true);

            var centerHeaders = new CheckBox { Content = "表头居中" };
            centerHeaders.Classes.Add("wui");
            centerHeaders.IsCheckedChanged += (_, _) => TableColumns.SetHeaderAlignment(
                table,
                centerHeaders.IsChecked == true ? HorizontalAlignment.Center : HorizontalAlignment.Left);

            var hideNote = new CheckBox { Content = "隐藏备注列" };
            hideNote.Classes.Add("wui");
            hideNote.IsCheckedChanged += (_, _) => table.Columns[3].IsVisible = hideNote.IsChecked != true;

            var options = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 18,
                Children = { allowEdit, centerHeaders, hideNote }
            };

            return new StackPanel
            {
                Spacing = 10,
                Children = { options, table }
            };
        },
        UsageXaml = """
            <!-- 样式（可选，用到时才 include） -->
            <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Table.axaml" />

            <!-- 表格本体：列头排序/对齐、单元格输入由 TableColumns 在 C# 里构建 -->
            <TableView x:Name="Table"
                       ItemsSource="{Binding Rows}"
                       Height="260"
                       CanUserResizeColumns="True" />
            """,
        UsageCsharp = """
            public partial class ConnectionsViewModel : ObservableObject
            {
                public ObservableCollection<ConnectionRow> Rows { get; } = [];
            
                [ObservableProperty]
                public partial bool IsEditable { get; set; } = true;   // 绑定到整表只读开关
            
                [ObservableProperty]
                public partial bool CenterHeaders { get; set; }          // 绑定到表头居中开关
            
                [ObservableProperty]
                public partial ConnectionRow? SelectedRow { get; set; }
            
                [RelayCommand]
                private void Remove(ConnectionRow row) => Rows.Remove(row);
            }
            """,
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
            public partial class DetailViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial int SelectedTab { get; set; }
            
                public ObservableCollection<TabViewModel> Tabs { get; } =
                [
                    new("概览"), new("连接"), new("日志")
                ];
            }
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
            public partial class AdvancedViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial bool IsExpanded { get; set; } = true;
            
                [ObservableProperty]
                public partial bool UseProxy { get; set; }
            }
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
            public enum JobState { Running, Success, Failed }
            
            public partial class JobViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial string Title { get; set; } = "复制任务";
            
                [ObservableProperty]
                public partial JobState State { get; set; }
            
                public string BadgeClass => State switch
                {
                    JobState.Success => "success",
                    JobState.Failed => "danger",
                    _ => "accent"
                };
            }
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
            Children = { Bar(35), Bar(72), Bar(100) }
        },
        UsageXaml = """
            <ProgressBar Classes="wui" Minimum="0" Maximum="100" Value="72" />
            """,
        UsageCsharp = """
            public partial class ProgressViewModel : ObservableObject
            {
                [ObservableProperty]
                public partial double Percent { get; set; }
            
                public async Task RunAsync(IProgress<double> progress)
                    => await _service.CopyAsync(progress);   // 回调里更新 Percent
            }
            """,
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

            Avalonia.Controls.ToolTip.SetTip(button, "这里是按钮的提示文字");
            Avalonia.Controls.ToolTip.SetTip(input, "这里是输入框的提示文字");

            return new StackPanel { Spacing = 12, Children = { button, input } };
        },
        UsageXaml = """
            <Button Classes="wui accent"
                    Content="悬停我看提示"
                    ToolTip.Tip="这里是按钮的提示文字" />
            """,
        UsageCsharp = """
            public partial class ToolbarViewModel : ObservableObject
            {
                public string CopyHint => "复制选中项（Ctrl+C）";
            
                [RelayCommand]
                private void Copy() => _clipboard.Copy(SelectedText);
            }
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
        var bar = new ProgressBar { Minimum = 0, Maximum = 100, Value = value, Width = 300 };
        bar.Classes.Add("wui");
        return bar;
    }
}
