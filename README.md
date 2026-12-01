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
| `MessageHost` + `MessageService` | 顶部居中全局消息提示（参考 Element UI Message）：Info/Success/Warning/Error、自动消失、可关闭、堆叠、`CloseAll`；样式在 `Themes/WinUI/Message.axaml` | 本项目新增 |
| `ClipboardHelper` | 复制文本到剪贴板，失败静默 | 两边都有 |
| WinUI 3 控件层 | `wui` 系列样式 + `Rate` / `ColorPicker` / `Dialog`+`MessageBox` / `Pagination` / `StepBar` / `SearchBar` / `Loading` / `Empty` / `Shimmer` / `CirclePanel` / `HoneycombPanel` / `ConfettiCannon` / `TableView` | 本项目新增 |

## 基线样式（裸控件也有皮肤）

和 HandyControl 一样，库里给框架控件写了**隐式样式**：不写 `Classes` 的 `<TextBox />`、`<Button />`、`<ListBoxItem />` 也带皮肤，而不是退回 Fluent 默认（内边距 0、文字不垂直居中）。

四个文件按控件族拆开：

| 文件 | 覆盖 |
| --- | --- |
| `BaselineInput.axaml` | TextBox、ComboBox、NumericUpDown、AutoCompleteBox |
| `BaselineButtons.axaml` | Button、RepeatButton、ToggleButton、CheckBox、RadioButton、SplitButton、DropDownButton |
| `BaselineLists.axaml` | ListBox / ListBoxItem、TreeView / TreeViewItem、TabControl / TabItem、Expander、Menu / MenuItem、ContextMenu、GroupBox |
| `BaselineRange.axaml` | Slider、ProgressBar、ScrollBar、Separator、DatePicker / TimePicker / CalendarDatePicker、Calendar / CalendarItem |

**接入顺序很重要**：基线层要在 `.wui` 层*之前*，否则隐式样式里的 `Template` 会盖掉显式挂 `wui` 的控件。

```xml
<Application.Styles>
  <FluentTheme />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/BaselineInput.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/BaselineButtons.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/BaselineLists.axaml" />
  <StyleInclude Source="avares://NptUiKit/Themes/WinUI/Controls.axaml" />
  <!-- …其余控件样式… -->
</Application.Styles>
```

`Classes="wui"` 仍然有效（显式开关），变体（`accent` / `danger` / `link` / `sm` / `lg`）还是用类。Demo 的「基线样式 Baseline」页把裸控件和 `wui` 并排摆着，可以直接对照。

![基线样式](docs/baseline.png)

## WinUI 3 风格控件（`Themes/WinUI/`）

按 **Fluent 2 / WinUI 3 官方规范**校准的一套控件（不再只是"感觉像"）：

| 项 | 取值（来源） |
| --- | --- |
| 字体阶梯 | Caption 12、Body 14、Body Strong 14 SemiBold、Body Large 18、Subtitle 20、Title 28、Title Large 40、Display 68（行高 16/20/24/28/36/52/92）——[官方类型渐变](https://learn.microsoft.com/zh-cn/windows/apps/design/signature-experiences/typography) |
| 字体 | Segoe UI Variable（中文回退 Microsoft YaHei UI），不用 Bold/斜体 |
| 控件度量 | 高度 32px、圆角 4px、间距栅格 4px、焦点框 2px |
| 颜色 | 直接取 [Common_themeresources_any.xaml](https://github.com/microsoft/microsoft-ui-xaml/blob/main/controls/dev/CommonStyles/Common_themeresources_any.xaml)：`TextFillColorPrimary`、`ControlFillColorDefault`、`ControlStrokeColorDefault`、`SolidBackgroundFillColorBase`、`SystemFillColorSuccess/Caution/Critical` 等 |
| 强调色 | 默认强调色 Light2 变体：浅色 `#005FB8`、深色 `#60CDFF`；`TextOnAccent` 深色为 `#000000` |

类名（`wui` 前缀）：

| 控件 | 类 |
| --- | --- |
| 字体 | `wui-caption` / `wui-body` / `wui-body-strong` / `wui-body-large` / `wui-body-large-strong` / `wui-subtitle` / `wui-title` / `wui-title-large` / `wui-display` |
| Button | `wui` + `accent` / `danger` / `subtle` / `link` / `icon` / `sm` / `lg`（含 hover/pressed/disabled/focus 状态） |
| ToggleButton | `wui`、`wui switch`（40×20 轨道） |
| CheckBox | `wui`（20px 方框、圆角 4） |
| TextBox | `wui`（32px，聚焦背景 `ControlFillColorInputActive` + 底部 2px 强调线） |
| ComboBox | `wui`（32px、圆角 4、阴影弹层） |
| ListBox | `wui`（条目 32px，选中左侧 3px 强调条） |
| TreeView | `wui`（原生 TreeView 外观层：32px 行、16px/级缩进、箭头旋转） |
| DatePicker / TimePicker / CalendarDatePicker | `wui`（32px 输入框 + WinUI 弹层） |
| TabControl | `wui`（选中 3px 滑动指示条） |
| Separator / ToolTip / ProgressBar | `wui` / 全局 / `wui` |
| Card / Badge | `wui-card` / `wui-badge`（`accent`/`success`/`danger`） |

```xml
<Button Classes="wui accent" Content="强调按钮" />
<CheckBox Classes="wui" Content="复选框" IsChecked="True" />
<TextBlock Classes="wui-title" Text="页面标题" />
<Border Classes="wui-card"><TextBlock Classes="wui-body" Text="卡片" /></Border>
```

### TableView（零额外依赖，自带编辑）

Avalonia 12 已经内置了 `TableView`（`Avalonia.Controls.TableView`，只读表格：列宽、星号列、
列隐藏、列头分隔条拖动），**不需要 `Avalonia.Controls.DataGrid` 包**。kit 在它之上补了两块：

| 工具 | 作用 |
| --- | --- |
| `TableColumn`（推荐） | 一行一个列：`Header` + `Property` 自动生成可排序表头与可编辑单元格；`IsReadOnly` 只读；`CellTemplate` 自定义单元格 |
| `TableColumns.Editable/Text/Template` | 代码里造列：文本列、可编辑列、自定义模板列；宽度用 `Pixels()` / `Star()` |
| `TableSort`（列头按钮） | 表头宽度交给布局拉伸（不反写宽度，避免首帧错位）；点列头排序，▲▼ 指示当前排序列与方向；整个表头格子都能点击排序；分隔线画在格子内部的模板里（高度不超出表头），最后一列不画收尾线；靠左时左内边距 10 与列内容对齐；右边缘 8px 为拖动改列宽热区（自带光标提示） |
| `TableColumns.SetHeaderAlignment` | 表头对齐：每列可用 `headerAlignment:` 指定靠左/居中，也可运行时整表切换 |
| WPF `GridView` 写法 | `GridViewColumn Header + DisplayMemberBinding` → `TableViewColumn Header + Binding`（Header 传字符串会自动包成可排序列头）；`CellTemplate` 原样对应 |
| `SortMemberPath` | 显示值和排序字段分离（如显示 Time、排序 StartedAt），模板列也能排序 |
| 只读单元格 | `IsReadOnly="True"` 渲染纯文本单元格（轻量、右键菜单可用）；可编辑列才用输入框 |
| 右键 / 剪贴板 | 右键自动选中所在行并弹 `ContextFlyout`；Ctrl+C 复制选中行（TSV，含表头） |
| 行高 / 字号 | `TableLayout.RowHeight`（默认 34，表头与数据行同步）；列级 `CellFontSize` |
| 列宽 / 最小宽度 | 拖分隔条改宽时由**右侧相邻列补偿**（不会让星号列被动变窄）；每列 `MinWidth` 默认 10（`TableColumns` 的 `minWidth` 参数可配） |
| 隐藏列 | `column.IsVisible = false`（与内置 TableView 一致），表头分隔线与"最后一列"判断都会自动更新 |
| `EditableCell` | 单元格本身就是**无边框输入框**（无需双击进入编辑）：直接点进去输入，内容实时写回；Enter 规整文本、Esc 撤销；行高固定 34 不会被撑高；整表/单列可设只读 |
| `TableViewEdit.IsEnabled` | 整表编辑开关（附加属性，默认 true）；单列可用 `TableColumns.Editable(..., readOnly: true)` |

```xml
<!-- 一行一个列：Header=表头文字，Property=数据属性（自动排序 + 可编辑） -->
<TableView ItemsSource="{Binding Rows}" Height="260" CanUserResizeColumns="True">
  <TableView.Columns>
    <TableColumn Header="名称" Property="Name" Width="*" />
    <TableColumn Header="类型" Property="Kind" Width="120" />
    <TableColumn Header="大小" Property="Size" Width="110" />
    <TableColumn Header="备注" Property="Note" Width="200" IsReadOnly="True" />
  </TableView.Columns>
</TableView>
```

自定义单元格（不传 `Property`，只给 `CellTemplate`）：

```xml
<TableColumn Header="启用" Width="80">
  <TableColumn.CellTemplate>
    <DataTemplate>
      <CheckBox Classes="wui" IsChecked="{Binding Enabled}" IsVisible="{Binding Installed}" />
    </DataTemplate>
  </TableColumn.CellTemplate>
</TableColumn>
```

```csharp
[ObservableProperty]
public partial List<EditableRow> Rows { get; set; } = [ /* 5 行示例数据 */ ];
```
table.Columns.Add(TableColumns.Editable("名称", nameof(Row.Name), TableColumns.Star()));
table.Columns.Add(TableColumns.Editable("大小", nameof(Row.Size), TableColumns.Pixels(110)));
table.Columns.Add(TableColumns.Text("类型", nameof(Row.Kind), TableColumns.Pixels(120)));
```

单元格默认就是输入框（无边框、行高固定）：

![TableView 编辑](docs/tableview-edit.png)

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Table.axaml" />
```

**空数据占位**：表体为空时想显示一句提示，设 `TableLayout.EmptyText` 即可（不设就什么都不画）：

```xml
<TableView ItemsSource="{Binding Rows}" TableLayout.EmptyText="没有匹配的记录" />
```

**列宽快照**：拖动分隔条只是临时调整。想把用户调过的列宽存下来，用
`CaptureColumnWidths()` / `RestoreColumnWidths()`，结果是一个和 XAML 写法一致的短字符串：

```csharp
var saved = table.CaptureColumnWidths();   // "180,*,120,2*"
settings.ColumnWidths = saved;             // 你自己决定存哪
// 下次打开
table.RestoreColumnWidths(settings.ColumnWidths);
```

像素写数字、星号列写成 `*` / `2*`、自动列写成 `Auto`；列数对不上时按较小的一边逐列恢复，
坏数据会被忽略，不会抛异常。Demo 的 TableView 页有「记住列宽 / 恢复列宽」两个按钮可以直接试。

> 使用注意：TableView 请让它拉伸（别写死 Width）。内部横向滚动已禁用，
> 固定宽度列的总和要能放进可用宽度，剩下的交给星号列（`Width="*"`）。

> 需要 DataGrid 特有能力的（分组、行细节、冻结列、内置剪贴板、列拖拽换序）仍然可以用
> `Avalonia.Controls.DataGrid`——kit 不再引用它；ProxyBridge 自己的那份 DataGrid 样式
> 留在 ProxyBridge 里。

## 动效：别让界面"啪"地跳一下

状态变化交给 XAML 过渡，内容出现交给 `Motion`。两套都只是修饰，关掉不影响功能。

**控件里的过渡**（已经内置，不用写代码）：

| 位置 | 变化 | 时长 |
| --- | --- | --- |
| Button / ToggleButton | 底色、边框 | 120ms |
| ToggleButton `switch` | 圆点位移（translateX）+ 轨道底色 | 180ms / 150ms |
| CheckBox | 对勾 `StrokeDashOffset` 勾画（10.3→0） | 180ms |
| RadioButton | 圆点淡入 + 缩放（0.4→1） | 120~140ms |
| TabControl | 3px 指示条滑动（位置 + 宽度过渡） | 220ms |
| ListBoxItem | 行底色 + 左侧选中条（淡入、纵向展开） | 100~140ms |
| TableView | 行悬停、列头悬停底色 | 100ms |
| 标题栏按钮 | 底色、图标描边 | 100~120ms |
| Growl 浮窗 | 出现时淡入 | 180ms |

两个细节：焦点框改成覆盖层画 2px 描边，不再把边框从 1px 撑到 2px（内容不会在获得焦点时抖一下）；
ListBox 的选中条画在左内边距里，不占列宽（选中时文字不横移）。

**代码里的进入动画**（`Npt.UiKit.Motion`）：

```csharp
await Motion.SlideFadeInAsync(content);          // 8px 上浮 + 淡入，180ms
await Motion.FadeInAsync(content, Motion.Fast);  // 只淡入，120ms
await Motion.FadeOutAsync(content, Motion.Slow); // 淡出，240ms
```

| 常量 | 值 | 用途 |
| --- | --- | --- |
| `Motion.Fast` | 120ms | 状态变化（悬停、按下、选中） |
| `Motion.Normal` | 180ms | 内容进入（单页、单条） |
| `Motion.Slow` | 240ms | 整块切换（换页、换视图） |

曲线统一 `CubicEaseOut`：起步快、收尾稳，桌面端最不容易察觉"卡"。
动画失败会被吞掉并恢复原状，不会把界面留在半透明状态。

> 节奏参考 WinUI 3：短交互 120ms 以内、内容进入 150~200ms、整页切换不超过 250ms。
> 超过 300ms 在桌面端点第二次就会觉得延迟。

## Tag 标签

小圆角胶囊，用于状态、分类、筛选。22px 高、字号 12、左右内边距 8、圆角 11；五种色调都取 `Wui.*` 语义色：

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `Text` | `null` | 标签文字 |
| `Tone` | `Default` | `Default` / `Accent` / `Success` / `Warning` / `Danger` |
| `IsClosable` | `false` | 右侧显示 ×；点击后淡出缩小 120ms，再从父容器移除 |
| `IsSelectable` | `false` | 可点击切换选中态（也响应 `Space` / `Enter`） |
| `IsSelected` | `false` | 选中态，支持双向绑定 |
| `IsClosed` | `false` | 只读；关闭动画结束后变为 `true` |

事件：`Closed`（关闭动画结束、已从父容器移除）。也可以不点 ×，直接调用 `Close()`。

```xml
<Tag Text="已同步" Tone="Success" />
<Tag Text="Avalonia" IsClosable="True" Closed="OnTagClosed" />
<Tag Text="未读" IsSelectable="True"
     IsSelected="{Binding OnlyUnread, Mode=TwoWay}" />
```

```csharp
var tag = new Tag { Text = "WinUI 3", Tone = TagTone.Accent, IsClosable = true };
tag.Closed += (_, _) => Remove(tag);
tag.Close();   // 和点 × 等价
```

> 样式单独一份：`<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Tag.axaml" />`

**实现要点**：柔和底色不是另配一套色值，而是模板里单独一层 `PART_Soft`：用语义色的低不透明度当底
（中性 6%，强调 / 成功 / 警告 / 危险 14%），悬停只把不透明度抬到 10% / 24%，所以深浅主题都不用各维护一套
“浅底色”，文字颜色也不会跟着变淡。选中时这一层拉满（中性用强调色，其余用自己的色调），文字切到
`Wui.OnAccent`，120ms 过渡全在样式层。关闭时给控件挂 `:closing` 伪类，`Opacity → 0` + `scale(0.86)`，
120ms 后由控件代码从父容器移除——代码只决定“什么时候”，不推动画。

![Tag 标签（深色）](docs/tag.png)
![Tag 标签（浅色）](docs/tag-light.png)

## Avatar 头像

圆形 / 圆角方形头像。有 `Source`（`IImage`）就显示图片，没有就用 `Text` 做字母头像；
底色由文本哈希决定，同一个人换页面、换深浅主题都是同一种颜色。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `Source` | `null` | 头像图片；有值时隐藏字母 |
| `Text` | `null` | 字母头像的来源文本：多词取首字母（`Ada Lovelace` → `AL`），单个英文词取前两个字母（`Ada` → `AD`），中文取第一个字（`张三` → `张`） |
| `Initials` | `null` | 手动指定字母（比如 `+3`），优先级高于自动计算 |
| `Size` | `40` | 直径（px），限制 20–96；常用 24 / 32 / 40 / 48 / 64，字号与状态点自适应 |
| `Shape` | `Circle` | `Circle` 圆形 / `Square` 圆角方形（圆角 = Size × 0.22） |
| `Status` | `None` | `None` / `Online` / `Away` / `Busy`，右下角状态点 |
| `StatusSize` | 自适应 | 只读；Size × 0.3，夹在 7–18 |

```xml
<Avatar Text="张三" Size="40" Status="Online" />
<Avatar Source="{Binding Photo}" Size="48" Shape="Square" />
<Avatar Text="Ada Lovelace" Size="32" Status="Away" />

<!-- 头像组：Overlap 是相邻头像的重叠像素，后面加的画在上层 -->
<AvatarGroup Overlap="12">
  <Avatar Text="张三" />
  <Avatar Text="李四" />
  <Avatar Text="Ada Lovelace" />
  <Avatar Text="+3" Initials="+3" />
</AvatarGroup>
```

```csharp
[ObservableProperty]
public partial IImage? Photo { get; set; }

var avatar = new Avatar
{
    Text = "Ada Lovelace",
    Size = 48,
    Shape = AvatarShape.Square,
    Status = AvatarStatus.Online
};

// 没有 Text 也没有 Source 时显示灰色 “?”，不会出现看不见的头像
var empty = new Avatar { Size = 24 };
```

> 样式单独一份：`<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Avatar.axaml" />`

**实现要点**：

1. **裁剪不用拼几何**：`PART_Root` 的 `Clip` 设成带半径的 `RectangleGeometry`（Circle 半径 = Size / 2，
   Square 半径 = Size × 0.22），图片 `Stretch="UniformToFill"` 填满也不会露出方角；`Shape` 只改半径。
2. **字母头像的身份色固定不随主题变**：8 个色值（蓝 / 紫 / 红 / 绿 / 琥珀 / 青 / 品红 / 石板灰）都是深底白字，
   同一个人换深浅主题仍是同一种颜色；哈希用 FNV-1a，不用 `string.GetHashCode`（它每个进程随机化，
   颜色会跳）。没有文本也没有图片时显示灰色 `?`。
3. **状态点**用 `Ellipse` + `Wui.Success` / `Wui.Caution` / `Wui.Danger`，2px 描边取 `Wui.LayerStrong`，
   在卡片底色上看起来像“挖”出来的；尺寸随 `Size` 自适应。
4. **`AvatarGroup` 只做布局**：Measure 时按 `Overlap` 收窄总宽，Arrange 时逐个右移；它不改头像本身，
   叠放时按子元素顺序（后面的在上层），所以 `+N` 计数头像放在最后。组内头像由样式自动加 2px 卡片色外圈。

![Avatar 头像（深色）](docs/avatar.png)
![Avatar 头像（浅色）](docs/avatar-light.png)

## SplitButton 分裂按钮

左边主操作、右边箭头展开下拉，两半各自悬停高亮，展开时保持按下态（WinUI 的 `:flyout-open`）。

```xml
<SplitButton Classes="wui" Content="保存" Click="OnSave">
  <SplitButton.Flyout>
    <MenuFlyout>
      <MenuItem Header="保存为新文件" />
      <MenuItem Header="丢弃更改" Classes="danger" />
    </MenuFlyout>
  </SplitButton.Flyout>
</SplitButton>
```

样式在 `Themes/WinUI/Menus.axaml`，和 `Button.wui` 同高（32）、同圆角（4）、同 120ms 底色过渡。

![SplitButton 分裂按钮](docs/splitbutton.png)
![SplitButton 分裂按钮（浅色）](docs/splitbutton-light.png)

## Menu 菜单

顶部菜单、子菜单、危险项、右键上下文菜单共用一套条目主题：

- 弹层：圆角 8、`Wui.Layer` 底、1px 边框、`Wui.CardShadow`；为不让阴影被 Popup 裁掉，内容加 10px 外距并用 Popup 偏移抵消
- 条目：高 32、圆角 4、悬停 `Wui.ItemHover`、按下 `Wui.ControlFillPressed`
- `Classes="danger"` 只把文字换成 `Wui.Danger`；`:separator` 用 1px `Wui.Divider`
- 勾选/单选条目在 `:checked` 时画对勾或圆点

```xml
<Menu Classes="wui">
  <MenuItem Header="文件">
    <MenuItem Header="打开…" />
    <Separator />
    <MenuItem Header="退出" Classes="danger" />
  </MenuItem>
</Menu>

<Border ContextMenu="{StaticResource FileContextMenu}" />
```

`Menu.wui` 的顶部项、`ContextMenu`/`MenuFlyout` 里的条目都自动套用主题，不用逐个写 class。

![Menu 菜单](docs/menu.png)
![Menu 菜单（浅色）](docs/menu-light.png)
![ContextMenu 右键菜单](docs/menu-context.png)
![ContextMenu 右键菜单（浅色）](docs/menu-context-light.png)

## Breadcrumb 面包屑

路径导航：中间项可点、末项是当前页；宽度不够时自动折叠成「…」，点「…」展开全部。

| 成员 | 说明 |
| --- | --- |
| `ItemsSource` / `Items` | 数据源，或直接往 `Items` 里加 |
| `DisplayMemberPath` | 对象数据源取哪个属性显示 |
| `Separator` | 分隔符，默认 `›` |
| `IsExpanded` | 是否已展开全部（折叠态由控件按可用宽度自动算） |
| `ItemClicked` | 点击前面的项时触发，参数含 `Index` / `Text` / `Item` |

```xml
<Breadcrumb ItemsSource="{Binding PathParts}" ItemClicked="OnPathClicked" />
```

```csharp
breadcrumb.ItemClicked += (_, e) => Debug.WriteLine($"{e.Index}: {e.Text}");
```

**实现要点**：控件按可用宽度计算「首项 + … + 末尾 N 项」，`…` 是一个可点的按钮；
展开后变成可横向滚动的完整路径。折叠判断在可用宽度变化（`SizeChanged`）时重算，窗口缩放会重新展开/折叠。

![Breadcrumb 面包屑](docs/breadcrumb.png)
![Breadcrumb 面包屑（浅色）](docs/breadcrumb-light.png)

## Rate 星级评分

交互与动画照搬 [HandyControl](https://github.com/HandyOrg/HandyControl) 的 `Rate`，外观按 WinUI 3 重画：

| 行为 | 说明 |
| --- | --- |
| 悬停预览 | 指针扫到第 N 颗，前 N 颗点亮，但不提交 |
| 半星 | `AllowHalf="True"` 时指针落在左半边算半颗 |
| 再点清零 | 点当前分数那颗等于取消评分（`AllowClear`） |
| 悬停放大 | 单颗星放大到 1.12 倍，120ms 过渡 |
| 键盘 | `←/→`、`Home/End` 改分数（HandyControl 没有，这里补的） |

```xml
<Rate Value="{Binding Score, Mode=TwoWay}" AllowHalf="True" ItemSize="28" />
<Rate Value="2.5" AllowHalf="True" IsReadOnly="True" />
```

> 样式文件单独一份：`<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Rate.axaml" />`

**实现上的两个巧处**（也是 HandyControl 的做法）：

1. **半星不画两套几何**：底层画空心星，顶层画实心星，外面套一个 `ClipToBounds="True"` 的 Border；
   半星时把 Border 宽度改成一半，右半边自然被裁掉。
2. **动画全在样式层**：控件代码里没有一行动画，只有一条
   `<Style Selector="RateItem:pointerover /template/ Panel#PART_Root">` 把 `RenderTransform` 改成
   `scale(1.12)`，配 `TransformOperationsTransition 120ms`；只读时再用 `.readonly` 类把它按回 `scale(1)`。

## CheckBox 勾画动画（StrokeDashOffset）

对勾不再淡入缩放，而是用虚线偏移“画”出来，做法和 HandyControl 的 CheckBox 一致：

- `Path#PART_Check` 的 `StrokeDashArray="10.3"` 约等于路径总长 16.3px ÷ 线宽 1.6；
- 未选中时 `StrokeDashOffset=10.3`，整条路径落在虚线的 gap 里，看不见；
- 选中后 Offset 归零，配 `DoubleTransition` 180ms，笔尖沿路径把对勾画完；取消勾选则反向擦除；
- 禁用态用 `Transitions="{x:Null}"` 直接给终值，不播动画；
- 颜色用 `Wui.OnAccent`（深色黑、浅色白），深浅背景都清楚。

![CheckBox 勾画](docs/checkbox-check.png)

## 滑动页签（SlidingTabIndicator）

`TabControl.wui` 的模板里不再让每个 `TabItem` 自己 `scaleX` 下划线，而是放一条共用的 3px 指示条：

- 覆盖层 `SlidingTabIndicator : Panel` 量出选中 `TabItem` 在标题层里的 `TranslatePoint` 与 `Bounds.Width`；
- 把位置写进指示条的 `Margin.Left`、长度写进 `Width`，样式里配 `ThicknessTransition`（位置）和
  `DoubleTransition`（宽度），统一 220ms `CubicEaseOut`；
- 切换页签时从旧位置滑到新位置；`LayoutUpdated` 里重新测量，所以窗口缩放、字体变化也能跟上；
- 第一次定位会临时摘掉过渡直接落位，避免启动时从左边“飞”过来；指示条不参与布局、不参与命中测试，
  页签文字不会抖。

用法和普通 `TabControl` 完全一样（`wui` 模板已自带）：

```xml
<TabControl Classes="wui">
  <TabItem Header="概览" Classes="wui"><TextBlock Text="内容" /></TabItem>
  <TabItem Header="详细设置" Classes="wui"><TextBlock Text="内容" /></TabItem>
</TabControl>
```

![滑动页签](docs/sliding-tab.png)

## ConfettiCannon 彩带粒子

`ConfettiCannon` 是 `Control` 子类，`Fire()` 从发射点生成一批小矩形，`Render` 里逐片绘制，
`DispatcherTimer` 以约 60fps 推进物理：

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `ParticleCount` | 80 | 单次粒子数，限制 1~300 |
| `StartVelocity` | 620 | 初速度（px/s），每片再随机 ±30% |
| `Angle` / `Spread` | 90 / 55 | 90 为正上方；Spread 是角度抖动范围 |
| `Gravity` | 980 | 重力加速度（px/s²） |
| `Lifetime` | 2.4 | 基础寿命（秒），每片在 0.75~1.25 倍之间 |
| `Colors` | 7 色 | 按顺序轮流使用 |
| `OriginX` / `OriginY` | 0.5 / 0.9 | 发射点相对位置（0~1） |

粒子落完（内部列表为空）立即 `Stop()` timer，空闲时不重绘、不占 CPU；`Fire()` 可重复调用，
播放中再点会追加一批，不会打断上一批。`ClipToBounds` 默认 true，放进卡片就只在卡片里飞。

```xml
<!-- 先声明命名空间：xmlns:kit="using:Npt.UiKit" -->
<Border Classes="wui-card" Width="520" Height="300" ClipToBounds="True">
  <Grid>
    <kit:ConfettiCannon x:Name="Cannon" ParticleCount="120" StartVelocity="640" />
    <Button Classes="wui accent" Content="发射彩带" Click="OnFire" />
  </Grid>
</Border>
```

```csharp
private void OnFire(object? sender, RoutedEventArgs e) => Cannon.Fire();
```

![彩带粒子](docs/confetti.png)

## 控件示例（NptUiKit.Demo）

一个原生控件对应侧边栏一个菜单项，右侧用页签分开「效果」和「使用方式」；窗口居中，
深浅色切换在侧边栏底部。当前覆盖：

| 分类 | 控件页 |
| --- | --- |
| 基础 | 基线样式 Baseline（裸控件 vs Classes="wui" 对照）、Label 文本、字体阶梯 Typography、颜色 Colors、Separator 分隔符 |
| 按钮 | Button、ToggleButton（含 switch 开关）、SplitButton 分裂按钮、LoadingButton 加载按钮 |
| 输入 | CheckBox（勾画动画）、RadioButton、ComboBox、TextBox、NumericUpDown、Slider、Rate 星级评分、SearchBar 搜索框、ToggleBlock 可选卡片、ColorPicker 取色器、DatePicker 日期时间 |
| 数据展示 | ListBox、TreeView 树、TableView 自制表格（可编辑/排序/调宽/列宽快照）、Pagination 分页、StepBar 步骤条、TabControl、SlidingTab 滑动页签、Expander、Card/Badge、ProgressBar、CirclePanel 环形布局、HoneycombPanel 蜂窝布局、Breadcrumb 面包屑、UniformSpacingPanel 等距布局、WaterfallPanel 瀑布流、Avatar 头像、SlideCarousel 轮播 |
| 反馈 | ToolTip、ConfettiCannon 彩带粒子、Loading 加载、Empty 空状态、Shimmer 骨架屏、Tag 标签、Menu 菜单、Dialog 对话框、InfoBar 信息条 、**Message 消息提示** |
<<<<<<< HEAD
| 按钮 | Button、ToggleButton（含 switch 开关）、SplitButton 分裂按钮 |
| 输入 | CheckBox（勾画动画）、RadioButton、ComboBox、TextBox、NumericUpDown、Slider、Rate 星级评分、SearchBar 搜索框、ColorPicker 取色器 |
| 数据展示 | ListBox、TableView 自制表格（可编辑/排序/调宽）、Pagination 分页、StepBar 步骤条、TabControl、SlidingTab 滑动页签、Expander、Card/Badge、ProgressBar、CirclePanel 环形布局、HoneycombPanel 蜂窝布局、Avatar 头像 |
=======
| 按钮 | Button、ToggleButton（含 switch 开关） |
| 输入 | CheckBox（勾画动画）、RadioButton、ComboBox、TextBox、NumericUpDown、Slider、Rate 星级评分、SearchBar 搜索框、DatePicker 日期时间 |
| 数据展示 | ListBox、TreeView 树、TableView 自制表格（可编辑/排序/调宽）、Pagination 分页、StepBar 步骤条、TabControl、SlidingTab 滑动页签、Expander、Card/Badge、ProgressBar、CirclePanel 环形布局、HoneycombPanel 蜂窝布局、Avatar 头像 |
>>>>>>> feat/trees
| 反馈 | ToolTip、ConfettiCannon 彩带粒子、Loading 加载、Dialog 对话框、Tag 标签 |

![单选按钮](docs/per-7.png)
![滑块](docs/per-11.png)
![折叠面板](docs/per-14.png)
![TableView](docs/tableview.png)
![字体阶梯](docs/winui-0.png)

```bash
dotnet run --project samples/NptUiKit.Demo

# 截图：按标题选页（推荐，不随页面顺序变化）
NPT_PAGE_TITLE="Dialog" NPT_TAB=1 NPT_SCREENSHOT=out.png NPT_THEME=light \
  dotnet run --project samples/NptUiKit.Demo

# 也可以按序号选页（不含分类标题，从 0 开始）
NPT_PAGE=7 NPT_TAB=1 NPT_SCREENSHOT=out.png NPT_THEME=light \
  dotnet run --project samples/NptUiKit.Demo
```

加控件 = 在 `DemoPages.All` 里加一项（分类/标题/说明/预览/用法）；控件样式放
`Themes/WinUI/<Name>.axaml`，并在 `App.axaml` 里加一行 `StyleInclude`。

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

## 测试

布局面板有 headless 断言（Avalonia.Headless + xunit v3），不需要显示器：

```bash
dotnet run --project tests/NptUiKit.Tests/NptUiKit.Tests.csproj -c Release
```

覆盖范围目前是纯几何逻辑（CirclePanel 四等分/逆时针、HoneycombPanel 半单元偏移/换行、
UniformSpacingPanel 换行行距、WaterfallPanel 三列与列内间距）和 `Rate` 的取值夹取。
交互类控件（Dialog、SearchBar 等）仍靠 `samples/NptUiKit.Demo` 的截图验收。

## 构建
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

## UniformSpacingPanel 等距布局

子元素按自身 `DesiredSize` 沿一个方向等间距排开，放不下时自动换行；只有布局、没有样式文件。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `Orientation` | `Horizontal` | `Horizontal` 从左到右、`Vertical` 从上到下 |
| `ItemSpacing` | `8` | 同一行（列）里相邻元素的间距，负值按 0 处理 |
| `LineSpacing` | `8` | 行与行（列与列）之间的间距 |
| `Wrap` | `True` | `True` 放不下自动换行；`False` 只排一行（列），超出部分裁掉 |

水平方向每行从 `x = 0` 开始，后继元素 `x += 上一个宽度 + ItemSpacing`；
再放一个就会超过可用宽度时换到下一行，行高取该行最高的子元素，
下一行的 `y = 上一行 y + 行高 + LineSpacing`。`Orientation="Vertical"` 时把横纵对调，换行变成换列。
子元素保留自己的宽高，不同大小的块可以混排。

```xml
<UniformSpacingPanel Width="660" ItemSpacing="10" LineSpacing="12" Wrap="True">
  <Border Width="120" Height="72" CornerRadius="8"
          Background="{DynamicResource Wui.Accent}">
    <TextBlock Text="1" FontSize="18" FontWeight="SemiBold"
               Foreground="{DynamicResource Wui.OnAccent}"
               HorizontalAlignment="Center" VerticalAlignment="Center" />
  </Border>
  <!-- 其余子元素照写；一行放不下时自动换到下一行 -->
</UniformSpacingPanel>
```

```csharp
var panel = new UniformSpacingPanel
{
    Orientation = Orientation.Horizontal,   // Vertical 时按高度换列
    ItemSpacing = 10,                      // 同一行相邻元素间距
    LineSpacing = 12,                      // 行距
    Wrap = true                            // false 时只排一行
};

panel.Children.Add(block);                 // 子元素保留自身宽高
```

实现要点：

- `MeasureOverride` 和 `ArrangeOverride` 共用同一个 `BuildLayout`：测量按可用宽度分行，
  排布按最终宽度再算一次，两遍的行规则完全一致，不会出现"量一行、排两行"的抖动。
- 行内交叉方向按行首对齐，行高只由该行最高的子元素决定；块矮的地方留白，不会被拉伸。
- 主方向尺寸无限时（例如放在 `StackPanel` 里）不换行，`DesiredSize` 就是排成一行（列）的自然尺寸；
  `Wrap=False` 时同样只排一行，溢出部分交给 `ClipToBounds`（默认 `true`）。
- 宽度再小也至少放一个子元素；比可用宽度还宽的子元素单独占一行，超出部分裁掉，不抛异常。
- 换行判断带 `0.01` 的浮点容差，正好铺满整行时不会因为累积误差多折一行。

![等距布局](docs/uniformspacing.png)

## WaterfallPanel 瀑布流

多列瀑布流：按顺序把每个子元素放进当前最矮的一列，读起来像自然落下的卡片；
只有布局、没有样式文件。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `Columns` | `0` | 列数；`0` 表示按 `MinColumnWidth` 和可用宽度自动计算 |
| `MinColumnWidth` | `180` | 自动列数时的最小列宽；显式 `Columns` 时只用于量子元素 |
| `ColumnSpacing` | `12` | 列与列之间的间距 |
| `RowSpacing` | `12` | 同一列内相邻卡片的间距 |

自动列数 `n = floor((可用宽度 + ColumnSpacing) / (MinColumnWidth + ColumnSpacing))`（至少 1），
再按 `列宽 = (可用宽度 - ColumnSpacing × (n - 1)) / n` 把宽度平均分掉；
显式 `Columns` 时列宽也按这个公式算，宽度变化会重新分列。

```xml
<WaterfallPanel Width="680" Columns="0" MinColumnWidth="180"
                ColumnSpacing="12" RowSpacing="12">
  <Border Height="120" CornerRadius="8"
          Background="{DynamicResource Wui.Accent}">
    <TextBlock Text="01" FontSize="26" FontWeight="SemiBold"
               Foreground="{DynamicResource Wui.OnAccent}" Margin="14,8" />
  </Border>
  <!-- 其余卡片照写；高度不同，自动补进当前最矮的列 -->
</WaterfallPanel>
```

```csharp
var panel = new WaterfallPanel
{
    Columns = 0,              // 0 = 按最小列宽自动算列数
    MinColumnWidth = 180,
    ColumnSpacing = 12,
    RowSpacing = 12
};

panel.Children.Add(card);     // 卡片高度决定瀑布流的落点
```

实现要点：

- `MeasureOverride` 先按列宽、无限高度量每个子元素（文字在列宽内自然换行），再逐个放进当前最矮的列；
  同高时取最左列，排布稳定、不随测量顺序抖动。
- `DesiredSize` 的高度 = 最高一列的底部（不含最后一条 `RowSpacing`），宽度取可用宽度：
  面板高度自动撑开，宽度变化时整片重新分配。
- 子元素按列宽排布，`HorizontalAlignment=Stretch` 的卡片会铺满整列；卡片只负责自己的高度
  （固定 `Height` 或由内容撑开）。
- 可用宽度无限时（放在 `StackPanel` 里）按 `MinColumnWidth` 宽排一列；`ClipToBounds` 默认 `true`，
  内容超出时裁掉而不是抛异常。

![瀑布流](docs/waterfall.png)
## InfoBar 信息条

WinUI 3 的 InfoBar：一条带状态色的横幅，用来提示「更新可用 / 保存成功 / 空间不足 / 同步失败」
这类整块信息。底色不新增色板——在 `Wui.LayerStrong` 上叠一层 14% 的语义色，
深色下是墨绿 / 橄榄 / 暗红，浅色下是淡绿 / 淡黄 / 淡红，一套值两边都成立。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `Severity` | `Info` | `Info` / `Success` / `Warning` / `Error`，决定图标、强调条和淡染底色 |
| `Title` | 空 | 标题；为空时只显示正文（不占位） |
| `Message` | 空 | 正文，自动换行 |
| `IsClosable` | `false` | 右侧是否显示关闭按钮 |
| `IsOpen` | `true` | 是否展开；默认 `TwoWay`，点关闭按钮会写回 `false` |
| `ShowIcon` | `true` | 是否显示左侧状态图标（圆点 i / 对勾 / 三角感叹号 / 圆叉） |
| `Action` | `null` | 右侧操作区内容槽，通常放 `Button Classes="wui sm"` |

```xml
<StackPanel Spacing="8">
  <InfoBar Severity="Warning"
           Title="存储空间不足"
           Message="剩余 120 MB，继续导入可能失败。">
    <InfoBar.Action>
      <Button Classes="wui sm" Content="查看详情" />
    </InfoBar.Action>
  </InfoBar>

  <!-- 可关闭：点 × 把 IsOpen 置 false，淡出播完才隐藏 -->
  <InfoBar Severity="Info"
           IsClosable="True"
           IsOpen="{Binding IsTipOpen, Mode=TwoWay}"
           Title="新功能提示"
           Message="这一条可以手动关闭。" />
</StackPanel>
```

```csharp
var bar = new InfoBar
{
    Severity = InfoBarSeverity.Error,
    Title = "同步失败",
    Message = "无法连接服务器，请检查网络后重试。",
    Action = retryButton,   // 右侧操作区，不放就自动收掉
    IsClosable = true       // 右侧出现关闭按钮
};

bar.IsOpen = false;   // 180ms 淡出结束后隐藏
bar.IsOpen = true;    // 重新展开，再播一次出现动画
```

> 样式单独一份：`<StyleInclude Source="avares://NptUiKit/Themes/WinUI/InfoBar.axaml" />`。

![InfoBar 信息条](docs/infobar.png)
![InfoBar 信息条（浅色）](docs/infobar-light.png)

**实现要点**：

- 四态不写死颜色：`InfoBar.cs` 按 `Severity` 挂上 `severity-info` / `severity-success` /
  `severity-warning` / `severity-error` 类，`InfoBar.axaml` 用 `/template/` 选择器换图标几何和
  三处颜色（淡染底、强调条、图标），`Info` 直接复用 `Wui.Accent`；
- 图标是四条 20×20 坐标系里的 `StreamGeometry` 描边路径，没有引外部图标库；
- 出现 / 收起：`PART_Frame` 从 `scaleY(0.86)` + `Opacity 0` 过渡到 1，180ms `CubicEaseOut`；
  关闭时摘掉 `.open` 反向播放，200ms 后再把 `IsVisible` 置 false，不会"动画没播完就消失"；
  关闭动画期间又重新打开时用版本号作废旧动画；
- 右侧按钮悬停是 120ms 的 `Wui.ItemHover` 底色过渡，和其他 `wui` 控件一致；
- 多条堆叠不需要宿主控件：放进 `StackPanel` 就是自然上下排列，关掉一条后下面的自动补位。

<<<<<<< HEAD
## ColorPicker 取色器

WinUI 3 观感的取色器：48×48 预览色块 + 十六进制输入 + 三条渐变滑条（可选 A）+ 一组 20 色预设色板。
颜色以 HSV 保存，拖到 V=0 的纯黑也不会丢掉色相和饱和度，拉回来还是原来的颜色。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `Color` | `#0A84FF` | 当前颜色（`Avalonia.Media.Color`），默认 `TwoWay` 绑定 |
| `ShowHexInput` | `true` | 是否显示十六进制输入框 |
| `IsAlphaEnabled` | `false` | 打开后多一条 A 滑条，十六进制接受 `#AARRGGBB`；关掉时把颜色恢复为不透明 |

| 事件 | 参数 | 说明 |
| --- | --- | --- |
| `ColorChanged` | `Color` | 拖滑条、点色板、输入合法十六进制、外部赋值都会触发 |

```xml
<ColorPicker Width="320"
             Color="{Binding PickedColor, Mode=TwoWay}"
             ShowHexInput="True"
             IsAlphaEnabled="False" />
=======
## TreeView 树

**这是样式层，控件是 Avalonia 原生的 `TreeView` / `TreeViewItem`**：没有新增控件类，只替换了
`TreeViewItem` 的模板，并把状态与度量挂在 `TreeView.wui` / `TreeViewItem.wui` 上。

| 项 | 取值 |
| --- | --- |
| 行高 / 圆角 | 32px / 4px |
| 悬停 / 选中 | `Wui.ItemHover` / `Wui.ItemSelected` |
| 选中条 | 左侧 3px 强调色，画在覆盖层，不占列宽、不压字 |
| 缩进 | 16px/级（复用 Avalonia 的 `TreeViewItemIndentConverter`，Level × 16） |
| 展开箭头 | 同一个几何旋转 90°，120ms `CubicEaseOut` |
| 焦点框 | 2px `Wui.FocusOuter`，覆盖层，不撑动内容 |
| 图标 | Header 里可选放 `Path.wui-tree-icon`（16px，`TextSecondary` / `TextTertiary`） |
| 禁用 | 整行 40% 不透明度，光标改回箭头 |

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/TreeView.axaml" />

<TreeView Classes="wui">
  <TreeViewItem Classes="wui" Header="源码" IsExpanded="True">
    <TreeViewItem Classes="wui" Header="Controls" />
    <TreeViewItem Classes="wui" Header="Themes" />
  </TreeViewItem>
</TreeView>
```

```csharp
var root = new TreeViewItem { Header = "源码", IsExpanded = true };
root.Classes.Add("wui");

var child = new TreeViewItem { Header = "Controls" };
child.Classes.Add("wui");
root.Items.Add(child);

var tree = new TreeView();
tree.Classes.Add("wui");
tree.Items.Add(root);
```

**实现要点**：

- 悬停伪类写在模板里的 `Border#PART_LayoutRoot` 上，而不是 `TreeViewItem` 上：Avalonia 的
  `:pointerover` 会顺着祖先链生效，写在控件上时鼠标停在子节点会把整条祖先链都点亮。
- 选中条和焦点框都放在覆盖层（`Panel` 的最后两个 `Border`），不参与布局，选中 / 聚焦时文字一像素都不动。
- 行底色铺满整行，缩进只作用在内容 `Grid` 上，所以嵌套很深的行也有完整的悬停 / 选中背景。
- 箭头复用同一段几何做旋转（不换 `Data`），`TreeViewItem` 的 `:empty` 时隐藏但保留 16px 占位，
  同级的文字仍然对齐。

![TreeView 树](docs/treeview.png)

## DatePicker / TimePicker / CalendarDatePicker 日期时间

**同样是样式层**：三个控件都是 Avalonia 原生的，`wui` 只负责 WinUI 3 外观。

| 项 | 取值 |
| --- | --- |
| 输入框 | 32px 高、圆角 4、`Wui.ControlFill` 底 + `Wui.ControlBorder` 边 |
| 悬停 | `Wui.ControlFillHover` + `Wui.ControlBorderStrong` |
| 聚焦 | 强调色边框、底部 2px（和 `TextBox.wui` 一致），底色 `Wui.LayerStrong` |
| 弹出层 | `Wui.Layer` 底、圆角 8、`Wui.CardShadow` |
| 选中项 | 强调色实心 + `Wui.OnAccent` 文字（滚轮列表与日历一致） |
| 日历格 | 圆角 4，悬停 `Wui.ItemHover`，选中实心强调色 |

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Pickers.axaml" />

<DatePicker Classes="wui" SelectedDate="{Binding DueDate, Mode=TwoWay}" />
<TimePicker Classes="wui" SelectedTime="{Binding AlarmTime, Mode=TwoWay}" />
<CalendarDatePicker Classes="wui" SelectedDate="{Binding DueDate, Mode=TwoWay}"
                    PlaceholderText="选择日期" />
>>>>>>> feat/trees
```

```csharp
[ObservableProperty]
<<<<<<< HEAD
public partial Color PickedColor { get; set; } = Color.Parse("#0A84FF");

// 拖动滑条 / 点色板 / 输入十六进制都会触发
picker.ColorChanged += (_, color) => Debug.WriteLine(color);

// 透明度默认关闭；打开后多一条 A 滑条
picker.IsAlphaEnabled = true;
```

> 样式单独一份：`<StyleInclude Source="avares://NptUiKit/Themes/WinUI/ColorPicker.axaml" />`。

![ColorPicker 取色器](docs/colorpicker.png)
![ColorPicker 取色器（浅色）](docs/colorpicker-light.png)

**实现要点**：

- **十六进制输入**：`TextChanged` 里即时解析 6 位（开启透明度后还有 8 位 `AARRGGBB`）；
  合法就写回 `Color`，非法只给输入框加 `.invalid` 类把文字变红，不拦按键、不改颜色；
- **渐变轨道**：色带都不是写死色——H 是固定彩虹；S 是「当前 V 的灰 → 当前色相的纯色」；
  V 是「黑 → 当前色相 / 饱和度的最亮色」；A 是「透明 → 当前色」。S / V / A 在拖滑条时重画；
- **滑条本身是标准 `Slider`**：模板里只放一条渐变 `Border` 当底，`Track` 的增减按钮模板改成透明，
  所以拖动、点击定位、键盘 ←/→ 全部照常可用；
- **色板 20 个**：前 4 个是 `Wui.Accent` / `Success` / `Caution` / `Danger`，通过
  `GetResourceObservable` 绑定主题资源，浅色主题下自动换成对应的浅色主题值；另外 16 个是常用固定色，
  只是色板数据。选中态是外圈 2px 描边环（120ms 过渡）；
- **色块 120ms 过渡**：预览色块的 `BrushTransition` 放在 `ColorPicker.ready` 选择器里，
  模板刚应用时直接写终值（避免「透明 → 颜色」卡在第一帧），之后改色才有过渡；
- 界面配色全部取 `Wui.*`，控件代码里没有界面颜色常量。

**已知限制**：透明度没有棋盘格衬底，半透明颜色在预览里直接与卡片底色混色；色板只做选中环，不做
「最近色」高亮。

## Empty 空状态

空列表、空搜索结果、还没开始的任务：一块居中的占位区域，图标 + 标题 + 说明 + 操作按钮槽。
留白给足（内边距 48,40、图标 96px、图标到标题 20、说明到操作 20），空页面才不会像"加载失败"。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `Title` | `暂无内容` | 标题：18px SemiBold、`Wui.TextSecondary`，居中换行 |
| `Description` | `这里还没有内容。` | 说明：12px、`Wui.TextTertiary`；设为空字符串时整行收起 |
| `Icon` | 内置文件夹描边 | `Geometry`，`Icon="M…"` 换成自己的图标（只描边、不填充） |
| `Action` | `null` | 操作按钮槽：任意控件（按钮、链接、一整行操作），为空时收起 |
| `Compact` | `false` | 紧凑模式：图标 44、标题 14、说明 11、内边距 24,20（尺寸减半） |

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Empty.axaml" />

<Empty Title="还没有反馈"
       Description="使用中遇到问题，或有想加的功能，都可以在这里告诉我们。">
  <Empty.Action>
    <Button Classes="wui accent" Content="写第一条反馈" />
  </Empty.Action>
</Empty>

<!-- Compact：尺寸减半；Icon 换成任意 Geometry（这里是个放大镜） -->
<Empty Compact="True" Title="没有匹配结果" Description="换个关键词试试。"
       Icon="M40,16 A24,24 0 1 1 40,64 A24,24 0 1 1 40,16 M57,57 L78,78" />
```

```csharp
var empty = new Empty
{
    Title = "还没有反馈",
    Description = "使用中遇到问题，都可以告诉我们。",
    Action = new Button { Content = "写第一条反馈", Classes = { "wui", "accent" } }
};

empty.Compact = true;   // 也可以直接在 XAML 里写 Compact="True"
=======
public partial DateTime? DueDate { get; set; } = new(2026, 11, 29);

[ObservableProperty]
public partial TimeSpan? AlarmTime { get; set; } = new(14, 30, 0);
>>>>>>> feat/trees
```

**实现要点**：

<<<<<<< HEAD
- 模板是一列居中的 `StackPanel`：图标 `Opacity="0.3"` + `Wui.Text`（30% 透明度），
  标题 `Wui.TextSecondary`、说明 `Wui.TextTertiary`，层次拉开又不抢视线。
- 图标默认是 96×96 viewBox 的单条 `StreamGeometry`（文件夹描边），`Stretch="Uniform"`
  缩放到你传入的 `Icon`；换成任意 `Geometry` 都只描边、不填充，风格统一。
- 说明或操作槽为空时自动收起：`HasDescription` / `HasAction` 两个只读属性直接绑到
  `IsVisible`，`StackPanel` 不会留下空行间距。
- Compact 不改代码：`Compact` 变化时挂 `:compact` 伪类，尺寸全部由
  `Empty:compact /template/ ...` 在样式层覆盖成一半。

![Empty 空状态](docs/empty.png)

![Empty 空状态（浅色）](docs/empty-light.png)

## Shimmer 骨架屏

加载中的占位块：一块圆角 `Border`，内部一条半透明渐变横扫，1.6s 一轮、无限循环。
文本行、头像圆、卡片块都是同一个 `Shimmer`，只改 `Width` / `Height` / `CornerRadius`；
状态切换时把骨架换成内容即可。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `CornerRadius` | 4 | 占位块圆角；圆形头像传高度的一半（48 的头像 → 24） |
| `BaseColor` | 深色 `Wui.ControlFill`（#0FFFFFFF）/ 浅色 #14000000 | 占位底色；浅色用 `Wui.ControlFill` 会停在白卡片上看不见，所以单独给了浅灰 |
| `HighlightColor` | 深色 #1FFFFFFF / 浅色 #4DFFFFFF | 扫光色，同色更亮；换任意画刷都行 |

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Shimmer.axaml" />

<!-- 文本行 -->
<Shimmer Height="12" Width="180" />

<!-- 头像圆：圆角 = 高度的一半 -->
<Shimmer Width="48" Height="48" CornerRadius="24" />

<!-- 卡片块 -->
<Shimmer Width="148" Height="76" CornerRadius="8" />
```

```csharp
var avatar = new Shimmer
{
    Width = 48,
    Height = 48,
    CornerRadius = new CornerRadius(24)
};

// 换底色 / 高亮色（默认跟随主题）
avatar.BaseColor = new SolidColorBrush(Color.Parse("#1FFFFFFF"));
avatar.HighlightColor = new SolidColorBrush(Color.Parse("#4DFFFFFF"));
```

**实现要点**：

- 模板只有两层：底色 `Border` + 高亮 `Border`；高亮层用 `transparent → 黑 → transparent`
  的 `LinearGradientBrush` 当 `OpacityMask`（起止点用 `0%,0%` / `100%,0%` 相对坐标），
  中间实、两头虚，就是一条柔边光带。遮罩只含黑白，颜色完全由 `HighlightColor` 决定。
- 动画全在样式层：`Style.Animations` 每 1.6s 把高亮层的 `TranslateTransform.X` 从
  `SweepStart`（-宽度）推到 `SweepEnd`（+宽度），`IterationCount="INFINITE"`；
  两个只读属性在 `Bounds` 变化时更新，控件多宽都能从画面外扫到画面外，不依赖固定像素，
  也没有 `DispatcherTimer`。
- 首尾都在画面外，循环时没有跳变；挂上可视树加 `:running` 伪类，离开时去掉，控件隐藏时
  Avalonia 自动暂停样式动画。
- 根 `Border` 的 `ClipToBounds="True"` 会按 `CornerRadius` 裁切（Avalonia 12 的
  `ClipToBoundsRadius`），所以 48×48、圆角 24 的头像骨架扫光不会在四个角露方。

![Shimmer 骨架屏](docs/shimmer.png)

![Shimmer 骨架屏（浅色）](docs/shimmer-light.png)

## LoadingButton 加载按钮

带加载态的强调按钮：`IsBusy="True"` 时正文换成转圈、自动禁用，操作结束后回到正常按钮。
外观与 `Button.wui accent` 一致（强调色实心、圆角 4、高 32）。

| 成员 | 默认 | 说明 |
| --- | --- | --- |
| `IsBusy` | `False` | 忙碌态：显示转圈并禁用点击 |
| `SpinnerSize` | 16 | 转圈直径（px），限制在 10–24 |
| `Content` | — | 正常态正文（任意内容，不限于字符串） |
| `RunAsync(Func<Task>)` | — | 异步友好用法：置忙 → 等待 → 复原；不重入，异常也会复原 |

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/LoadingButton.axaml" />

<LoadingButton Content="保存并同步" Click="OnSaveClick" />
<LoadingButton Content="固定忙碌" IsBusy="True" />
<LoadingButton Content="禁用" IsEnabled="False" />
```

```csharp
private async void OnSaveClick(object? sender, RoutedEventArgs e)
{
    if (sender is LoadingButton button)
        await button.RunAsync(() => SaveAsync());   // Demo 里用 Task.Delay(1500) 模拟
}
```

**实现要点**：

- **宽度不跳变**：正文不隐藏、也不离开布局，忙碌时只把 `Opacity` 压到 0；转圈是同一个 `Grid`
  里叠上去的另一层，所以「保存并同步 → 转圈」按钮的宽高都保持原样；
- **禁用不覆盖用户的绑定**：重写 `IsEnabledCore => base.IsEnabledCore && !IsBusy`，`IsBusy`
  变化时调 `UpdateIsEffectivelyEnabled()`；ViewModel 里绑的 `IsEnabled` 不会被顶掉；
- **动画只在样式层**：转圈复用 Loading 的 3/4 圆弧，`:busy /template/ Panel#PART_Spin`
  里 1s 一圈的 `RotateTransform` 动画；离开忙碌态动画自动停，控件代码没有 timer；
- **忙碌 ≠ 普通禁用**：忙碌时保持强调色实心 + `Wui.OnAccent` 转圈，一眼能看出「正在处理」；
  真正 `IsEnabled="False"` 才走 `ControlFillPressed` + `TextDisabled` 的灰色禁用外观；
- `RunAsync` 内部用 `SetCurrentValue` 写 `IsBusy`，不会把外面声明的绑定顶掉。

![LoadingButton 加载按钮](docs/loadingbutton.png)
![LoadingButton 加载按钮（浅色）](docs/loadingbutton-light.png)

## ToggleBlock 可选卡片

可选择的设置卡片：整卡可点，`IsChecked` 双向绑定；选中时有强调色描边、6% 强调底色和
右上角对勾徽标。常见用法是一组单选项（Demo 里是 3 张备份策略卡片，默认选中第一张）。

| 成员 | 默认 | 说明 |
| --- | --- | --- |
| `IsChecked` | `False` | 选中状态（`bool?`），默认双向绑定 |
| `Title` | `null` | 卡片主标题 |
| `Description` | `null` | 说明文字，自动换行 |
| `Icon` | `null` | 可选 `Geometry`；为空时图标区不占位 |
| `IconSize` | 20 | 图标边长（px），限制在 12–32 |
| `CornerRadius` | 8 | 卡片圆角（继承自 Button） |

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/ToggleBlock.axaml" />

<ToggleBlock Title="标准保护"
             Description="每日增量备份，保留最近 30 天。"
             Icon="{StaticResource ShieldIcon}"
             IsChecked="{Binding IsStandard, Mode=TwoWay}" />
```

```csharp
var card = new ToggleBlock
{
    Title = "性能优先",
    Description = "只备份源码与配置。",
    Icon = Geometry.Parse("M13,2 L4,14 H10 L9,22 L20,9 H13 Z"),
    IsChecked = true
};

// 一组单选：监听 IsCheckedChanged，把同组其余卡片关掉（见 Demo 的 ToggleBlockPage）
card.IsCheckedChanged += (_, _) => { /* ... */ };
```

**实现要点**：

- 继承 `ToggleButton`：点击整卡切换、Space/Enter 切换、焦点与自动化 Peer 都是现成的，
  这里只补了「Enter 没被基类处理时」的兜底，并给图标区挂 `:icon` 伪类；
- **6% 强调底色不新增色值**：模板里单独一层 `PART_Wash`（`Wui.Accent` + `Opacity="0.06"`），
  内容放在上层，透明度不会影响文字；浅色 / 深色都只维护一份颜色；
- 对勾徽标：`Opacity 0→1`、`scale(0.8)→scale(1)`，120ms `CubicEaseOut`；
- 没有 `Icon` 时 `Auto` 列宽收成 0，不会留下空白图标位；
- 焦点框和 LoadingButton 一样画在覆盖层，2px 的焦点描边不会把卡片内容挤动；
- 禁用态：整体 40% 不透明度 + 取消手型光标，选中/未选中仍可辨认。

![ToggleBlock 可选卡片](docs/toggleblock.png)
![ToggleBlock 可选卡片（浅色）](docs/toggleblock-light.png)
## SlideCarousel 轮播

图片 / 卡片轮播：内容区圆角 8 裁切，左右箭头悬停淡入，底部指示点当前页拉长成强调色胶囊。

| 成员 | 默认 | 说明 |
| --- | --- | --- |
| `ItemsSource` | 空 | 任意 `IEnumerable`；元素是控件（Border / Image）时直接显示，是数据时配合 `ItemTemplate` |
| `ItemTemplate` | 空 | 数据项模板；直接放控件时留空 |
| `SelectedIndex` | `0` | 当前页，**从 0 开始**，默认 `Mode=TwoWay`，越界自动夹取；空集合为 `-1` |
| `AutoPlay` | `false` | 是否自动播放；少于 2 项时自动失效 |
| `AutoPlayInterval` | `4s` | 自动播放间隔，最小 `500ms`；悬停、拖拽、手动切换都会重新计时 |
| `SelectionChanged` | — | `EventHandler<int>`，切换时给出新的索引 |

```xml
<!-- 样式单独一份 -->
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/SlideCarousel.axaml" />

<!-- Window 上声明：xmlns:npt="using:Npt.UiKit"
     Avalonia 12 自带一个同名的 Avalonia.Controls.SlideCarousel，默认 xmlns 会解析到它，
     所以这里必须用 npt: 前缀指定 NptUiKit 的 SlideCarousel -->
<SlideCarousel Width="720" Height="320"
              ItemsSource="{Binding Banners}"
              SelectedIndex="{Binding BannerIndex, Mode=TwoWay}"
              AutoPlay="True"
              AutoPlayInterval="0:0:4">
  <SlideCarousel.ItemTemplate>
    <DataTemplate x:DataType="vm:Banner">
      <Image Source="{Binding Image}" Stretch="UniformToFill" />
    </DataTemplate>
  </SlideCarousel.ItemTemplate>
</SlideCarousel>
```

```csharp
// 也可以直接放控件：卡片、Border、任意 Control。
// 同时 using Avalonia.Controls 时写全名，避免和框架自带的 SlideCarousel 冲突。
var carousel = new Npt.UiKit.SlideCarousel
{
    Width = 720,
    Height = 320,
    AutoPlay = true,
    AutoPlayInterval = TimeSpan.FromSeconds(4)
};

carousel.ItemsSource = new Control[] { firstCard, secondCard, thirdCard };
carousel.SelectionChanged += (_, index) => Debug.WriteLine($"第 {index + 1} 张");
```

**实现要点**

1. **两层画面滑过去**：`PART_Stage` 里同时挂新旧两个 `ContentPresenter`，旧页 `translateX(±宽度)` 滑出并淡出，
   新页从反方向滑入并淡入，220ms `CubicEaseOut`；收尾时把旧层摘掉，屏幕上最多两层。
   连续快速点击只保留最后一次切换（动画带序号，旧的收尾会失效）。
2. **拖拽 1:1 跟随**：`PointerPressed / Moved / Released` 记录起点；超过 5px 开始拖拽，
   临时摘掉过渡让内容贴着指针走；松手超过 40px 按方向切换，否则 220ms 回弹。
   箭头和指示点本身是 `Button`，按下时不会启动拖拽。
3. **自动播放**：`DispatcherTimer` 按 `AutoPlayInterval` 走；指针悬停、按住拖拽、手动切换都会停表 / 重新计时，
   离开后继续。`ItemsSource` 少于 2 项时不启动，箭头和指示点一起隐藏。
4. **指示点**：未选中是 6px 圆点，当前页 `Width 6 → 18` 拉长成胶囊（`CornerRadius=3`），
   配 120ms 的 `DoubleTransition` 和 `BrushTransition`；底板是一层半透明 `LayerStrong`，放在图片上也看得清。
5. **空状态**：集合为空时显示「暂无内容」，内容区保持 `Wui.LayerAlt` 底色和 8px 圆角，不会出现一块空白。

> C# 侧同理：`Avalonia.Controls` 命名空间里也有 `SlideCarousel`，同时 `using` 两边时请写 `Npt.UiKit.SlideCarousel`。

![SlideCarousel 轮播（深色）](docs/carousel.png)
![SlideCarousel 轮播（浅色）](docs/carousel-light.png)
=======
- 模板部件名按 Avalonia 12.1.6 的 Fluent 主题核对过：`DatePicker` / `TimePicker` 的外框在
  `Button#PART_FlyoutButton` 的 `ContentPresenter#PART_ContentPresenter` 上，`CalendarDatePicker`
  在 `Border#Background` 上；弹出层分别是 `DatePickerPresenter` / `TimePickerPresenter` / `Calendar`。
- 弹出层里的 `Calendar` 是 `CalendarDatePicker` 模板内的实例，无法再挂类，所以用
  `CalendarDatePicker.wui Calendar` 的逻辑树后代选择器换成同一套 `WuiCalendarTheme`；
  单独使用 `Calendar Classes="wui"` 时也套这个主题。
- `Calendar` 的模板必须保留 `PART_Root`，且第一个孩子是 `PART_CalendarItem`：`Calendar` 在
  `OnApplyTemplate` 里靠 `Root.Children[0]` 取到 `CalendarItem` 并设置 `Owner`，缺了它选中日期、
  键盘和翻页都不会工作。阴影因此画在垫底的 `PART_Shadow` 上，外框与圆角仍由 `CalendarItem` 自己画。
- 日期格用 `CalendarDayButton` 的 `:selected` / `:pointerover` / `:inactive` 状态改底色，
  深浅色都由动态资源驱动。

![DatePicker 日期时间](docs/pickers.png)
>>>>>>> feat/trees

## 版本

- 未发布：新增 `MessageHost` / `MessageService` 顶部居中消息提示（Element UI Message 风格，含 9 个测试与示例页）
- 0.4.0：控件补齐到 45 个示例页：InfoBar、Tag、Avatar、Empty、Shimmer、UniformSpacingPanel、WaterfallPanel、
  SlideCarousel、LoadingButton、ToggleBlock、ColorPicker、Breadcrumb、SplitButton/Menu/Flyout、TreeView 与
  日期时间选择器样式；侧边栏分组折叠、Dialog 焦点陷阱、TableView 列宽快照、13 个 headless 测试与 CI
- 0.3.0：照 HandyControl 补齐控件与动效：`Rate`、`Dialog`/`MessageBox`、`Pagination`、`StepBar`、
  `SearchBar`、`Loading`、`CirclePanel`、`HoneycombPanel`、`ConfettiCannon`、CheckBox 勾画动画、滑动页签指示条
- 0.2.0：新增 Compact（iOS 观感）设计层，ProxyBridge 的设计系统并入 kit
- 0.2.0：WinUI 3 风格控件层（`Themes/WinUI/`），按 Fluent 2 官方字体阶梯/度量/主题资源校准
  + 图标 + 侧边栏控件示例 `samples/NptUiKit.Demo`
- 0.1.0：色板 + 通用样式 + CaptionButtons + Growl + ClipboardHelper（Avalonia 12.1.6，net10.0）

## CirclePanel 环形布局

把子元素沿圆周均匀排开，只有布局、没有样式文件。每个子元素按自己的 `DesiredSize` 居中放在圆周点上。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `Radius` | `NaN` | 圆周半径；`NaN` 表示自动取面板宽高较小值的一半 |
| `StartAngle` | `-90` | 第一个子元素的角度，`-90` 是正上方、`0` 是正右方 |
| `IsClockwise` | `True` | `True` 顺时针、`False` 逆时针 |

```xml
<CirclePanel Radius="160" StartAngle="-90" IsClockwise="True" Width="700" Height="420">
  <Border Width="88" Height="88" CornerRadius="8"
          Background="{DynamicResource Wui.Accent}">
    <TextBlock Text="1" FontSize="20" FontWeight="SemiBold"
               Foreground="{DynamicResource Wui.OnAccent}"
               HorizontalAlignment="Center" VerticalAlignment="Center" />
  </Border>
  <!-- 其余子元素照写，按添加顺序沿圆周排开 -->
</CirclePanel>
```

```csharp
var panel = new CirclePanel { Radius = 160, StartAngle = -90, IsClockwise = true };
panel.Children.Add(item);
```

实现要点：

- `MeasureOverride` 先量出最大的子元素；`Radius` 是 `NaN` 时按面板尺寸自动算，
  父容器不给尺寸（比如放在 `StackPanel` 里）时按子元素数量和大小估一个自然半径。
- `ArrangeOverride` 用 `center + (r·cosθ, r·sinθ)` 得到圆周点，再按 `DesiredSize` 反推左上角，
  所以任意大小的子元素都是"中心落在圆周上"。
- 角度用屏幕坐标系：y 轴向下，角度递增就是顺时针；`IsClockwise=false` 时把步长取负。
- `ClipToBounds` 默认 `true`：自动半径时上下两个子元素会有一半落在面板外，直接裁掉，不抛异常。

![环形布局](docs/circlepanel.png)

## HoneycombPanel 蜂窝布局

六边形网格交错排布，只有布局、没有样式文件。方块、圆形或六边形子元素都能放，
排布只取决于单元尺寸和间距。

| 属性 | 默认 | 说明 |
| --- | --- | --- |
| `ItemWidth` | `64` | 单元宽度（≤0 按 1 处理） |
| `ItemHeight` | `72` | 单元高度；行距 = `0.75 × ItemHeight` |
| `HorizontalSpacing` | `0` | 同一行相邻单元的水平间距 |
| `VerticalSpacing` | `0` | 相邻两行额外的垂直间距 |

水平步距 `hPitch = ItemWidth + HorizontalSpacing`；奇数行整体右移 `hPitch / 2`，
正好嵌进上一行的空隙。每行能放的个数按 `(可用宽度 + HorizontalSpacing - 行偏移) / hPitch`
计算，最少放一个，放不下自动换行。

```xml
<HoneycombPanel Width="700" Height="420"
                ItemWidth="150" ItemHeight="220"
                HorizontalSpacing="7" VerticalSpacing="15">
  <Border Width="140" Height="140" CornerRadius="8"
          Background="{DynamicResource Wui.Success}">
    <TextBlock Text="1" FontSize="20" FontWeight="SemiBold"
               Foreground="{DynamicResource Wui.OnAccent}"
               HorizontalAlignment="Center" VerticalAlignment="Center" />
  </Border>
  <!-- 其余子元素照写，放不下会自动换到下一行 -->
</HoneycombPanel>
```

```csharp
var panel = new HoneycombPanel
{
    ItemWidth = 150,
    ItemHeight = 220,
    HorizontalSpacing = 7,
    VerticalSpacing = 15
};

panel.Children.Add(item);
```

实现要点：

- `MeasureOverride` 先按单元大小量一遍子元素，再按可用宽度分行；`BuildLayout` 同时给
  `ArrangeOverride` 复用，测量和排布不会各算一套。
- 单元矩形里再按子元素的 `DesiredSize` 居中：子元素可以比单元小（留白），也可以更大
  （溢出单元，面板的 `DesiredSize` 会把溢出部分算进去）。
- 行距只取单元高度的 75%，是因为六边形的上下两条斜边会叠进相邻行的空隙；
  用方块时行间会多出约 25% 单元高度的空隙，这是这种排布的正常结果。
- 宽度无限时不换行，所有子元素排成一行；宽度再小也至少放一个。

![蜂窝布局](docs/honeycombpanel.png)

## Pagination 分页

交互思路照 HandyControl 的 `Pagination`，外观按 WinUI 3 重画：上一页 / 下一页箭头夹着页码按钮，
页数多时中间自动折叠成「…」，当前页用强调色实心块突出。

| 属性 / 事件 | 类型 | 说明 |
| --- | --- | --- |
| `PageCount` | `int` | 总页数，最小 1 |
| `PageIndex` | `int` | 当前页，**从 1 开始**，默认 `Mode=TwoWay` |
| `IsLoop` | `bool` | 首尾循环；关闭时首/末页对应箭头自动禁用 |
| `PageChanged` | `EventHandler<int>` | 页码变化时触发，参数是新页码 |

```xml
<!-- App.axaml 的 Application.Styles 里加一行 -->
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Pagination.axaml" />

<Pagination PageCount="12"
            PageIndex="{Binding CurrentPage, Mode=TwoWay}"
            PageChanged="OnPageChanged" />
```

```csharp
[ObservableProperty]
public partial int CurrentPage { get; set; } = 1;

private void OnPageChanged(object? sender, int page)
{
    // page 从 1 开始；也可以只靠 TwoWay 绑定，不订阅事件。
    LoadPage(page);
}
```

没有单独的 `ItemsSource`：显示哪些页码完全由 `PageCount` 和 `PageIndex` 算出来，点击、
双向绑定赋值、代码赋值都走同一套夹取逻辑，`PageIndex` 永远不会小于 1 或大于 `PageCount`。

**实现要点**

1. **折叠规则**：始终保留第 1 页和最后一页，当前页前后各 2 页；两段数字之间隔 1 页时直接补上，
   隔得更多才放「…」。例如 12 页、当前第 6 页显示 `1 … 4 5 6 7 8 … 12`。
2. **按钮复用**：同一组页码不重建按钮，只切换当前页的 `current` 类，所以换页时底色是
   `BrushTransition` 过渡过去的；只有页码集合本身变化（跨过折叠区间）才重建。
3. **动画全在样式层**：`Pagination.axaml` 给页码边框配了 120ms 底色过渡，悬停 / 按下 / 当前页
   共用这条过渡；控件代码只负责算页码和切类，不写动画。
4. **边界禁用**：非循环模式下首页禁用「上一页」、末页禁用「下一页」，箭头描边和底色一起退到
   `Wui.TextDisabled`；`IsLoop=True` 时箭头始终可用，首尾会绕回。

![Pagination 分页](docs/pagination.png)

## StepBar 步骤条

三态思路照 HandyControl 的 `StepBar`，外观按 WinUI 3 重画：已完成强调色实心圆 + 对勾，
当前强调色描边 + 强调色序号与标题，未开始灰描边灰字；连接线已完成段为强调色，未完成段为
`Wui.Divider`。

| 属性 | 类型 | 说明 |
| --- | --- | --- |
| `Steps` | `IList<string>` | 步骤标题；传 `ObservableCollection<string>` 会跟随增删重建 |
| `CurrentIndex` | `int` | 当前步骤，**从 0 开始**，默认 `Mode=TwoWay`，越界自动夹取 |

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/StepBar.axaml" />

<StepBar Steps="{Binding StepTitles}"
         CurrentIndex="{Binding CurrentStep, Mode=TwoWay}" />
```

```csharp
public IList<string> StepTitles { get; } =
    new[] { "填写信息", "确认订单", "支付费用", "完成开通" };

[ObservableProperty]
public partial int CurrentStep { get; set; } = 1;
```

**为什么标题放在圆圈下方**：横向步骤条要保证连接线始终穿过所有圆心，圆圈必须共用一条水平轴。
标题放右侧时，每个步骤的宽度由标题长度决定，长标题会把连接线拉得很宽或者把圆圈挤得不均匀；
放下方后，标题只在各自列内换行，圆圈和连接线保持等距，也方便步骤多时等分整行宽度。

**实现要点**

1. **等分列宽**：容器用 `UniformGrid`，每步一列；每步内部再用 `*,28,*` 三列放左线、圆圈、右线，
   相邻步骤的左右线在边界无缝相接。
2. **三种状态用样式类切换**：`StepBarItem` 暴露 `Title` / `Number`，`StepBar` 只负责根据
   `CurrentIndex` 设置 `completed` / `current` / `first` / `last` / `left-done` / `right-done`，
   具体颜色、对勾显隐都在 `StepBar.axaml`。
3. **换步过渡**：圆圈底色、描边、连接线颜色、标题颜色都是 180ms `BrushTransition`，对勾和序号
   是 120ms 透明度过渡；`CurrentIndex` 连续变化时视觉是平顺移过去的。
4. **首尾处理**：第一步不画朝左的半截线，最后一步不画朝右的半截线；进入当前步时，
   它左侧那段连接线已经是强调色，因此「已完成」和「当前」之间不会被灰色线段断开。

![StepBar 步骤条](docs/stepbar.png)

## Dialog 对话框 / MessageBox

遮罩 + 居中卡片的对话框。交互照 HandyControl 的 `Dialog` / `MessageBox`，外观按 WinUI 3 重画：

| 行为 | 说明 |
| --- | --- |
| 打开 | 遮罩淡入 150ms；卡片 `scale 0.96 → 1` 并淡入 180ms |
| 关闭 | 反向播放，动画结束才把控件真正隐藏 |
| 关闭方式 | ESC、点遮罩（`CloseOnMaskClick`，默认 true）、按钮 |
| 键盘 | 打开后焦点落在 Primary 按钮；Enter 触发默认按钮 |
| 结果 | `PrimaryClicked` / `SecondaryClicked` 事件，或 `PrimaryCommand` / `SecondaryCommand` |
| MessageBox | 静态方法，内部把 Dialog 挂到窗口覆盖层，`await` 直接拿 bool |

```xml
<!-- 放在页面最外层 Grid 的最后一个子元素：自带遮罩，铺满父容器 -->
<Grid>
  <StackPanel>…页面内容…</StackPanel>

  <Dialog x:Name="Confirm"
          Title="删除这个文件？"
          PrimaryButtonText="删除"
          SecondaryButtonText="取消"
          IsPrimaryDefault="True"
          IsOpen="{Binding IsConfirmOpen, Mode=TwoWay}">
    <TextBlock Classes="wui-body" Text="删除后无法恢复。" TextWrapping="Wrap" />
  </Dialog>
</Grid>
```

```csharp
Confirm.PrimaryClicked += (_, _) => Result.Text = "确定";
Confirm.SecondaryClicked += (_, _) => Result.Text = "取消";
Confirm.IsOpen = true;

// MessageBox：确认框返回 bool，信息框 / 错误框只提示
var ok = await MessageBox.ShowAsync(owner, "删除文件", "确定要删除吗？", "删除", "取消");
Result.Text = ok ? "确定" : "取消";
await MessageBox.ShowInfoAsync(owner, "操作完成", "设置已保存。");
await MessageBox.ShowErrorAsync(owner, "保存失败", "无法写入目标文件夹，请检查权限。");
```

> 样式单独一份：`<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Dialog.axaml" />`。

![Dialog 对话框](docs/dialog.png)

**实现要点**：遮罩、卡片、按钮都在 `Dialog.axaml` 的模板里；打开 / 关闭只切换 `.open` 类，
150 / 180ms 的淡入与缩放交给样式层的 `Transitions`，`Dialog.cs` 在关闭后等 190ms 再隐藏，
避免"动画没播完就消失"。`MessageBox` 把 Dialog 加到 `OverlayLayer` 并按窗口大小铺满；
样式没加载时会在打开前抛出明确异常，而不是弹出一个没有按钮的空框。
## SearchBar 搜索框

`SearchBar` 是 32px 高的搜索输入框，度量与 `TextBox.wui` 一致：左侧放大镜、右侧清除按钮，
聚焦时背景换成 `LayerStrong`、边框换成强调色并出现底部 2px 强调线（背景/边框/清除按钮都是 120ms 过渡）。

| 成员 | 默认 | 说明 |
| --- | --- | --- |
| `Text` | 空 | 输入内容，默认 `Mode=TwoWay` |
| `PlaceholderText` | 空 | 空内容时的占位提示 |
| `ShowClearButton` | `true` | 有文字时是否显示右侧清除按钮 |
| `SearchCommand` | `null` | 回车时执行，参数是当前文本 |
| `Search` | — | 回车事件，`EventHandler<string>` |
| `TextChanged` | — | 文本变化事件；也可以直接双向绑定 `Text`，不监听它 |

```xml
<!-- 样式单独一份 -->
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/SearchBar.axaml" />

<SearchBar Width="380"
           PlaceholderText="搜索文件、设置或帮助…"
           Text="{Binding Keyword, Mode=TwoWay}"
           SearchCommand="{Binding SearchCommand}" />
```

```csharp
[ObservableProperty]
public partial string Keyword { get; set; } = string.Empty;

// 回车（参数是当前文本）；清除按钮清空后会把焦点还给输入框
bar.Search += (_, text) => ResultText = $"搜索：{text}";

// 不想监听事件时用命令：文本会作为参数传进来
[RelayCommand]
private void Search(string text) => ResultText = $"搜索：{text}";
```

**实现要点**：

- 模板里是一个去掉边框和底色的原生 `TextBox`（`PART_Input`），编辑、选择、输入法都沿用原生实现；
  外框、放大镜、清除按钮和底部强调线由 `SearchBar` 自己画。
- 控件代码只挂两个伪类：`:has-text`（有文字且 `ShowClearButton`）和 `:input-focus`（内部输入框聚焦）。
  清除按钮出现/消失是样式里的 `DoubleTransition` 120ms；聚焦的背景与边框是 `BrushTransition` 120ms。
- 清除按钮点击后清空 `Text` 并调用内部 `Focus()`，焦点不会掉到按钮上；`Escape` 也会清空。
- 点击清除按钮时不要抢焦点：Button 一旦 `LostFocus` 就会把 `IsPressed` 归零，鼠标 `Click` 不会触发。
  所以 `OnPointerPressed` 会跳过落在清除按钮里的这次按下。

![SearchBar 搜索框](docs/searchbar.png)

## Loading 加载

不确定进度的转圈指示器：一段 3/4 圆弧匀速旋转，尺寸 12–48、线宽随尺寸自适应。

| 成员 | 默认 | 说明 |
| --- | --- | --- |
| `Size` | 24 | 直径（px），限制在 12–48 |
| `StrokeThickness` | 自动 | 只读：`Size / 8`，夹在 1.5–4 |
| `Foreground` | `Wui.Accent` | 圆弧颜色 |

```xml
<StyleInclude Source="avares://NptUiKit/Themes/WinUI/Loading.axaml" />

<Loading Size="24" />
<Loading Size="40" Foreground="{DynamicResource Wui.Success}" />
```

```csharp
var loading = new Loading
{
    Size = 32   // 12–48，默认 24；线宽自动 = Size / 8（夹在 1.5–4）
};
```

**实现要点**：

- 旋转只写在 `Themes/WinUI/Loading.axaml`：`Style Selector="Loading:running /template/ Panel#PART_Root"`
  里的 `Style.Animations` 每 1s 把 `RotateTransform.Angle` 从 0 拉到 360，`IterationCount="INFINITE"`；
  控件代码没有 timer，也不手动启动动画。
- 模板挂上可视树时加 `:running` 伪类、摘下时去掉，动画跟着可视树启停；控件或父级不可见时
  Avalonia 会自动暂停样式动画（`PlaybackBehavior.Auto`），不空转。
- 圆弧是一条固定 24 viewBox 的 `StreamGeometry`（从正上方顺时针到正左方的 3/4 圈），
  `Stretch="Uniform"` 缩放到 `Size`，`StrokeLineCap="Round"` 让端点圆润。

![Loading 加载](docs/loading.png)
