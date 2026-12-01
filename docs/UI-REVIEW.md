# Npt.UiKit UI 审阅报告

> 日期：2026-11-29 · 范围：demo 全部 45 个页面 × 深/浅两套主题（90 张截图），外加 xdotool 实机交互复核
> 方式：4 个审阅员分区逐张看图 + 像素取样 + 源码对行；TableView、Menu、Dialog、Tab、Carousel 另做真实点击验证

## 总体结论

度量层已经对齐 WinUI 3：控件高 32、圆角 4/8、字号 12/14/18/28、间距按 4px 网格、语义色板与官方资源一一对应。
问题不在"数字"，集中在四类系统性缺陷：

1. **状态层不全**：禁用/焦点覆盖缺失，或样式顺序导致覆盖反转（如 LoadingButton 的转圈被 `:disabled` 盖成灰色）
2. **语义用错**：强描边用成 Secondary（复选框边框几乎不可见）、`OnAccent` 被当成形状色（单选框中间一个黑洞）
3. **禁用实现不统一**：有的整控件 `Opacity 0.4`（勾直接消失），有的根本没有禁用样式
4. **浅色主题**：纯白卡片吃掉半透明填充与描边，12px 说明文字对比度只有 3.3:1

## 一、可用性

| 问题 | 影响 | 状态 |
| --- | --- | --- |
| InfoBar 在浅色下**整条不显示**（`.open` 依赖 Loaded 延时回调） | 真 bug，内容完全不可见 | 已修 |
| Tag 关闭按钮热区仅 14×14 | 几乎点不中 | 已修（24，图标仍 8px） |
| InfoBar 关闭 28×28、Carousel 指示点 18×18 | 低于 32/24 目标 | 已修（32 / 24） |
| Carousel 箭头只在 hover 出现 | 触屏没有入口 | 已修（常态 0.45） |
| Dialog 演示遮罩只盖 720×320 的演示框 | 侧栏仍可输入，模态不成立 | 已修（host 铺满） |
| 禁用态整控件降透明 | 勾/点对比跌到 1.4:1，读不出 | 已修（按部件降级） |
| 复选框/单选框边框 1.45:1 | 看不出边界 | 已修（Stronger 描边） |
| 浅色 12px 提示文字 3.3:1 | 全站说明文字发灰 | 已修（TextSecondary） |
| 键盘焦点框缺失（Radio/Toggle/Tab） | 键盘用户看不到焦点 | 已修 |
| 进度条无标签、居中偏左 40px | 读不出每条含义 | 已修 |
| ListBox 焦点框撑动内容 | 焦点时文字位移 2px | 已修（负外边距，画在行外沿） |
| 数字输入框步进按钮横排 | 与 WinUI NumberBox 竖向步进器不符 | 已修（右手 32px 列内上下叠放，实测 3→6） |
| 减弱动画未支持（Loading/Shimmer/Confetti 无限动画） | 系统"减少动态效果"无效 | 待修 |

## 二、美观性

- **语义色被当装饰**：CirclePanel / Honeycomb / Waterfall / Carousel 曾用 Success/Caution/Danger 铺大面积色块。已改为中性 layer + 强调色；语义色只留给状态点/徽标。
- **层级倒置**：StepBar 的"已完成"是实心强调圆、"当前"只有描边 → 视觉重心落在已完成上。已改为：当前实心强调+反色序号，已完成浅强调底+强调勾。
- **套娃卡片**：Card 页外层 PreviewCard 已是卡片，演示又套一层 → 已改内层 LayerAlt。
- **Expander 头部深色近黑**：与内容区层级相反。已改用 Wui.Layer + hover ItemHover。
- **TabControl / SlidingTab 两页几乎同图**：信息架构重复，建议合并或改名。**待修**
- **HoneycombPanel 行距 40 / 列距 17**：看起来是两排错位方块而非蜂窝。**待修**

## 三、WinUI 3 相性

- 对齐与尺寸：32px 控件、4/8 圆角、4px 网格 → 基本到位
- 字号阶梯：Empty 说明原 12/11、Tag 12、表头 12 → 已按阶梯修正（14/12）
- 状态四态：hover / pressed / disabled / focus 现在 ToggleButton、CheckBox、RadioButton、TabItem 齐了；NumericUpDown、Slider、SearchBar 仍缺 disabled/focus 演示
- 颜色令牌：新增 `Wui.ControlBorderStronger`（#72000000 / #8BFFFFFF）；卡片背景从纯白改 `Wui.Card`，恢复"控件的半透明填充叠卡片"这一层级关系
- 弹出层：菜单/对话框圆角 8 + 阴影已成立；ToolTip 无阴影（Avalonia 的 ToolTip 没有 BoxShadow 属性，需改模板）**待修**

## 四、TableView 专项

**结论：功能成立，但"设计"有真问题，主要在三处。**

### 1. 没有横向滚动兜底（结构性）

`TableViewChrome.Apply()` 里主动禁用横向滚动：

```csharp
// 不能横向滚动时表头和数据会错开
ScrollViewer.SetHorizontalScrollBarVisibility(table, ScrollBarVisibility.Disabled);
```

后果：窗口一窄，星号列被压到接近 0，其他固定列一根不让。实测 900px 宽时只读连接表的「目标」列（IP 地址）被截成 `12…`，而这是这张表最需要看的信息。

**建议**：改回横向滚动，并把表头放进同一个可视区域（监听行 ScrollViewer 的 Offset，给表头加 `TranslateTransform`）；同时星号列设 32px 下限，最后一列加"适应宽度"命令。

### 2. 表头与数据在缩放后错位

表头宽度是缓存的，只在启动和"我们自己拖列宽"后同步，窗口缩放不再对齐。已在 `SizeChanged` 补一次 `AlignHeaders`，但这是缓解，根因仍是第 1 条：列被压缩而不是滚动。

### 3. 视觉细节（已修 / 待修）

| 项 | 状态 |
| --- | --- |
| 深色表头近黑块（`Background=Transparent` 没打到真实列头容器） | 已修（覆盖 `TableViewColumnHeader`） |
| 排序箭头 9px，首屏无"可排序"提示 | 已修（12px + 预留槽位）；hover 提示待加 |
| 最小列宽 10px，能把表头压没 | 已修（32px） |
| 数字列 10px 左对齐 | 已修（新增 `CellTextAlignment`，12px 右对齐） |
| 名称列 `*` 吃掉 402px，内容只有 ~150px | 已修（demo 改 260，备注吃星号） |
| `Height=260` 而 5 行只有 204px，底部空带 | 已修（`MinHeight`） |
| 表头有列分隔线、数据行没有 | 数据行已加 1px Divider 行线；表头竖线仍来自 Fluent 列头模板，**部分待修** |
| 编辑态只有文字选区，没有单元格焦点环 | 已修（聚焦时强调色内描边） |
| 最后一列拖宽无右邻补偿、无上限 | **待修** |

### 4. 设计取舍建议

- 这是"轻量只读/半编辑表格"，不是 DataGrid：不支持虚拟化、分组、多选、列重排。README 应明确边界，避免用户拿它当 DataGrid 用
- 列宽策略建议从"星号列吃满"改成"星号列有上下限 + 溢出横向滚动"，这是 Windows 生态里 Excel/DataGrid 的默认预期
- 表头与数据应该共用一套网格：现在靠 `AlignHeaders` 事后同步，属于补丁；理想做法是表头与行放在同一个 `Grid` 的同一列定义里

## 五、已修复清单

| 提交 | 内容 |
| --- | --- |
| `6e2824a` | ToggleButton 禁用态、LoadingButton 转圈颜色、RadioButton 选中形、Stronger 描边、禁用不降透明、focus-visible、链接按钮 hover、卡片底色、TextBox 左对齐 |
| `ae67a20` | InfoBar 挂载即显示（真 bug）、Tag/InfoBar 热区、Empty 字号、Carousel 箭头与点、hint 对比度、Tab pressed、进度条/卡片/面包屑/菜单/对话框演示 |
| `efb61e8` | Rate 半星 P0、TableView 表头/排序/最小列宽/数字列对齐/demo 列宽、StepBar 层级、ColorPicker 左对齐与 alpha、demo 固定 zh-CN |
| `77058f0` | NumericUpDown 竖向步进器、ListBox 焦点不撑布局、Expander 头部令牌化、TableView 行分隔与编辑焦点环、布局/轮播页改中性色板 |

构建 0 警告 0 错误，13 个 headless 测试全绿，docs 截图重新生成（93 张）。

## 六、未修待办（按优先级）

1. TableView 横向滚动 + 表头跟随（结构性，唯一大改）
2. TableView 末列拖宽上限、表头竖线与数据行一致性
3. TabControl / SlidingTab 两页内容重复，建议合并
4. 减弱动画支持（`IsActive` + 系统设置）
5. ComboBox/AutoCompleteBox 弹层表面与键盘聚焦填充（要换模板）

已完成补充：TableView 空数据占位（`TableLayout.EmptyText`）、ListBox/TreeView 失焦弱化选中；基线样式四族（输入/按钮/列表/范围）已接入，每页状态矩阵改造完成（约 36 → 100 个变体），
TabControl 多行页签指示条错位、StepBar 全部完成态、TreeView 禁用态逐层相乘、禁用 Expander 标题栏近黑、
SearchBar 焦点伪类、NumericUpDown 步进按钮可见性、Rate/ColorPicker 禁用态、CheckBox 三态与首行对齐均已修复。
