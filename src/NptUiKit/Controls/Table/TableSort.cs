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
        => new TableHeaderButton(header, property);

    /// <summary>点击列头时调用：按属性名排序并切换升降序。</summary>
    public static void SortBy(TableView table, string property)
        => Sort(table, property, descending: !IsDescending(table, property));

    private static bool IsDescending(TableView table, string property)
    {
        var state = States.GetOrCreateValue(table);
        return string.Equals(state.Property, property, StringComparison.Ordinal) && state.Descending;
    }

    /// <summary>指定升/降序排序（右键菜单用）。</summary>
    public static void Sort(TableView table, string property, bool descending)
    {
        if (string.IsNullOrEmpty(property))
            return;

        var state = States.GetOrCreateValue(table);
        state.Property = property;
        state.Descending = descending;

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
            if (column.Header is not TableHeaderButton button)
                continue;

            var active = string.Equals(button.PropertyName, state.Property, StringComparison.Ordinal);
            button.SetGlyph(active ? (state.Descending ? "▼" : "▲") : null);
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
