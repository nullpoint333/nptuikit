using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Npt.UiKit.Table;
using static NptUiKit.Demo.DemoPages;

namespace NptUiKit.Demo.Views;

/// <summary>TableView 演示页：XAML 声明列（表头）+ ViewModel 提供 Rows。</summary>
public partial class TableViewDemoView : UserControl
{
    private readonly TableViewDemoViewModel _viewModel = new();

    public TableViewDemoView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = _viewModel;
        _viewModel.PropertyChanged += (_, _) => ApplyViewModel();
    }

    protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ApplyViewModel();
    }

    /// <summary>演示用：把列宽快照存在静态字段里，切页回来还在。</summary>
    private static string? _savedWidths;

    private void OnCaptureWidths(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.FindControl<TableView>("Table") is not { } table)
            return;

        _savedWidths = table.CaptureColumnWidths();
        SetWidthInfo($"已记住列宽：{_savedWidths}");
    }

    private void OnRestoreWidths(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.FindControl<TableView>("Table") is not { } table)
            return;

        if (_savedWidths is null)
        {
            SetWidthInfo("还没有保存过列宽");
            return;
        }

        table.RestoreColumnWidths(_savedWidths);
        SetWidthInfo($"已恢复列宽：{_savedWidths}");
    }

    private void SetWidthInfo(string text)
    {
        if (this.FindControl<TextBlock>("WidthInfo") is { } info)
            info.Text = text;
    }

    private void CopyNote(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.FindControl<TableView>("Table")?.SelectedItem is EditableRow row)
            _ = Npt.UiKit.ClipboardHelper.CopyTextAsync(this, row.Note);
    }

    private void ClearNote(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.FindControl<TableView>("Table")?.SelectedItem is EditableRow row)
            row.Note = string.Empty;
    }

    private void ApplyViewModel()
    {
        if (this.FindControl<TableView>("Table") is not { } table)
            return;

        TableViewEdit.SetIsEnabled(table, _viewModel.IsEditable);
        TableColumns.SetHeaderAlignment(
            table,
            _viewModel.CenterHeaders ? HorizontalAlignment.Center : HorizontalAlignment.Left);

        if (table.Columns.Count > 3)
            table.Columns[3].IsVisible = !_viewModel.HideNote;
    }
}

/// <summary>演示页的 ViewModel：只负责数据（Rows）和三个开关的状态。</summary>
public partial class TableViewDemoViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
{
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
    public partial List<EditableRow> Rows { get; set; } =
    [
        new() { Name = "报表_2026_01.xlsx", Kind = "表格", Size = "128 KB", Note = "直接点进来输入" },
        new() { Name = "日志_2026-11-28.txt", Kind = "文本", Size = "2.4 MB", Note = "点表头排序" },
        new() { Name = "备份.zip", Kind = "压缩包", Size = "1.8 GB", Note = "拖动分隔条" },
        new() { Name = "配置.json", Kind = "文本", Size = "6 KB", Note = "Enter 规整文本" },
        new() { Name = "截图.png", Kind = "图片", Size = "340 KB", Note = "Esc 撤销修改" }
    ];

    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
    public partial bool IsEditable { get; set; } = true;

    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
    public partial bool CenterHeaders { get; set; }

    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
    public partial bool HideNote { get; set; }

    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void SortByName()
        => Rows = [.. Rows.OrderBy(row => row.Name, StringComparer.CurrentCultureIgnoreCase)];

    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void ClearAllNotes()
    {
        foreach (var row in Rows)
            row.Note = string.Empty;
    }
}
