using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace NptUiKit.Demo;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var viewModel = new MainWindowViewModel();
        DataContext = viewModel;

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

            if (string.IsNullOrWhiteSpace(path))
                return;

            if (int.TryParse(Environment.GetEnvironmentVariable("NPT_TAB"), out var tab) &&
                tab >= 0 && tab < ContentTabs.Items.Count)
            {
                ContentTabs.SelectedIndex = tab;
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
                await Task.Delay(250);
            }

            Save(this, path);
            Close();
        };
    }

    private static void Save(Window window, string path)
    {
        var width = (int)Math.Round(window.Bounds.Width);
        var height = (int)Math.Round(window.Bounds.Height);

        if (width < 2 || height < 2)
            return;

        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height), new Vector(96, 96));
        bitmap.Render(window);
        bitmap.Save(path);
    }
}
