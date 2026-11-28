# Npt.UiKit

Avalonia 12 的共用 UI 小工具集，从两个实际项目（文件管理器 NptExplorer、代理切换器 ProxyBridge）里重复的界面代码中抽出来：

- **语义色板**：约 60 个 `Ui.*` 画刷，内置浅色 / 深色两套，跟随 `RequestedThemeVariant` 自动切换
- **通用样式**：`Button.tool`（图标+文字工具栏按钮）、`Button.viewMode`（方形图标按钮/选中态）、
  `TextBox.flat`、`Path.toolIcon / navIcon / fileIcon / chevronIcon`、`Button.capbtn`、Growl 样式
- **`CaptionButtons`**：自定义标题栏按钮（主题切换、最小化、最大化/还原、关闭），默认自动操作所在窗口，也可只用事件
- **`GrowlHost` + `GrowlService`**：右上角浮窗提示，支持 Info / Success / Warning / Error，自动去重、限条数、自动消失、线程安全
- **`ClipboardHelper`**：复制文本到剪贴板，失败静默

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
  <StyleInclude Source="avares://NptUiKit/Themes/Controls.axaml" />
</Application.Styles>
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
await ClipboardHelper.CopyTextAsync(this, "文本");
```

## 主题

把窗口/应用的 `RequestedThemeVariant` 设为 `Light`、`Dark` 或 `Default`（跟随系统）即可，`Ui.*` 色板会跟着切换。

## 要求

- .NET 10（`net10.0`）
- Avalonia 12.1.6

## 许可证

MIT
