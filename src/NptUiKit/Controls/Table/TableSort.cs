using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace Npt.UiKit.Table;

/// <summary>
/// 给 Avalonia 内置 <see cref="TableView"/> 加点击排序：列头按钮的 Tag 存属性名，
/// 点击后对 ItemsSource 做内存排序并重新赋值，同时更新 ▲▼ 指示。
/// </summary>
public static class TableSort
{
    private sealed class SortState
    {
        public string? Property;
        public bool Descending;
    }

    private static readonly ConditionalWeakTable<TableView, SortState> States = new();

    internal static Control CreateHeader(string header, string property)
    {
        var text = new TextBlock
        {
            Text = header,
            VerticalAlignment = VerticalAlignment.Center,
            Classes = { "table-header-text" }
        };

        var glyph = new TextBlock
        {
            IsVisible = false,
            VerticalAlignment = VerticalAlignment.Center,
            Classes = { "table-sort-glyph" }
        };

        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        panel.Children.Add(text);
        panel.Children.Add(glyph);

        var button = new Button { Content = panel, Tag = property };
        button.Classes.Add("table-header-cell");
        button.Click += (_, _) =>
        {
            if (button.FindAncestorOfType<TableView>() is { } table)
                SortBy(table, property);
        };

        return button;
    }

    private static void SortBy(TableView table, string property)
    {
        var state = States.GetOrCreateValue(table);

        if (string.Equals(state.Property, property, StringComparison.Ordinal))
            state.Descending = !state.Descending;
        else
        {
            state.Property = property;
            state.Descending = false;
        }

        if (table.ItemsSource is not { } source)
            return;

        var items = source.Cast<object>().ToList();
        items.Sort((a, b) => Compare(a, b, property));

        if (state.Descending)
            items.Reverse();

        table.ItemsSource = items;
        UpdateGlyphs(table, state);
    }

    private static void UpdateGlyphs(TableView table, SortState state)
    {
        foreach (var column in table.Columns)
        {
            if (column.Header is not Button { Content: StackPanel panel } button || button.Tag is not string property)
                continue;

            var glyph = panel.Children.OfType<TextBlock>()
                .FirstOrDefault(block => block.Classes.Contains("table-sort-glyph"));

            if (glyph is null)
                continue;

            var active = string.Equals(property, state.Property, StringComparison.Ordinal);
            glyph.Text = active ? (state.Descending ? "▼" : "▲") : string.Empty;
            glyph.IsVisible = active;
        }
    }

    private static int Compare(object a, object b, string property)
    {
        var left = GetValue(a, property);
        var right = GetValue(b, property);

        if (ReferenceEquals(left, right))
            return 0;

        if (left is null)
            return 1;

        if (right is null)
            return -1;

        if (left is IComparable comparable)
            return comparable.CompareTo(right);

        return string.Compare(left.ToString(), right.ToString(), StringComparison.CurrentCulture);
    }

    private static object? GetValue(object item, string property)
    {
        try
        {
            return item.GetType().GetProperty(property, BindingFlags.Public | BindingFlags.Instance)?.GetValue(item);
        }
        catch
        {
            return null;
        }
    }
}
