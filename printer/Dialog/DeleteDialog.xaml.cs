using System;
using System.Collections.Generic;
using System.Windows;
using HandyControl.Controls;
using log4net;
using Printer.Library;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using Settings = Printer.Properties.Settings;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class DeleteDialog
{
    private static readonly ILog log = LogManager.GetLogger(typeof(TestDialog));
    private readonly long jobId;

    public DeleteDialog(long Id)
    {
        InitializeComponent();
        jobId = Id;
    }

    public event EventHandler ChildWindowCancel;

    public event Action<long> DeleteCompleteEvent;

    //测试打印机
    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        var url = "/api/cloud/win/deletePrintJob";
        var sn = Settings.Default.DeviceSn;
        var postData = new { sn, job_id = jobId, msg = "手动删除" };
        var deviceList = new List<Device>();
        try
        {
            var result = await CurlClient.PostAsync<ResultSuccess>(url, postData);
            if (result is { code: 200 })
            {
                DeleteCompleteEvent?.Invoke(jobId);
                Growl.Success(LangHelper.GetLocalizedString("Deleted"));
            }
            else
            {
                Growl.Error(LangHelper.GetLocalizedString("DeleteFailed"));
            }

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