using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using HandyControl.Controls;
using log4net;
using Printer.Dialog;
using Printer.Event;
using Printer.Library;
using Printer.Tools;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using Settings = Printer.Properties.Settings;

namespace Printer.Components;

/// <summary>
///     PrinterList.xaml 的交互逻辑
/// </summary>
public partial class CashierPlugin : Page
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PluginList));
    private HandyControl.Controls.Dialog dialog;
    private string openStatus;
    private string payPwd;
    private string payPwdLength;
    private static bool activate;
    public CashierPlugin()
    {
        InitializeComponent();
        SetAppStatus();
    }

    public event EventHandler<CustomEventArgs> WindowTitleHandler;

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        InitPage();
    }

    private void InitPage()
    {
        var xmlConfig = new XmlConfig();
        openStatus = xmlConfig.Read("OpenSmart", "smart.xml");
        payPwd = xmlConfig.Read("PayPwd", "smart.xml");
        payPwdLength = xmlConfig.Read("PayPwdLength", "smart.xml");
        checkOpenStatus.IsChecked = openStatus == "1";
        if (string.IsNullOrEmpty(payPwd))
        {
            password.Text = LangHelper.GetLocalizedString("NotAvailable");
            pwdText.Text = LangHelper.GetLocalizedString("Add");
        }
        else
        {
            var txt = "";
            var len = int.Parse(payPwdLength) > 0 ? int.Parse(payPwdLength) : 6;
            for (var i = 0; i < len; i++) txt += "*";
            password.Text = txt;
            pwdText.Text = LangHelper.GetLocalizedString("Modify");
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginList"));
    }

    private async void Confirm_Click(object sender, RoutedEventArgs e)
    {
        var url = "/api/windows/snDevice";
        var sn = Settings.Default.DeviceSn;
        var postData = new { sn = sn }; // 替换为实际的POST数据对象
        try
        {
            ConfirmBtn.IsEnabled = false;
            var result = await CurlClient.PostAsync<ResultVo<DeviceRoot>>(url, postData);
            if (result is { data: not null, code: 200 })
            {
                var deviceRoot = result.data;
                if (string.IsNullOrEmpty(deviceRoot.device.device_qrcode))
                {
                    Growl.Warning(LangHelper.GetLocalizedString("Device_QRCode_Generation_Failed"));
                }
                else
                {
                    PrinterSmartStart.InitTask();
                    SetAppStatus();
                }
            }
            else
            {
                Growl.Warning(!string.IsNullOrEmpty(result.message) ? result.message : LangHelper.GetLocalizedString("DeviceConfigurationAbnormal"));
            }

            ConfirmBtn.IsEnabled = true;
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            Growl.Warning($"{LangHelper.GetLocalizedString("FailedCashier")}");
        }
    }

    private void OpenChecked(object sender, EventArgs e)
    {
        var openDialog = new OpenDialog();
        openDialog.ChildWindowCancel += CancelHandler;
        openDialog.ChildWindowConfirm += ConfirmHandler;
        dialog = HandyControl.Controls.Dialog.Show(openDialog);
    }

    private async void OpenClick(object sender, EventArgs e)
    {
        if (checkOpenStatus.IsChecked == true)
        {
            if (PluginUtil.CheckPluginOpen(out var pluginName))
            {
                Growl.Warning(
                    LangHelper.GetLocalizedString("PluginOpenedTip", formatArgs: pluginName));
                checkOpenStatus.IsChecked = false;
                return;
            }

            if (!activate)
            {
                var url = "/api/windows/snDevice";
                var sn = Settings.Default.DeviceSn;
                var postData = new { sn = sn }; // 替换为实际的POST数据对象
                try
                {

                    var result = await CurlClient.PostAsync<ResultVo<DeviceRoot>>(url, postData);
                    if (result is { data: not null, code: 200 })
                    {
                        var deviceRoot = result.data;
                        if (string.IsNullOrEmpty(deviceRoot.device.device_qrcode))
                        {
                            Growl.Warning(LangHelper.GetLocalizedString("Device_QRCode_Generation_Failed"));
                            checkOpenStatus.IsChecked = false;
                            return;
                        }
                        activate = true;
                    }
                    else
                    {
                        Growl.Warning(!string.IsNullOrEmpty(result.message) ? result.message : LangHelper.GetLocalizedString("DeviceConfigurationAbnormal"));
                        checkOpenStatus.IsChecked = false;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex);
                    Growl.Warning($"{LangHelper.GetLocalizedString("FailedCashier")}");
                    checkOpenStatus.IsChecked = false;
                    return;
                }
            }
            var openDialog = new OpenDialog();
            openDialog.ChildWindowCancel += CancelHandler;
            openDialog.ChildWindowConfirm += ConfirmHandler;
            dialog = HandyControl.Controls.Dialog.Show(openDialog);
        }
        else
        {
            OpenUnchecked(sender, e);
        }
    }

    private void SetAppStatus()
    {
        var processes = Process.GetProcessesByName("PrinterSmart");
        if (processes.Length > 0)
        {
            KillBtn.Visibility = Visibility.Visible;
            ConfirmBtn.Visibility = Visibility.Collapsed;
        }
        else
        {
            KillBtn.Visibility = Visibility.Collapsed;
            ConfirmBtn.Visibility = Visibility.Visible;
        }
    }

    private void Kill_Click(object sender, EventArgs e)
    {
        PrinterSmartStart.KillProcess();
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateSmart("OpenSmart", "0");
        SetAppStatus();
    }

    private void CancelHandler(object sender, EventArgs e)
    {
        checkOpenStatus.IsChecked = false;
        if (dialog != null) dialog.Close();
        dialog = null;
        InitPage();
    }

    private void ConfirmHandler(object sender, EventArgs e)
    {
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateSmart("OpenSmart", "1");
        if (dialog != null) dialog.Close();
        dialog = null;
    }

    private void OpenUnchecked(object sender, EventArgs e)
    {
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateSmart("OpenSmart", "0");
        PrinterSmartStart.KillProcess();
    }

    private void PayPwd(object sender, EventArgs e)
    {
        var passwordDialog = new PayPwdDialog();
        passwordDialog.ChildWindowClosed += CancelHandler;
        dialog = HandyControl.Controls.Dialog.Show(passwordDialog);
    }
}