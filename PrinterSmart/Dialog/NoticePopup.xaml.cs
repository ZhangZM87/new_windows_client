using System;
using System.Windows;
using Newtonsoft.Json;
using PrinterSmart.Models;
using PrinterSmart.Properties;

namespace PrinterSmart.Dialog;

/// <summary>
///     DeletePopup.xaml 的交互逻辑
/// </summary>
public partial class NoticePopup : IDisposable
{
    public NoticePopup()
    {
        InitializeComponent();
        init();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;

    private async void init()
    {
        DeviceInfo deviceInfo = null;
        var info = Settings.Default.DeviceInfo;
        if (string.IsNullOrEmpty(info))
            deviceInfo = await DeviceInfo.GetDeviceInfo();
        else
            deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(info);
        if (!string.IsNullOrEmpty(deviceInfo.notice)) deviceNotice.Text = deviceInfo.notice;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}