# 基线样式（Baseline）差距分析

> 对象：HandyControl 的基线样式 vs nptuikit 现状
> 结论先说：**我们缺的不只是几个控件的数字，而是整层"基线样式"**——现在是"带 `Classes="wui"` 才有皮肤"，HandyControl 是"框架控件天生带皮肤"。

## 1. HandyControl 的做法

基线样式放在 `Themes/Styles/*.xaml` + `Themes/Styles/Base/*BaseStyle.xaml`：

- 每个控件一个文件，文件里既有 `x:Key` 的变体（`ButtonPrimary`、`ButtonDefault.Small`…），也有一条**不带 Key 的隐式样式**：
  ```xml
  <Style BasedOn="{StaticResource ButtonDefault}" TargetType="Button"/>
  ```
  这条隐式样式让 `<Button />` 直接带皮肤，不需要写任何 `Classes`。
- 度量集中在 `Themes/Basic/Sizes.xaml`：控件高 28、小号 20、控件内边距 10,5、输入内边距 8,0、圆角 4。
- 模板集中在 `Styles/Base/XxxBaseStyle.xaml`，皮肤色仍由主题字典（`SkinDefault` / `SkinDark`）提供。

**HandyControl 有隐式基线样式的基础控件共 42 个**：
Button、Calendar、CalendarItem、CheckBox、ComboBox、ContentControl、ContextMenu、DataGrid、DatePicker、Expander、Frame、GridSplitter、GroupBox、Label、ListBox、ListView、Menu、MenuItem、NavigationWindow、PasswordBox、ProgressBar、RadioButton、RepeatButton、ResizeGrip、RichTextBox、ScrollViewer、Separator、Slider、StatusBar、StatusBarItem、TabControl、TextBox、ToggleButton、ToolBar、ToolBarTray、ToolTip、TreeView、TreeViewItem、Window、FlowDocument 三件套。

## 2. nptuikit 现状

| 状态 | 数量 | 说明 |
| --- | --- | --- |
| 有隐式基线 | **1** | 只有 `ToolTip` |
| 只有类选择器（要 `Classes="wui"`） | **19** | Button、Calendar、CheckBox、ComboBox、ContextMenu、DatePicker、Expander、ListBox、Menu、MenuItem、ProgressBar、RadioButton、Separator、Slider、TabControl、TextBox、ToggleButton、TreeView、TreeViewItem |
| 完全没有对应样式 | **22** | CalendarItem、ContentControl、DataGrid、GridSplitter、GroupBox、Label、ListView、PasswordBox、RepeatButton、ScrollViewer、StatusBar、ToolBar、Window…（其中 FlowDocument/Frame/NavigationWindow/ResizeGrip 是 WPF 专有，Avalonia 没有） |

也就是说：用户直接写 `<TextBox />` 拿到的是 **Fluent 默认外观**——内边距 0、文字不垂直居中，和他用 `Classes="wui"` 的页面完全不像一套。这正是"输入框太丑"的根因，不是单个控件的 bug。

## 3. 度量对照

| 项 | HandyControl（WPF 皮肤） | nptuikit 目标（WinUI 3） |
| --- | --- | --- |
| 控件高 | 28（小号 20） | **32**（小号 24） |
| 控件内边距 | 10,5 | 11,0（高 32 时垂直居中） |
| 输入内边距 | 8,0 | 12,0 |
| 圆角 | 4 | 4（卡片/弹层 8） |
| 字号 | 12/13 | 12/14/18/28 |

我们**不照抄 HC 的 28px**——那套是 WPF 时代的密度。要照抄的是它的**结构**：隐式基线 + 集中度量 + 变体用类。

## 4. 修复方案

新增四个基线文件，按控件族拆分（避免多人改同一个文件）：

| 文件 | 控件 |
| --- | --- |
| `Themes/WinUI/BaselineInput.axaml` | TextBox、PasswordBox、ComboBox、NumericUpDown、AutoCompleteBox |
| `Themes/WinUI/BaselineButtons.axaml` | Button、RepeatButton、ToggleButton、CheckBox、RadioButton、SplitButton、DropDownButton |
| `Themes/WinUI/BaselineLists.axaml` | ListBox/Item、TreeView/Item、TabControl/TabItem、Expander、Menu/Item/ContextMenu |
| `Themes/WinUI/BaselineRange.axaml` | Slider、ProgressBar、ScrollBar/ScrollViewer、Separator、DatePicker/TimePicker/Calendar/CalendarItem |

规则：

1. 隐式样式只写"裸控件该有的样子"，数值与现有 `.wui` **完全一致**（不引入第二套数字）
2. `Classes="wui"` 保留为显式开关；变体（primary/danger/link/small）仍用类
3. 只用 `Wui.*` 令牌，不写死颜色
4. 无法只靠样式表达的（Fluent 模板缺 part）在文件头注释里记下，别硬改模板

## 5. 验收

- 一个"裸控件"演示页：把每个控件不加 `Classes` 放一遍，与 `Classes="wui"` 并排截图，肉眼应一致
- 构建 0 警告 0 错误；现有 13 个 headless 测试保持全绿
- 深浅两套截图
