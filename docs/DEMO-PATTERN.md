# Demo 页面模式（对齐 HandyControl demo）

参考对象：`HandyControl/src/Avalonia/HandyControlDemo_Avalonia/UserControl/Styles/*.axaml`

## HandyControl 的做法

每一页是一个 `UserControl`：

```xml
<ScrollViewer>
  <hc:UniformSpacingPanel Spacing="32" Margin="32" ChildWrapping="Wrap">
    <StackPanel>            <!-- 第 1 列 -->
      <TextBox Text="..." />
      <TextBox Text="..." IsEnabled="False" Margin="0,16,0,0" />
      <TextBox hc:TitleElement.Title="..." />      <!-- 带标题 -->
      <TextBox Watermark="please enter email" />   <!-- 占位符 -->
      ...
    </StackPanel>
    <StackPanel>            <!-- 第 2 列：密码框、尺寸、禁用…… -->
    </StackPanel>
  </hc:UniformSpacingPanel>
</ScrollViewer>
```

要点：

1. **一页看全**：一个控件页会把普通 / 禁用 / 只读 / 占位符 / 带标题 / 必填错误 / 不同尺寸 / 不同变体**全部**摆出来，而不是只放两三个
2. **多列排布**：宽屏两到三列，列内纵向堆叠，`Spacing=32`、组间距 16
3. **每项有语义**：靠标题（Title）或水印说明这一项演示的是什么状态

## nptuikit 的对应实现

`DemoPages.cs` 里有三个helper：

```csharp
Gallery(params Control[] variants)   // 横向自动换行，间距 28/20
Column(params Control[] variants)    // 一列，宽 280，列内 16
Variant(caption, control, width)     // 灰色小标题 + 控件
```

写法：

```csharp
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
        Variant("聚焦", FocusedInput()),
        Variant("校验失败", InvalidInput())));
```

规则：

1. **三列分组**：基础形态 / 状态（禁用·只读·聚焦·校验失败）/ 变体与尺寸
2. 每个 `Variant` 必须有中文小标题，说明"这是什么状态"
3. 只要控件支持，**禁用、只读、聚焦、校验失败四种状态必须出现**（聚焦用 `AttachedToVisualTree += (_, _) => control.Focus()` 自动获得焦点）
4. 校验失败用 `Classes="wui invalid"`（样式在 `Themes/WinUI/States.axaml`），提示文字用 `Classes="wui-hint invalid"`
5. `UsageXaml` / `UsageCsharp` 要跟着新变体更新，不能只留旧的两行
6. 页面 `Description` 明确写出这一页覆盖了哪些形态

## 验收

- 深浅两张截图里，每个 `Variant` 的标题都可见、控件不重叠、不超出卡片
- 卡片宽度约 660px：每列 280 + 28 间距，两列一行；第三列自动换行到下一行（可接受）
