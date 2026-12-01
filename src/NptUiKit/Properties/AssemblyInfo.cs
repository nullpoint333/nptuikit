using Avalonia.Metadata;

// 把 kit 的命名空间挂到 Avalonia 默认 XAML 命名空间上，
// 这样 XAML 里可以直接写 <TableColumn ... />、<Rate ... />，不用 kit: 前缀。
[assembly: XmlnsDefinition("https://github.com/avaloniaui", "Npt.UiKit")]
[assembly: XmlnsDefinition("https://github.com/avaloniaui", "Npt.UiKit.Table")]
[assembly: XmlnsDefinition("https://github.com/avaloniaui", "Npt.UiKit.Controls")]
