using System.Collections;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Npt.UiKit.Controls;

/// <summary>
/// 可搜索下拉框：带下拉箭头，点箭头弹出全部选项，输入文字即筛选。
///
///   &lt;SearchComboBox ItemsSource="{Binding Options}" Text="{Binding Selected}" /&gt;
/// </summary>
public class SearchComboBox : Border
{
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty =
        AvaloniaProperty.Register<SearchComboBox, IEnumerable?>(nameof(ItemsSource));

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<SearchComboBox, string?>(
            nameof(Text),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<object?> SelectedItemProperty =
        AvaloniaProperty.Register<SearchComboBox, object?>(
            nameof(SelectedItem),
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        AvaloniaProperty.Register<SearchComboBox, string?>(nameof(PlaceholderText));

    public static readonly StyledProperty<string?> DisplayMemberPathProperty =
        AvaloniaProperty.Register<SearchComboBox, string?>(nameof(DisplayMemberPath));

    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<SearchComboBox, bool>(nameof(IsDropDownOpen));

    private readonly TextBox _editor = new();
    private readonly Button _toggle = new();
    private readonly ListBox _list = new();
    private readonly Popup _popup = new();
    private readonly List<object> _all = [];
    private readonly List<object> _view = [];
    private bool _syncingText;

    public SearchComboBox()
    {
        Classes.Add("searchCombo");

        _editor.Classes.Add("searchComboEditor");
        _editor.KeyDown += OnEditorKeyDown;
        _editor.TextChanged += (_, _) =>
        {
            if (_syncingText)
                return;

            SetCurrentValue(TextProperty, _editor.Text);
            ApplyFilter(_editor.Text);

            if (_editor.IsFocused)
                SetCurrentValue(IsDropDownOpenProperty, true);
        };

        _toggle.Classes.Add("searchComboToggle");
        _toggle.Focusable = false;
        _toggle.Click += (_, _) => ToggleDropDown();
        _toggle.Content = new Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse("M0,0 L4,4 L8,0"),
            StrokeThickness = 1.4,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
            Width = 8,
            Height = 4,
            Stretch = Stretch.Uniform
        };

        _list.Classes.Add("searchComboList");
        _list.SelectionChanged += (_, _) =>
        {
            if (_list.SelectedItem is { } item)
                Commit(item);
        };

        var popupBorder = new Border { Classes = { "searchComboPopup" }, Child = _list };
        _popup.Child = popupBorder;
        _popup.Placement = PlacementMode.BottomEdgeAlignedLeft;
        _popup.PlacementTarget = this;
        _popup.IsLightDismissEnabled = true;
        _popup.Closed += (_, _) => SetCurrentValue(IsDropDownOpenProperty, false);

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        grid.Children.Add(_editor);
        Grid.SetColumn(_toggle, 1);
        grid.Children.Add(_toggle);

        Child = grid;

        _editor.PlaceholderText = PlaceholderText;
        UpdateEditorFromText();
    }

    public IEnumerable? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>选项对象的显示属性名（不设则用 ToString）。</summary>
    public string? DisplayMemberPath
    {
        get => GetValue(DisplayMemberPathProperty);
        set => SetValue(DisplayMemberPathProperty, value);
    }

    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ItemsSourceProperty)
            ReloadItems();
        else if (change.Property == TextProperty)
            UpdateEditorFromText();
        else if (change.Property == PlaceholderTextProperty)
            _editor.PlaceholderText = PlaceholderText;
        else if (change.Property == IsDropDownOpenProperty)
        {
            if (IsDropDownOpen)
                OpenDropDown();
            else
                _popup.IsOpen = false;
        }
    }

    // ---------------------------------------------------------------- 数据

    private void ReloadItems()
    {
        _all.Clear();

        if (ItemsSource is { } source)
        {
            foreach (var item in source)
            {
                if (item is not null)
                    _all.Add(item);
            }
        }

        ApplyFilter(Text);
    }

    private void ApplyFilter(string? filter)
    {
        _view.Clear();

        foreach (var item in _all)
        {
            if (string.IsNullOrEmpty(filter) || DisplayOf(item).Contains(filter, StringComparison.CurrentCultureIgnoreCase))
                _view.Add(item);
        }

        _list.ItemsSource = _view;
    }

    private string DisplayOf(object item)
    {
        if (DisplayMemberPath is { Length: > 0 } path)
        {
            try
            {
                return item.GetType().GetProperty(path, BindingFlags.Public | BindingFlags.Instance)?.GetValue(item)?.ToString()
                       ?? item.ToString() ?? string.Empty;
            }
            catch
            {
                return item.ToString() ?? string.Empty;
            }
        }

        return item.ToString() ?? string.Empty;
    }

    // ---------------------------------------------------------------- 交互

    private void ToggleDropDown()
    {
        if (IsDropDownOpen)
        {
            SetCurrentValue(IsDropDownOpenProperty, false);
            return;
        }

        ApplyFilter(string.Empty);
        _editor.Focus();
        SetCurrentValue(IsDropDownOpenProperty, true);
    }

    private void OpenDropDown()
    {
        if (_popup.IsOpen)
            return;

        _popup.IsOpen = true;

        if (_list.SelectedItem is null && _view.Count > 0)
            _list.SelectedIndex = 0;
    }

    private void Commit(object item)
    {
        SetCurrentValue(SelectedItemProperty, item);

        _syncingText = true;
        SetCurrentValue(TextProperty, DisplayOf(item));
        _syncingText = false;

        SetCurrentValue(IsDropDownOpenProperty, false);
        _editor.CaretIndex = _editor.Text?.Length ?? 0;
    }

    private void UpdateEditorFromText()
    {
        if (_syncingText)
            return;

        if (string.Equals(_editor.Text, Text ?? string.Empty, StringComparison.Ordinal))
            return;

        _syncingText = true;
        _editor.Text = Text ?? string.Empty;
        _syncingText = false;

        if (_editor.IsFocused)
        {
            ApplyFilter(Text);
            SetCurrentValue(IsDropDownOpenProperty, true);
        }
    }

    private void OnEditorKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Down:
                MoveSelection(1);
                e.Handled = true;
                break;
            case Key.Up:
                MoveSelection(-1);
                e.Handled = true;
                break;
            case Key.Enter:
                if (_list.SelectedItem is { } item)
                    Commit(item);
                else if (_view.Count > 0)
                    Commit(_view[0]);

                e.Handled = true;
                break;
            case Key.Escape:
                SetCurrentValue(IsDropDownOpenProperty, false);
                e.Handled = true;
                break;
        }
    }

    private void MoveSelection(int delta)
    {
        if (!IsDropDownOpen)
        {
            OpenDropDown();
            return;
        }

        if (_view.Count == 0)
            return;

        var index = Math.Clamp(_list.SelectedIndex + delta, 0, _view.Count - 1);
        _list.SelectedIndex = index;
        _list.ScrollIntoView(_view[index]);
    }
}
