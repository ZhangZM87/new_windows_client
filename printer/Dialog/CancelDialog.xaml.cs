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
public partial class CancelDialog
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(TestDialog));
    private readonly long jobId;

    public CancelDialog(long id)
    {
        InitializeComponent();
        jobId = id;
    }

    public event EventHandler ChildWindowCancel;

    /// <summary>
    ///     取消打印任务
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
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
            Growl.Success(LangHelper.GetLocalizedString("SubmitSuccessfully"));
            PrinterJobService.UpdateJobStatus(jobId.ToString(), 0);
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Growl.Error(LangHelper.GetLocalizedString("RequestRxception"));
            Log.Error(ex);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}