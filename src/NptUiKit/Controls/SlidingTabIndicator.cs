using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace Npt.UiKit;

/// <summary>
/// 页签标题层里的滑动指示条宿主。
///
/// <para>
/// 它不画任何东西，只负责量出当前选中 TabItem 在标题层里的位置/宽度，
/// 再把结果写到子元素（3px 的 Border）的 <c>Margin</c> / <c>Width</c> 上；
/// 真正的滑动由样式里的 <c>ThicknessTransition</c> + <c>DoubleTransition</c> 完成。
/// 这样指示条只有一条，切换页签时从旧位置滑到新位置，而不是每个页签各自伸缩。
/// </para>
///
/// <para>
/// 放在 <c>TabControl.wui</c> 的模板里，因此普通 <c>TabControl Classes="wui"</c>
/// 不需要改用法就能获得滑动下划线；窗口尺寸、字体变化引起重新布局时也会跟着重新测量。
/// </para>
/// </summary>
public class SlidingTabIndicator : Panel
{
    private TabControl? _tabs;
    private Border? _indicator;
    private bool _placed;
    private bool _updating;
    private double _lastX;
    private double _lastWidth;

    public SlidingTabIndicator()
    {
        // 只是装饰层：不参与命中测试，避免挡住页签点击
        IsHitTestVisible = false;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        _indicator = Children.Count > 0 ? Children[0] as Border : null;
        _tabs = this.FindAncestorOfType<TabControl>();

        if (_tabs is not null)
        {
            _tabs.SelectionChanged += OnSelectionChanged;
            _tabs.LayoutUpdated += OnLayoutUpdated;
        }

        UpdateIndicator();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_tabs is not null)
        {
            _tabs.SelectionChanged -= OnSelectionChanged;
            _tabs.LayoutUpdated -= OnLayoutUpdated;
            _tabs = null;
        }

        base.OnDetachedFromVisualTree(e);
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e) => UpdateIndicator();

    private void OnLayoutUpdated(object? sender, EventArgs e) => UpdateIndicator();

    private void UpdateIndicator()
    {
        // 设置 Margin/Width 会立刻触发 LayoutUpdated，重入会让同一帧反复排队；
        // 用 _updating 挡住，外层那次把值写完就够了。
        if (_updating)
            return;

        _updating = true;

        try
        {
            UpdateIndicatorCore();
        }
        finally
        {
            _updating = false;
        }
    }

    private void UpdateIndicatorCore()
    {
        if (_indicator is null || _tabs is null)
            return;

        if (_tabs.SelectedIndex < 0 ||
            _tabs.ContainerFromIndex(_tabs.SelectedIndex) is not TabItem tab)
        {
            _indicator.Opacity = 0;
            return;
        }

        // 还没完成布局：等 LayoutUpdated 再来一次
        if (tab.Bounds.Width <= 0)
            return;

        var origin = tab.TranslatePoint(default, this);

        if (origin is null)
            return;

        var x = origin.Value.X;
        var width = tab.Bounds.Width;

        // 页签可能折成多行：Y 也要跟着走，否则指示条永远贴在最后一行底部
        var indicatorHeight = _indicator.Bounds.Height > 0 ? _indicator.Bounds.Height : 3;
        var y = origin.Value.Y + tab.Bounds.Height - indicatorHeight;

        // 第一次定位直接跳到选中页签，避免启动时从左边“飞”过来
        if (!_placed)
        {
            var transitions = _indicator.Transitions;
            _indicator.Transitions = null;
            Apply(x, y, width);
            _indicator.Transitions = transitions;
            _placed = true;
            return;
        }

        if (Math.Abs(x - _lastX) < 0.1 && Math.Abs(width - _lastWidth) < 0.1)
            return;

        Apply(x, y, width);
    }

    private void Apply(double x, double y, double width)
    {
        if (_indicator is null)
            return;

        // 先记账再写属性：属性变化可能同步触发下一次 LayoutUpdated，
        // 提前更新可以避免它在重入时又判断成“位置变了”。
        _lastX = x;
        _lastWidth = width;
        _indicator.Margin = new Thickness(x, y, 0, 0);
        _indicator.Width = width;
        _indicator.Opacity = 1;
    }
}
