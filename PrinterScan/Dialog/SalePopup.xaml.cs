using System;
using System.Windows;
using System.Windows.Media.Imaging;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterScan.Models;
using PrinterScan.Properties;

namespace PrinterScan.Dialog;

/// <summary>
///     SalePopup.xaml 的交互逻辑
/// </summary>
public partial class SalePopup : IDisposable
{
    private readonly ILog log = LogManager.GetLogger(typeof(SalePopup));

    public SalePopup()
    {
        InitializeComponent();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        initQr();
    }

    private async void initQr()
    {
        try
        {
            var deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(Settings.Default.DeviceInfo);
            if (!string.IsNullOrEmpty(deviceInfo.SalesQr))
            {
                log.Info($"deviceInfo.SalesQr:{deviceInfo.SalesQr}");
                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.UriSource = new Uri(deviceInfo.SalesQr, UriKind.Absolute);
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                await Dispatcher.InvokeAsync(() => SaleImage.Source = bitmapImage);
                //SaleImage.Source = new BitmapImage(new Uri(deviceInfo.SalesQr));
            }
        }
        catch (Exception ex)
        {
            log.Error("GetOrderPrice", ex);
        }
    }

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