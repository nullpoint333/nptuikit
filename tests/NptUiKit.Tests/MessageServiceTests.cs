using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Npt.UiKit;
using Xunit;

namespace Npt.UiKit.Tests;

public class MessageServiceTests
{
    [AvaloniaFact]
    public void Show_添加消息并返回实例()
    {
        var service = new MessageService();

        var item = service.Show("这是一条消息提示");

        Assert.NotNull(item);
        Assert.Single(service.Items);
        Assert.Equal("这是一条消息提示", service.Items[0].Text);
        Assert.Equal(GrowlKind.Info, service.Items[0].Kind);
        Assert.True(service.Items[0].DismissCommand is not null);
    }

    [AvaloniaFact]
    public void 四种类型设置对应类型和字形()
    {
        var service = new MessageService();

        var info = service.Info("信息");
        var success = service.Success("成功");
        var warning = service.Warning("警告");
        var error = service.Error("错误");

        Assert.Equal(GrowlKind.Info, info!.Kind);
        Assert.Equal(GrowlKind.Success, success!.Kind);
        Assert.Equal(GrowlKind.Warning, warning!.Kind);
        Assert.Equal(GrowlKind.Error, error!.Kind);

        Assert.Equal("i", info.Glyph);
        Assert.Equal("✓", success.Glyph);
        Assert.Equal("!", warning.Glyph);
        Assert.Equal("✕", error.Glyph);
    }

    [AvaloniaFact]
    public void 选项映射_showClose_center_duration()
    {
        var service = new MessageService();

        var item = service.Show(new MessageOptions
        {
            Message = "可关闭并居中",
            Type = GrowlKind.Success,
            ShowClose = true,
            Center = true,
            Duration = 0
        });

        Assert.NotNull(item);
        Assert.True(item!.ShowClose);
        Assert.True(item.Center);
        Assert.Equal(0, item.Duration);
        Assert.True(item.IsSuccess);
    }

    [AvaloniaFact]
    public void Close_移除消息并触发回调()
    {
        var service = new MessageService();
        var closed = 0;
        var item = service.Show(new MessageOptions { Message = "关闭我", Duration = 0, OnClose = _ => closed++ });

        service.Close(item!);

        Assert.Empty(service.Items);
        Assert.Equal(1, closed);
    }

    [AvaloniaFact]
    public void CloseAll_清空全部并逐个回调()
    {
        var service = new MessageService();
        var closed = 0;

        service.Show(new MessageOptions { Message = "a", Duration = 0, OnClose = _ => closed++ });
        service.Show(new MessageOptions { Message = "b", Duration = 0, OnClose = _ => closed++ });
        service.Show(new MessageOptions { Message = "c", Duration = 0, OnClose = _ => closed++ });

        service.CloseAll();

        Assert.Empty(service.Items);
        Assert.Equal(3, closed);
    }

    [AvaloniaFact]
    public void MaxItems_超出时移除最旧的一条()
    {
        var service = new MessageService { MaxItems = 2 };
        var closed = 0;

        service.Show(new MessageOptions { Message = "最旧", Duration = 0, OnClose = _ => closed++ });
        service.Show(new MessageOptions { Message = "中间", Duration = 0 });
        service.Show(new MessageOptions { Message = "最新", Duration = 0 });

        Assert.Equal(2, service.Items.Count);
        Assert.Equal("中间", service.Items[0].Text);
        Assert.Equal("最新", service.Items[1].Text);
        Assert.Equal(1, closed);
    }

    [AvaloniaFact]
    public void Deduplicate_开启后相同消息不重复堆叠()
    {
        var service = new MessageService { Deduplicate = true };

        service.Success("保存成功");
        service.Success("保存成功");
        service.Success("另一种消息");

        Assert.Equal(2, service.Items.Count);
    }

    [AvaloniaFact]
    public async Task Duration为0时不会自动消失()
    {
        var service = new MessageService();
        service.Warning("常驻消息", duration: 0);

        await Task.Delay(250);
        Dispatcher.UIThread.RunJobs();

        Assert.Single(service.Items);
    }

    [AvaloniaFact]
    public async Task 超过时长后自动消失()
    {
        var service = new MessageService();
        var closed = 0;

        service.Show(new MessageOptions
        {
            Message = "很快消失",
            Duration = 0.05,
            OnClose = _ => closed++
        });

        await Task.Delay(300);
        Dispatcher.UIThread.RunJobs();

        Assert.Empty(service.Items);
        Assert.Equal(1, closed);
    }
}
