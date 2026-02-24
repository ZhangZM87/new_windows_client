using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterFeeder.Constant;
using PrinterFeeder.Dialog;
using PrinterFeeder.Library;
using PrinterFeeder.Models;
using PrinterFeeder.Properties;
using PrinterUtility.Db;
using PrinterUtility.Print;
using PrinterUtility.Util;

namespace PrinterFeeder;

/// <summary>
///     OrderDetailWindow.xaml 的交互逻辑
/// </summary>
public partial class OrderDetailPage : Page
{
    private readonly CancellationTokenSource cancellationTokenSource;
    private readonly ILog log = LogManager.GetLogger(typeof(OrderDetailPage));

    private int _printStatus;

    //public event EventHandler ChildWindowCancel;
    private HandyControl.Controls.Dialog dialog;
    private readonly DispatcherTimer errorTimer = new();
    private bool IsCircle = true;

    /// <summary>
    ///     音频是否播放过
    /// </summary>
    private bool played;

    private DeviceInfo runDeviceInfo;

    //private List<string> capacity;
    public OrderDetailPage()
    {
        InitializeComponent();

        errorTimer.Interval = TimeSpan.FromSeconds(2);
        errorTimer.Tick += (s, e) => ErrorNotification();
        errorTimer.Start();

        cancellationTokenSource = new CancellationTokenSource();
        Unloaded += PayMoneyPage_Unloaded;
        _ = LoopGetDetailAsync();
    }

    private void PayMoneyPage_Unloaded(object sender, RoutedEventArgs e)
    {
        // 页面卸载时，清除循环
        PayAfterData.Id = string.Empty;
        IsCircle = false;
        cancellationTokenSource.Cancel();
    }

    public async Task<DeviceInfo> GetDeviceInfoSync()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/getDeviceInfo?lang=" + Properties.Settings.Default.Lang;
        var deviceId = Settings.Default.DeviceId;
        var postData = new { device_id = deviceId };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<DeviceInfo>>(url, postData);
            if (result != null && result.code == 200)
            {
                var deviceInfo = result.data;
                Settings.Default.DeviceInfo = JsonConvert.SerializeObject(deviceInfo);
                Settings.Default.Save();
                return deviceInfo;
            }
        }
        catch (Exception ex)
        {
            Growl.Warning("网络异常，请联系管理员");
            log.Error("GetDeviceInfo 获取打印机失败", ex);
        }

        return null;
    }

    private async Task LoopGetDetailAsync()
    {
        while (IsCircle)
        {
            runDeviceInfo = await GetDeviceInfoSync();
            if (runDeviceInfo != null)
                if (runDeviceInfo.RunStatus != 1)
                    _printStatus = 3;
            await GetDetail(); // 调用 GetDetailAsync 方法

            if (_printStatus == 1 || _printStatus == 3) // 根据 isPay.status 的值确定是否满足停止条件
            {
                IsCircle = false;
                break; // 如果满足停止条件，则跳出循环
            }

            await Task.Delay(1000); // 在每次循环之间添加延迟，例如 1 秒钟
        }
    }

    private async Task GetDetail()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/orderDetail?lang=" + Properties.Settings.Default.Lang;
        var postData = new { id = PayAfterData.Id };
        try
        {
            log.Info($"打印机状态 url:{url} postData {PayAfterData.ToString()}  PrintStatus: {_printStatus}");
            var result = await CurlClient.PostAsync<ResultVo<IsDetail>>(url, postData);
            if (result != null && result.code == 200)
            {
                var isDetail = result.data;
                var deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(Settings.Default.DeviceInfo);
                DeviceName.Text = deviceInfo.Name;
                OrderNumber.Text = isDetail.OrderNumber;
                Copie.Text = isDetail.Number * isDetail.Copies + "张";
                var parts = isDetail.CapacityText.Split('、');
                Amount.Text = isDetail.Amount;
                PageSize.Text = parts[0];
                Color.Text = parts[1];
                OneDou.Text = parts[2];
                log.Info($"打印机状态 PrintStatus: {_printStatus} --> {isDetail.PrintStatus}");
                if (_printStatus != 3) _printStatus = isDetail.PrintStatus;

                switch (_printStatus)
                {
                    case 1:
                        // 打印服务已经播放音频，无需再次播放
                        // VoiceUtil.Instance.Play(VoiceUris.FINISH_PRINT);
                        await Task.Delay(5000);
                        State.Text = "打印完成";
                        PrintImage.Source =
                            new BitmapImage(new Uri("https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/print_finish.png"));
                        State.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555DF6"));
                        // 打印完成重置倒计时
                        CountdownTimer.Instance.ResetTime(5);
                        break;
                    case 2:
                    case 4:
                        played = true;
                        State.Text = "打印中";
                        PrintImage.Source =
                            new BitmapImage(new Uri("https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/print_finish.png"));
                        State.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555DF6"));
                        break;
                    case 3:
                        VoiceUtil.Play(VoiceUris.PRINT_FAIL);
                        State.Text = $"打印失败: {runDeviceInfo.LastErrorText}";
                        PrintImage.Source = new BitmapImage(new Uri(ResourceLocation.FAILED));
                        State.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF7F7F"));
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            log.Error($"获取打印机状态失败 ex: {ex}");
        }
    }

    private void ShowSale(object sender, MouseButtonEventArgs e)
    {
        var settingDialog = new SalePopup();
        settingDialog.ChildWindowCancel += Cancel_Scan;
        dialog = HandyControl.Controls.Dialog.Show(settingDialog);
        settingDialog = null;
    }

    private void Cancel_Scan(object sender, EventArgs e)
    {
        dialog.Close();
        dialog = null;
    }


    public void ErrorNotification()
    {
        Task.Run(() =>
        {
            try
            {
                var error = MySqLite.GetLatestError();
                if (error != null)
                {
                    error.ChineseDescription =
                        PrinterErrorRepository.GetPrinterErrorByCode(error.AlertCode).ChineseDescription;
                    log.Info(error.ToString());
                    MySqLite.DeleteErrorQueue(error);
                    Application.Current.Dispatcher.Invoke(() => Growl.Error(error.ChineseDescription));
                    log.Info($"Error exist: {error}");
                }
            }
            catch (Exception ex)
            {
                log.Error($"ErrorNotification Error: {ex}");
            }
        });
    }
}