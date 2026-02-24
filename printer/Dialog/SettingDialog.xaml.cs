using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using Printer.ViewModel;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using System;
using CustomControlLibrary.Message;
using PrinterCommon.Attributes;
using System.Windows;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
[Components]
public partial class SettingDialog
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SettingDialog));

    private readonly IMessenger _messenger = App.Container.Resolve<IMessenger>();
    public event EventHandler ChildWindowClosed;
    public event EventHandler ChildWindowCancel;
    public SettingDialog(SettingDialogViewModel settingDialogViewModel)
    {
        InitializeComponent();
        this.DataContext = settingDialogViewModel;
        _messenger.Register<CloseDialogMessage>(this, (s, e) =>
        {
            if (e.Sender?.Target == this.DataContext)
            {
                ChildWindowCancel?.Invoke(s, null);
            }
        });
    }
    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
    private async void ClearPrinter(string deviceSn)
    {
        try
        {
            var deviceConfig = new DeviceConfig();
            deviceConfig.Sn = deviceSn;
            var url = "/api/cloud/win/clearDevicePrinter";
            var postData = new { sn = deviceSn, deviceConfig };
            var result = await CurlClient.PostAsync<ResultVo<string>>(url, postData);
        }
        catch (Exception ex)
        {
            Log.Error("ConfirmHandler" + ex);
        }

        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }


}