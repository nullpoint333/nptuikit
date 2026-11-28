using System.Collections;
using Avalonia;
using Avalonia.Controls;

namespace Npt.UiKit;

/// <summary>
/// Growl 浮窗宿主。放进页面最外层 Grid 的最后一个子元素即可：默认右上角、不参与布局。
/// </summary>
public partial class GrowlHost : UserControl
{
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<GrowlHost, IEnumerable?>(nameof(ItemsSource));

    public GrowlHost()
    {
        InitializeComponent();

        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right;
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        Margin = new Thickness(0, 56, 18, 0);
        Width = 420;
        Focusable = false;
    }

    /// <summary>要显示的提示集合，一般绑定到 <see cref="GrowlService.Items"/>。</summary>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }
}
