using System;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Npt.UiKit.Table;
using Xunit;

namespace Npt.UiKit.Tests;

public class ColumnWidthTests
{
    private static TableView Build(params GridLength[] widths)
    {
        var table = new TableView();
        foreach (var width in widths)
            table.Columns.Add(new TableViewColumn { Header = "列", Width = width });
        return table;
    }

    [AvaloniaFact]
    public void Capture_像素与星号都能序列化()
    {
        var table = Build(new GridLength(180), new GridLength(1, GridUnitType.Star), new GridLength(2, GridUnitType.Star));

        Assert.Equal("180,*,2*", table.CaptureColumnWidths());
    }

    [AvaloniaFact]
    public void Restore_往返一致()
    {
        var source = Build(new GridLength(180), new GridLength(1, GridUnitType.Star), new GridLength(120));
        var spec = source.CaptureColumnWidths();

        var target = Build(new GridLength(50), new GridLength(50), new GridLength(50));
        target.RestoreColumnWidths(spec);

        Assert.Equal(spec, target.CaptureColumnWidths());
    }

    [AvaloniaFact]
    public void Restore_空值与坏值不抛异常()
    {
        var table = Build(new GridLength(120), new GridLength(80));

        table.RestoreColumnWidths(null);
        table.RestoreColumnWidths("");
        table.RestoreColumnWidths("abc,120");

        Assert.Equal(120, table.Columns[0].Width.Value);
        Assert.Equal(120, table.Columns[1].Width.Value);
    }

    [AvaloniaFact]
    public void Restore_列数不一致时只恢复能对上的()
    {
        var table = Build(new GridLength(100), new GridLength(100));

        table.RestoreColumnWidths("200,300,400");

        Assert.Equal(200, table.Columns[0].Width.Value);
        Assert.Equal(300, table.Columns[1].Width.Value);
    }
}
