using System;
using System.Collections.Generic;
using System.Windows;
using HandyControl.Controls;
using log4net;
using Printer.Library;
using Printer.Service;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using Settings = Printer.Properties.Settings;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class ConfirmDialog
{
    private static readonly ILog log = LogManager.GetLogger(typeof(TestDialog));
    private readonly long jobId;

    public ConfirmDialog(long id)
    {
        InitializeComponent();
        jobId = id;
    }

    public event EventHandler ChildWindowCancel;

    /// <summary>
    ///     确认打印任务完成
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        var url = "/api/cloud/win/confirmPrintJob";
        var sn = Settings.Default.DeviceSn;
        var postData = new { sn, job_id = jobId, status = 1, msg = "手动成功" };
        var deviceList = new List<Device>();
        try
        {
            var result = await CurlClient.PostAsync<ResultSuccess>(url, postData);
            if (result is not { code: 200 }) return;
            Growl.Success(LangHelper.GetLocalizedString("SubmitSuccessfully"));
            PrinterJobService.UpdateJobStatus(jobId.ToString(), 1);
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Growl.Error(LangHelper.GetLocalizedString("RequestRxception"));
            log.Error(ex);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}