using System;
using System.Windows;
using System.Windows.Media.Imaging;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterFeeder.Models;
using PrinterFeeder.Properties;

namespace PrinterFeeder.Dialog;

/// <summary>
///     SalePopup.xaml 的交互逻辑
/// </summary>
public partial class SalePopup : IDisposable
{
    private readonly ILog log = LogManager.GetLogger(typeof(SalePopup));

    public SalePopup()
    {
        InitializeComponent();
        try
        {
            var deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(Settings.Default.DeviceInfo);
            if (!string.IsNullOrEmpty(deviceInfo.SalesQr))
                SaleImage.Source = new BitmapImage(new Uri(deviceInfo.SalesQr));
        }
        catch (Exception ex)
        {
            log.Error("GetOrderPrice", ex);
        }
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;

    private void Cancel_Scan(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    ~SalePopup()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}