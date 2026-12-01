using System.Collections;
using Avalonia;
using Avalonia.Controls;

namespace Npt.UiKit;

/// <summary>
/// Message 全局消息提示的宿主（参考 Element UI 的 Message：顶部居中、自动消失、可堆叠）。
/// 放进页面最外层 Grid 的最后一个子元素即可：不参与布局，只会盖在页面顶部中央。
///
/// 配套 <see cref="MessageService"/> 使用：把 <see cref="MessageService.Items"/> 绑定到
/// <see cref="ItemsSource"/>，业务代码调用 service 的 Show/Success/Warning/Error 方法。
/// </summary>
public partial class MessageHost : UserControl
{
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<MessageHost, IEnumerable?>(nameof(ItemsSource));

    public MessageHost()
    {
        InitializeComponent();

        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top;
        Margin = new Thickness(0, 18, 0, 0);
        MaxWidth = 560;
        Focusable = false;
    }

    /// <summary>要显示的消息集合，一般绑定到 <see cref="MessageService.Items"/>。</summary>
    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }
}
