# Npt.UiKit

Avalonia 12 的共用 UI 小工具集，从两个实际项目（文件管理器 NptExplorer、代理切换器 ProxyBridge）里重复的界面代码中抽出来：

- **语义色板**：约 60 个 `Ui.*` 画刷，内置浅色 / 深色两套，跟随 `RequestedThemeVariant` 自动切换
- **通用样式**：`Button.tool`（图标+文字工具栏按钮）、`Button.viewMode`（方形图标按钮/选中态）、
  `TextBox.flat`、`Path.toolIcon / navIcon / fileIcon / chevronIcon`、`Button.capbtn`、Growl 样式
- **`CaptionButtons`**：自定义标题栏按钮（主题切换、最小化、最大化/还原、关闭），默认自动操作所在窗口，也可只用事件
- **`GrowlHost` + `GrowlService`**：右上角浮窗提示，支持 Info / Success / Warning / Error，自动去重、限条数、自动消失、线程安全
- **`MessageHost` + `MessageService`**：顶部居中全局消息提示（参考 Element UI Message），支持 Info / Success / Warning / Error、自动消失、可关闭、堆叠、`CloseAll`
- **`ClipboardHelper`**：复制文本到剪贴板，失败静默
- **`Rate`**：星级评分，支持半星、悬停预览、再点清零、键盘操作
- **`Dialog` + `MessageBox`**：遮罩 + 居中卡片对话框，带进出场动画，`await MessageBox.ShowAsync(...)` 直接拿结果
- **`Pagination` / `StepBar`**：页码器（页数多时折叠成「…」）与三态步骤条
- **`SearchBar` / `Loading`**：带放大镜与清除按钮的搜索框、不确定进度转圈
- **`CirclePanel` / `HoneycombPanel`**：环形与蜂窝布局面板
- **`ConfettiCannon`**：彩带粒子，`Fire()` 发射，落完自动停
- **`TableView`**：零依赖的轻量表格（可编辑 / 排序 / 调列宽 / 右键菜单）
- **`InfoBar` / `Tag` / `Avatar` / `Empty` / `Shimmer`**：信息条、标签、头像（含叠放）、空状态、骨架屏
- **`ColorPicker` / `Breadcrumb` / `SlideCarousel`**：取色器（HSV + 十六进制 + 预设板）、面包屑、轮播
- **`SplitButton` / `Menu` / `Flyout` / `TreeView` / 日期时间选择器**：WinUI 3 样式的原生控件增强
- **布局面板**：`CirclePanel` / `HoneycombPanel` / `UniformSpacingPanel` / `WaterfallPanel`

## 安装

```bash
dotnet add package Npt.UiKit
```

## 快速开始

`App.axaml`：

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceInclude Source="avares://NptUiKit/Themes/Tokens.axaml" />
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>

<Application.Styles>
  <FluentTheme />

  <!-- 基础层（Ui.* 色板 + 工具栏/Growl/标题栏按钮） -->
  <StyleInclude Source="avares://NptUiKit/Themes/Controls.axaml" />

  <!-- WinUI 3 控件层：按需加，用到哪个控件加哪一行 -->
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Controls.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Message.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Table.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Rate.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Pagination.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/StepBar.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Dialog.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/SearchBar.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Loading.axaml" />
</Application.Styles>
```

> WinUI 控件层用 `Wui.*` 色板，需要同时合并 `Themes/WinUI/Tokens.axaml`：

```xml
<ResourceDictionary.MergedDictionaries>
  <ResourceInclude Source="avares://NptUiKit/Themes/Tokens.axaml" />
  <ResourceInclude Source="avares://NptUiKit/Themes/WinUI/Tokens.axaml" />
</ResourceDictionary.MergedDictionaries>
```

工具栏按钮：

```xml
<Button Classes="tool">
  <StackPanel Orientation="Horizontal" Spacing="5">
    <Path Classes="toolIcon" Data="M4 5h9v9" />
    <TextBlock Text="复制" VerticalAlignment="Center" />
  </StackPanel>
</Button>
```

浮窗提示：

```xml
<kit:GrowlHost ItemsSource="{Binding Growls.Items}" />
```

```csharp
var growls = new GrowlService();
growls.Show("已保存设置", GrowlKind.Success);

// Message：顶部居中、自动消失（duration 单位：秒；0 = 不自动关闭）
var messages = new MessageService();
messages.Success("操作成功");
messages.Error("复制失败", duration: 0, showClose: true);
messages.CloseAll();
await ClipboardHelper.CopyTextAsync(this, "文本");
```

## 主题

把窗口/应用的 `RequestedThemeVariant` 设为 `Light`、`Dark` 或 `Default`（跟随系统）即可，`Ui.*` 色板会跟着切换。

## 要求

- .NET 10（`net10.0`）
- Avalonia 12.1.6

## 许可证

MIT
