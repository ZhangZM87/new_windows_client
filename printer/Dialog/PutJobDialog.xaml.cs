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
public partial class PutJobDialog
{
    private static readonly ILog log = LogManager.GetLogger(typeof(TestDialog));
    private readonly long jobId;

    public PutJobDialog(long Id)
    {
        InitializeComponent();
        jobId = Id;
    }

    public event EventHandler ChildWindowCancel;

    /// <summary>
    ///     再次打印
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        var url = "/api/cloud/win/putPrintJob";
        var sn = Settings.Default.DeviceSn;
        var postData = new { sn, job_id = jobId };
        var deviceList = new List<Device>();
        try
        {
            var result = await CurlClient.PostAsync<ResultSuccess>(url, postData);
            if (result is { code: 200 })
                Growl.Success("提交成功");
            else
                Growl.Error(result.message);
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