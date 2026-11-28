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

## WinUI 3 风格控件（`Themes/WinUI/`）

参考 WinUI 3 的外观做的一套控件样式：4px 圆角、32px 控件高度、Segoe UI 排版、强调色填充按钮、
列表选中左侧强调条、页签下划线。给控件加 `Classes="wui"`，再叠加变体类：

| 控件 | 类名 | 说明 |
| --- | --- | --- |
| Label 文本 | `wui-title` / `wui-subtitle` / `wui-label` / `wui-caption` / `wui-hint` | 5 级排版 |
| Button | `wui` + `accent` / `danger` / `subtle` / `link` / `icon` / `sm` / `lg` | 默认、强调、危险、无边框、链接、图标、两档尺寸 |
| ToggleButton | `wui`、`wui switch` | 选中变强调色；`switch` 是 WinUI 3 开关 |
| CheckBox | `wui` | 20px 圆角方框 + 强调色对勾 |
| TextBox | `wui` | 32px 高、圆角 4 |
| ComboBox | `wui` | 圆角 + 阴影弹层 + 选项状态 |
| ListBox | `wui` | 选中项左侧 3px 强调条（WinUI ListView 观感） |
| TabControl / TabItem | `wui` | 选中页签下方强调色下划线 |
| Separator | `wui` | 1px 分隔线 |
| ToolTip | 全局 | 圆角 4、带边框的浅色浮层 |
| ProgressBar | `wui` | 4px 圆角进度条 |
| Card / Badge | `wui-card` / `wui-badge`（+ `accent`/`success`/`danger`） | 卡片与状态徽标 |

```xml
<Button Classes="wui accent" Content="强调按钮" />
<CheckBox Classes="wui" Content="复选框" IsChecked="True" />
<ComboBox Classes="wui" SelectedIndex="0">
  <ComboBoxItem Content="仅复制" />
</ComboBox>
<Border Classes="wui-card"><TextBlock Classes="wui-title" Text="卡片" /></Border>
```

色板在 `Themes/WinUI/Tokens.axaml`（`Wui.*`，深色/浅色两套），与基础层 `Ui.*` 互不影响：
只想用 WinUI 3 控件的项目合并 `Wui.*` 即可，不想要的话原有 `Ui.*` 界面不受影响。

## 控件示例（NptUiKit.Demo）

侧边栏按「基础 / 按钮 / 输入 / 数据展示 / 反馈」分类，右侧用**页签**分开「效果」和「使用方式」，
窗口默认居中；主题切换（深色/浅色）放在侧边栏底部，搜索框可过滤控件。

![效果页](docs/wui-2.png)
![使用方式页](docs/wui-usage.png)
![浅色](docs/wui-light.png)

```bash
dotnet run --project samples/NptUiKit.Demo
# 截图：NPT_PAGE=2 NPT_TAB=1 NPT_SCREENSHOT=out.png NPT_THEME=light dotnet run --project samples/NptUiKit.Demo
```

加控件只要在 `samples/NptUiKit.Demo/DemoPages.cs` 的 `All` 里追加一项（分类/标题/说明/预览/用法）。

## Compact 风格（iOS 观感，`Themes/Compact/Design.axaml`）

从 ProxyBridge 的 `Design.axaml` 原样迁入、由 kit 统一维护的一套设计系统：
iOS 观感（大圆角、卡片、柔和分隔线、蓝强调色），色板键统一为 `Cpt.*`（`Cpt.Bg0..3`、
`Cpt.Line`、`Cpt.Fg*`、`Cpt.Accent*`、`Cpt.Ok/Warn/Danger`、`Cpt.Selection`、`Cpt.Hover` 等）。

类名保持 ProxyBridge 原有的语义（`h1/h2/dim/muted/caption/mono/small/section`、
`card/inset/tablewrap`、`Button.primary/ghost/danger/sm/pill/active/chip`、
`ListBox.settingsnav/picker` 等），所以接入后观感零变化：

```xml
<StyleInclude Source="avares://NptUiKit/Themes/Compact/Design.axaml" />
```

> `DataGrid` / `DataGridColumnHeader` / `DataGridRow` 的样式留在使用方
> （`ProxyBridgeUI/Themes/DataGridStyles.axaml`），因为 kit 不依赖 `Avalonia.Controls.DataGrid`。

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

## 发布到 nuget.org（受信任发布，不用 API Key）

nuget.org 现在支持 **Trusted Publishing**：CI 用短期的 OIDC 令牌去换一个 1 小时有效的临时 API Key，
仓库里不需要保存任何长期密钥。文档：<https://learn.microsoft.com/zh-cn/nuget/nuget-org/trusted-publishing>

> 受信任发布只支持 **GitHub Actions / GitLab CI**（它们能签发带仓库身份的 OIDC 令牌）。
> 本机自建的 Gitea Actions 不在支持列表里，所以发包这一步要走 GitHub。

> 策略页面每个字段怎么填（尤其是「Glob Patterns and Packages」的格式），
> 见 [docs/publish-setup.md](docs/publish-setup.md)。

一次性配置：

1. **把本仓库放到 GitHub**（可以是私有库；私有库的策略在首次成功发布前只有 7 天有效期，之后自动长期有效）

   ```bash
   git remote add origin https://github.com/<你>/nptuikit.git
   git push -u origin main
   ```

2. **nuget.org → 用户名 → 受信任的发布 → 添加新策略**

   | 字段 | 值 |
   | --- | --- |
   | 存储库所有者 | 你的 GitHub 用户名（或组织） |
   | 存储库 | `nptuikit` |
   | 工作流文件 | `publish-nuget.yml`（只填文件名，不含 `.github/workflows/`） |
   | 环境 | 留空 |

3. **GitHub 仓库 → Settings → Secrets and variables → Actions** 添加
   `NUGET_USER` = 你的 nuget.org **用户名**（Profile name，不是邮箱）

4. **推标签发版**

   ```bash
   git tag v0.1.0
   git push origin v0.1.0
   ```

   工作流 `.github/workflows/publish-nuget.yml` 会打包 → `NuGet/login@v1` 换临时 Key → 推送 nupkg/snupkg。
   也可以在 GitHub Actions 页面手动 Run workflow 并填写版本号。

注意：

- 临时 API Key 只有 1 小时、且一个 OIDC 令牌只能换一次，所以登录步骤紧跟推送
- 包一旦发布**不能删除**（只能 unlist），同一版本号不能重传；首次建议先发 `0.1.0-alpha`
- 包 ID `Npt.UiKit` 目前未被占用（`https://www.nuget.org/packages/Npt.UiKit` 返回 404）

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

- 0.2.0：新增 Compact（iOS 观感）设计层，ProxyBridge 的设计系统并入 kit
- 0.2.0：新增 WinUI 3 风格控件层（`Themes/WinUI/`：按钮/复选框/组合框/列表/页签/分隔符/ToolTip/ToggleButton/Label 等）
  + 图标 + 侧边栏控件示例 `samples/NptUiKit.Demo`
- 0.1.0：色板 + 通用样式 + CaptionButtons + Growl + ClipboardHelper（Avalonia 12.1.6，net10.0）
