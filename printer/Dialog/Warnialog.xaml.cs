using System;
using System.Collections.Generic;
using System.Windows;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using Settings = Printer.Properties.Settings;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class WarnDialog
{
    private static readonly ILog log = LogManager.GetLogger(typeof(TestDialog));
    private readonly long jobId;

    public WarnDialog(long Id)
    {
        InitializeComponent();
        jobId = Id;
    }

    public event EventHandler ChildWindowCancel;

    //测试打印机
    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        var url = "/api/cloud/win/confirmPrintJob";
        var sn = Settings.Default.DeviceSn;
        var postData = new { sn, job_id = jobId, status = 0, msg = "手动失败" };
        var deviceList = new List<Device>();
        try
        {
            var result = await CurlClient.PostAsync<ResultSuccess>(url, postData);
            if (result is not { code: 200 }) return;
            Growl.Success("提交成功");
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Growl.Error("请求出现异常");
            log.Error(ex);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}