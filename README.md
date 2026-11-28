# Npt.UiKit

两个 Avalonia 应用（**NptExplorer** 资源管理器、**ProxyBridge** 代理切换器）里重复实现的 UI 部分，
抽成这个独立控件库。目标：颜色只定义一次、工具栏/输入框/窗口按钮只写一次、浮窗提示只写一次。

![深色示例](docs/sample-dark.png)

![浅色示例](docs/sample-light.png)

## 包里有什么

| 类别 | 内容 | 来源 |
| --- | --- | --- |
| 语义色板 | `Ui.*` 约 60 个画刷（窗口/工具栏/面板/边框/文字/强调/选中/进度/状态/标题栏/提示），Light 与 Default(深色) 两套 | NptExplorer 的 iOS 风格色板 |
| 通用样式 | `Button.tool`（图标+文字工具栏按钮）、`Button.viewMode`（方形图标按钮/选中态）、`TextBox.flat`、`Path.toolIcon/navIcon/fileIcon/chevronIcon`、`Button.capbtn`、Growl 样式 | 两边合并，统一到 `Ui.*` |
| `CaptionButtons` | 自定义标题栏按钮：主题切换（可选）、最小化、最大化/还原、关闭；默认自动操作所在窗口，也可只发事件 | ProxyBridge |
| `GrowlHost` + `GrowlService` | 右上角浮窗提示，支持 Info/Success/Warning/Error、去重、限条数、自动消失、后台线程调用 | ProxyBridge |
| `ClipboardHelper` | 复制文本到剪贴板，失败静默 | 两边都有 |

## 两个项目实际重叠的部分（分析结论）

| 候选 | NptExplorer | ProxyBridge | 结论 |
| --- | --- | --- | --- |
| 语义色板 | `Themes/Resources.axaml` 37 组键 × Light/Dark | `Themes/Controls.axaml` 里 Growl/Caption 两套小色板 | **共用**，统一为 `Ui.*` |
| 工具栏按钮样式 | `Button.tool` 模板 + hover/pressed | 各视图里零散设置 | **共用** `Button.tool` |
| 图标按钮 / 视图切换 | `Button.viewMode` + `active` | 无 | **共用**（将来加视图切换可直接用） |
| 扁平输入框 | `TextBox.flat` | 用 Fluent 默认 | **共用** |
| 矢量图标样式 | `Path.toolIcon/navIcon/fileIcon/chevronIcon` | 视图内联 Path | **共用样式**（几何图形各项目自带） |
| 自定义标题栏按钮 | 用系统标题栏 | `CaptionButtons`（264 行） | **共用**，NptExplorer 若改无边框窗口可直接用 |
| 浮窗提示 | 只有模态对话框 | `GrowlHost`/`GrowlService` | **共用**，NptExplorer 可用它做非阻塞反馈 |
| 剪贴板助手 | `ShellService.CopyTextAsync` 内联 | `ClipboardHelper` | **共用**，两边都改用它 |
| 文件行布局面板 | `FileRowPanel`（按列宽排列） | 无 | 不共用：文件管理器专用 |
| 列表/树/标签栏样式 | 大量专用样式 | 无 | 不共用：业务特定 |
| 对话框（消息/输入/进度/首选项） | 5 个 | 2 个 | 暂不共用：结构差异大，后续可按需抽象 |

## 用法

```xml
<!-- App.axaml -->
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

```xml
<!-- 工具栏 -->
<Button Classes="tool">
  <StackPanel Orientation="Horizontal" Spacing="5">
    <Path Classes="toolIcon" Data="M4 5h9v9" />
    <TextBlock Text="复制" VerticalAlignment="Center" />
  </StackPanel>
</Button>

<!-- 浮窗提示 -->
<kit:GrowlHost ItemsSource="{Binding Growls.Items}" />
```

```csharp
var growls = new GrowlService();
growls.Show("已保存设置", GrowlKind.Success);
await ClipboardHelper.CopyTextAsync(this, "文本");
```

主题：`RequestedThemeVariant` 设为 `Light`/`Dark`（或跟随系统 `Default`）即可，色板自动切换。

## 接入现有项目

- **NptExplorer**：已引用本项目，`ShellService.CopyTextAsync` 改用 `ClipboardHelper`；
  其余 `App.*` 资源保持不变（后续可以按样式表逐块迁移到 `Ui.*`，不影响现有外观）。
- **ProxyBridge**：把 `ProxyBridgeUI.Controls` 里的 Growl / CaptionButtons / ClipboardHelper
  换成 `Npt.UiKit`（命名空间从 `ProxyBridgeUI.Controls` 改为 `Npt.UiKit`，XAML 里的
  `xmlns:controls` 指向 `using:Npt.UiKit`），然后把旧项目从解决方案移除或保留为兼容层。

## 构建

```bash
dotnet build NptUiKit.slnx
dotnet run --project samples/NptUiKit.Sample                          # 交互示例
NPT_SCREENSHOT=out.png dotnet run --project samples/NptUiKit.Sample   # 截图后退出
```

## 发布到 nuget.org（可选）

包已经具备公开托管所需的元数据（`icon.png`、MIT 许可证、不带本地图片的 README）。

```powershell
# 1) nuget.org → 右上角头像 → API Keys → Create：
#    范围勾选 "Push new packages and package versions"，Glob 填 Npt.*
# 2) 设置 key 并推送（脚本会自动在 v3 / v2 两个端点之间重试）
$env:NUGET_API_KEY = '<key>'
powershell -ExecutionPolicy Bypass -File build\pack.ps1 -NuGetOrg

# 或者手动：
dotnet nuget push dist\Npt.UiKit.0.1.0.nupkg --api-key <key> --source https://api.nuget.org/v3/index.json
```

注意：
- 包一旦发布**不能删除**，只能「取消列出」（unlist），版本号也不能复用
- 包 ID `Npt.UiKit` 在当前时间点未被占用（https://www.nuget.org/packages/Npt.UiKit 返回 404）
- 本机 `api.nuget.org` 被解析到 `198.18.4.117`（代理的假 IP），直连会超时；
  `www.nuget.org` 是通的，脚本会自动退回 `https://www.nuget.org/api/v2/package` 推送

## 打包与发布（本地 / Gitea）

```powershell
# 打包，并把 nupkg 投递到两个仓库共用的本地包源 ..\nuget-local
powershell -ExecutionPolicy Bypass -File build\pack.ps1

# 指定版本
powershell -ExecutionPolicy Bypass -File build\pack.ps1 -Version 0.2.0

# 打包 + 推送到 Gitea 的 NuGet 源（需要 token）
$env:GITEA_TOKEN = '<token>'
powershell -ExecutionPolicy Bypass -File build\pack.ps1 -Version 0.2.0 -Push
```

消费方式（任何项目）：

```xml
<PackageReference Include="Npt.UiKit" Version="0.1.0" />
```

- 本机已经把 `D:\Repos\CSharp\Avalonia\nuget-local` 注册为全局 NuGet 源（`dotnet nuget add source ... -n npt-local`），
  所以直接 `dotnet add package Npt.UiKit` 即可还原。
- 想用 Gitea 的包源（任何机器都能拉）：

```bash
dotnet nuget add source "https://git.6704040.xyz:333/api/packages/blacksnipe/nuget/index.json" \
  -n gitea-npt -u blacksnipe -p <TOKEN>
```

- 改了控件库以后：升 `<Version>` → 跑 `pack.ps1` → 使用方 `dotnet restore`（NuGet 会缓存同版本，所以必须升版本号）。

## 版本

- 0.1.0：色板 + 通用样式 + CaptionButtons + Growl + ClipboardHelper（Avalonia 12.1.6，net10.0）
