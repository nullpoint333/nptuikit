using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Npt.UiKit;

namespace NptUiKit.Demo;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var viewModel = new MainWindowViewModel();
        DataContext = viewModel;

        // 换页时内容轻推一下：header 快一点，卡片稍慢，形成先后层次
        if (Environment.GetEnvironmentVariable("NPT_SCREENSHOT") is null)
        {
            viewModel.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName != nameof(MainWindowViewModel.Page))
                    return;

                Dispatcher.UIThread.Post(async () =>
                {
                    await Motion.SlideFadeInAsync(PageHeader, 6, Motion.Fast);
                    await Motion.SlideFadeInAsync(PreviewCard, 8, Motion.Normal);
                }, DispatcherPriority.Loaded);
            };
        }

        KeyDown += OnWindowKeyDown;
        NavList.AddHandler(InputElement.PointerPressedEvent, OnNavPointerPressed, RoutingStrategies.Tunnel);

        // 截图模式：NPT_SCREENSHOT=路径 [NPT_PAGE=索引] [NPT_THEME=light]
        if (Environment.GetEnvironmentVariable("NPT_THEME") is { Length: > 0 } theme &&
            string.Equals(theme, "light", StringComparison.OrdinalIgnoreCase))
        {
            RequestedThemeVariant = ThemeVariant.Light;
            viewModel.IsDark = false;
        }

        Opened += async (_, _) =>
        {
            var path = Environment.GetEnvironmentVariable("NPT_SCREENSHOT");
            var interactive = string.IsNullOrWhiteSpace(path);

            if (int.TryParse(Environment.GetEnvironmentVariable("NPT_TAB"), out var tab) &&
                tab >= 0 && tab < ContentTabs.Items.Count)
            {
                ContentTabs.SelectedIndex = tab;
            }

            // 按标题选页（跨机器/多次编辑时比数字下标稳）：NPT_PAGE_TITLE="Dialog"
            if (Environment.GetEnvironmentVariable("NPT_PAGE_TITLE") is { Length: > 0 } pageTitle)
            {
                var target = viewModel.Items
                    .Where(item => !item.IsHeader)
                    .FirstOrDefault(item => item.Page!.Title.Contains(pageTitle, StringComparison.OrdinalIgnoreCase));

                if (target is not null)
                    viewModel.Selected = target;
            }

            if (int.TryParse(Environment.GetEnvironmentVariable("NPT_PAGE"), out var index))
            {
                var pages = viewModel.Items.Where(item => !item.IsHeader).ToList();

                if (index >= 0 && index < pages.Count)
                    viewModel.Selected = pages[index];
            }

            if (Environment.GetEnvironmentVariable("NPT_DROPDOWN") is { Length: > 0 })
            {
                var combo = this.GetVisualDescendants()
                    .OfType<Npt.UiKit.Controls.SearchComboBox>()
                    .FirstOrDefault();

                if (combo is not null)
                {
                    combo.IsDropDownOpen = true;
                    await Task.Delay(300);
                }
            }

            // 只给了 NPT_PAGE_TITLE / NPT_PAGE 而不截图时：停在选中页，方便 xdotool 交互后手动截图
            if (interactive)
                return;

            if (Environment.GetEnvironmentVariable("NPT_CENTER") is { Length: > 0 })
            {
                var view = this.GetVisualDescendants().OfType<NptUiKit.Demo.Views.TableViewDemoView>().FirstOrDefault();

                if (view?.DataContext is NptUiKit.Demo.Views.TableViewDemoViewModel vm)
                {
                    vm.CenterHeaders = true;
                    await Task.Delay(300);
                }
            }

            if (Environment.GetEnvironmentVariable("NPT_SIZE") is { Length: > 0 } size &&
                size.Split('x') is [var sw, var sh] &&
                double.TryParse(sw, out var ww) && double.TryParse(sh, out var wh))
            {
                Width = ww;
                Height = wh;
                await Task.Delay(400);
            }

            await Task.Delay(400);

            if (int.TryParse(Environment.GetEnvironmentVariable("NPT_SELECT"), out var selectIndex))
            {
                var selectedCell = this.GetVisualDescendants()
                    .OfType<Npt.UiKit.Table.EditableCell>()
                    .Skip(Math.Max(0, selectIndex - 1))
                    .FirstOrDefault();

                selectedCell?.Select();
                await Task.Delay(300);

            }

            if (int.TryParse(Environment.GetEnvironmentVariable("NPT_EDIT"), out var editIndex))
            {
                var cell = this.GetVisualDescendants()
                    .OfType<Npt.UiKit.Table.EditableCell>()
                    .Skip(Math.Max(0, editIndex - 1))
                    .FirstOrDefault();

                cell?.BeginEdit();
                await Task.Delay(800);
            }

            Save(this, path);
            Close();
        };
    }

    /// <summary>Ctrl+F / Ctrl+K 聚焦搜索，Esc 清空。</summary>
    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key is Key.F or Key.K)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && SearchBox.Text is { Length: > 0 })
        {
            SearchBox.Text = string.Empty;
            e.Handled = true;
        }
    }

    /// <summary>分类标题：点击折叠 / 展开该组，不改变当前页。</summary>
    private void OnNavPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if ((e.Source as Visual)?.FindAncestorOfType<ListBoxItem>()?.DataContext is not NavItem { IsHeader: true } header)
            return;

        // 不能在输入事件里直接改动 ListBox 的 ItemsSource（会打断正在进行的命中测试），
        // 挪到下一个调度周期再折叠。
        if (DataContext is MainWindowViewModel viewModel)
            Dispatcher.UIThread.Post(() => viewModel.ToggleGroup(header), DispatcherPriority.Background);

        e.Handled = true;
    }

    private static void Save(Window window, string path)
    {
        var width = (int)Math.Round(window.Bounds.Width);
        var height = (int)Math.Round(window.Bounds.Height);

        if (width < 2 || height < 2)
            return;

        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        bitmap.Render(window);
        bitmap.Save(path, PngBitmapEncoderOptions.Default);
    }
}
