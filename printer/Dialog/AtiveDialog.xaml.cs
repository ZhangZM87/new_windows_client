using System;
using System.Windows;
using HandyControl.Controls;
using Printer.Library;
using Printer.Service;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using Settings = Printer.Properties.Settings;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class ActivelDialog
{
    private readonly long Id;
    private readonly int type;

    public ActivelDialog(long deviceId, int type = 1)
    {
        InitializeComponent();
        Id = deviceId;
        this.type = type;
    }

    public event EventHandler ChildWindowClosed;
    public event CustomEventHandler OpenTerminalWindow;

    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        var code = ActiveCode.Text;
        if (code == "")
        {
            Growl.Warning(LangHelper.GetLocalizedString("ActivationCodeNotNull"));
            return;
        }

        var url = "/api/cloud/win/activate";
        var postData = new { sn = Settings.Default.DeviceSn, device_id = Id.ToString(), code, type };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<DeviceCode>>(url, postData);
            if (result is { code: 200 })
            {
                var deviceCode = result.data;
                PluginsService.InsertPlugin(new Plugins
                {
                    DeviceId = Id,
                    PastDate = deviceCode.PastDate.ToString(),
                    Code = deviceCode.Code,
                    Status = deviceCode.Status,
                    RunStatus = 0
                });
                OpenTerminalWindow?.Invoke(this, new EventArgsWithCustomData(Id.ToString()));
            }
            else
            {
                Growl.Warning(result.message);
            }
        }
        catch
        {
            Growl.Warning(LangHelper.GetLocalizedString("ActivationFailure"));
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }
}

// 定义带参数的委托
public delegate void CustomEventHandler(object sender, EventArgsWithCustomData e);

// 定义包含自定义数据的 EventArgs 子类
public class EventArgsWithCustomData : EventArgs
{
    public EventArgsWithCustomData(string customData)
    {
        CustomData = customData;
    }

    public string CustomData { get; set; }
}