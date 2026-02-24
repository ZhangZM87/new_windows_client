using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterSmart.Dialog;
using PrinterSmart.Library;
using PrinterSmart.Message;
using PrinterSmart.Models;
using PrinterSmart.Properties;
using PrinterSmart.Services;
using PrinterUtility.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using DeviceInfo = PrinterSmart.Models.DeviceInfo;

namespace PrinterSmart;

/// <summary>
///     PayMoney.xaml 的交互逻辑
/// </summary>
public partial class PayMoney : Page
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrintList));
    private AlipayDetail alipayDetail;
    private HandyControl.Controls.Dialog dialog;
    private Order order;
    private PayAfter payAfter = new();
    private bool payClient;
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    private readonly CancellationTokenSource cancellationTokenSource = new();
    public PayMoney()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        InitRegister();
    }

    private void InitRegister()
    {
        messenger.Register<CancelPaymentMessage>(this, (s, e) =>
        {
            cancellationTokenSource.Cancel();
        });
    }

    public event EventHandler GoResult;
    public event EventHandler GoJobList;

    private void InitializeCountdownTimer()
    {
        CountdownTimer.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        CountdownTimer.Instance.Start();
        Growl.Clear();
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        CountdownTimer.Instance.Start();
    }

    public async Task InitOrder()
    {
        try
        {
            _ = Task.Run(async () =>
            {
                var cancellationToken = cancellationTokenSource.Token;
                Log.Info("InitOrder ....");
                var info = Settings.Default.DeviceInfo;

                // 获取设备信息，若获取失败则使用新的 DeviceInfo 实例
                var deviceInfo = string.IsNullOrEmpty(info)
                    ? await DeviceInfo.GetDeviceInfo()
                    : JsonConvert.DeserializeObject<DeviceInfo>(info) ?? new DeviceInfo();

                // 尝试加载设备信息中的二维码图片
                string qrUrl = deviceInfo.ad_images;

                _ = Task.Run(async () =>
                {
                    if (!string.IsNullOrEmpty(qrUrl))
                    {
                        var filePath = IndexWindow.GetFilePath(qrUrl);
                        DownloaderManager manager = new DownloaderManager();
                        if (await manager.DownloadFileAsync(qrUrl, filePath))
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                try
                                {
                                    var bitmapImage = new BitmapImage();
                                    bitmapImage.BeginInit();
                                    bitmapImage.UriSource = new Uri(filePath);
                                    bitmapImage.EndInit();
                                    bitmapImage.Freeze(); // 现在可以安全冻结
                                    bannerBrush.ImageSource = bitmapImage;
                                }
                                catch (Exception ex)
                                {
                                    Growl.Error("图片加载失败：" + ex.Message);
                                }

                            });
                        }


                    }
                });


                var winJobsList = WinJobs.GetAllWinJobs();
                var printSettingList = new List<PrintSetting>();
                var pages = new List<int>();
                var number = 0;
                var amount = GlobalSurcharge.price + deviceInfo.service_fee;

                foreach (var job in winJobsList)
                {
                    pages.Add(job.Id);

                    if (int.TryParse(job.dmCopies, out int copies))
                    {
                        number += job.TotalPages * copies;
                    }

                    if (double.TryParse(job.Price, out double price))
                    {
                        amount += price;
                    }

                    if (!string.IsNullOrEmpty(job.item2))
                    {
                        var printSetting = JsonConvert.DeserializeObject<PrintSetting>(job.item2);
                        if (printSetting != null)
                        {
                            printSettingList.Add(printSetting);
                        }
                    }
                }

                // 设置订单详细信息
                order.filename = "复印打印";
                order.amount = amount;
                order.fee = GlobalSurcharge.price;
                order.order_amount = amount;
                order.device_id = deviceInfo.id;
                order.type = 3;
                order.copies = 1;
                order.product_id = 0;
                order.no_printing = 1;
                order.number = number;
                order.print_setting = "a4,a3,color,double";
                order.printSetting = printSettingList;
                order.file_ids = new List<int> { 0 };
                order.pages = pages;
                this.Dispatcher.Invoke(() =>
                {
                    // 更新 UI
                    orderAmount.Text = $"{order.amount}元";
                });
                Log.Info("InitOrder .... startPay");

                while (!cancellationToken.IsCancellationRequested)
                {
                    var result = await GetPayQr();
                    if (result?.code == 200)
                    {
                        Growl.Clear();
                        payAfter = result.data;
                        if (string.IsNullOrEmpty(payAfter?.Image))
                        {
                            Growl.Error("订单提交失败，请检查支付配置");
                            Log.Error("订单提交失败，请检查支付配置");
                        }
                        else
                        {
                            WechatPayQr();
                            order.order_id = payAfter.Id;
                            // 启动异步任务检查订单状态
                            _ = Task.Run(async () =>
                            {
                                try
                                {
                                    await GetOrderStatus(payAfter.Id);
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("GetOrderStatus Error", ex);
                                }
                            });
                            break;
                        }
                       
                    }
                    else
                    {
                        Growl.Clear();
                        Growl.Error(result?.message ?? "未知错误");
                        Log.Error($"Error {result?.message ?? "未知错误"}");
                    }
                    await Task.Delay(2000);
                }
            });
        }
        catch (Exception ex)
        {
            Growl.Error(ex.Message);
            Log.Error("GoPay", ex);
        }
    }

    private async Task<ResultVo<PayAfter>> GetPayQr()
    {
        var url = "/api/windows/pay";
        var postData = order;
        // 发送请求并处理结果
        var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(url, postData);
        return result;
    }

    private async Task GetOrderStatus(string id)
    {
        var cancellationToken = cancellationTokenSource.Token;
        var url = "/api/windows/orderDetail";
        var postData = new { id };
        var isLoop = true;
        var payCount = 0;
        try
        {
            Log.Info("GetOrderStatus....");
            while (isLoop && payCount <= 3)
            {
                var result = await CurlClient.PostAsync<ResultVo<OrderDetail>>(url, postData);
                if (result?.code == 200)
                {
                    var orderDetail = result.data;
                    if (orderDetail.PayStatus == 1)
                    {
                        isLoop = false;
                        //WinJobs.ResumeJob(orderDetail.Pages);
                        if (await WinjobService.ResumePausedPrintJobs(orderDetail.Pages))
                        {
                            GoResultExecute();
                            Log.Info($"任务{id}已支付完成....");
                            break;
                        }
                        await Task.Delay(2000);
                        continue;
                    }
                }
                await Task.Delay(2000);
                // （部分用户出现支付完成没有打印的情况）取消支付后，最多请求三次支付状态
                if (cancellationToken.IsCancellationRequested)
                {
                    payCount++;
                    continue;
                }
                cancellationToken.ThrowIfCancellationRequested();
            }
        }
        catch (OperationCanceledException ex)
        {
            Log.Info($"GetOrderStatus 任务{id}已取消支付{ex}");
        }
        catch (Exception ex)
        {
            Log.Error("GetOrderStatus", ex);
        }
    }

    private void GoResultExecute()
    {
        Dispatcher.Invoke(() => { GoResult?.Invoke(this, EventArgs.Empty); });
        Growl.Clear();
    }

    public void Previous_Click(object sender, RoutedEventArgs e)
    {
        var childDialog = new DotBack();
        WeakEventManager<DotBack, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        WeakEventManager<DotBack, EventArgs>
            .AddHandler(childDialog, "GoPrinterPage", GoPrinterPage);
        dialog = HandyControl.Controls.Dialog.Show(childDialog);
    }

    private void GoPrinterPage(object sender, EventArgs e)
    {
        CancelDialog(sender, e);
        Log.Warn("GoPrinterPage 返回上一级页面，取消支付");
        cancellationTokenSource.Cancel();
        GoJobList?.Invoke(this, EventArgs.Empty);
        Growl.Clear();
    }

    public void Close_Click(object sender, RoutedEventArgs e)
    {
        var childDialog = new CancelPopup();
        WeakEventManager<CancelPopup, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        WeakEventManager<CancelPopup, EventArgs>
            .AddHandler(childDialog, "ClearWinJobs", GoPrinterPage);
        dialog = HandyControl.Controls.Dialog.Show(childDialog);
    }

    private void CancelDialog(object sender, EventArgs e)
    {
        if (dialog != null)
        {
            dialog.Close();
            dialog = null;
        }
    }

    private async Task GetAlipayQr()
    {
        var url = "/api/windows/payAlipay";
        var postData = order;
        try
        {
            payClient = true;
            var result = await CurlClient.PostAsync<ResultVo<AlipayDetail>>(url, postData);
            if (result?.code == 200)
                alipayDetail = result.data;
            else
            {
                Growl.Error(string.IsNullOrEmpty(result.message) ? "支付配置失败，请稍后再试" : result.message);
                Log.Error(string.IsNullOrEmpty(result.message) ? "支付配置失败，请稍后再试" : result.message);
            }

        }
        catch (Exception ex)
        {
            Log.Error("GoPay", ex);
            Growl.Error("支付暂时不可用，请稍后再试");
        }
    }

    private void SelectWechart(object sender, EventArgs e)
    {
        WechatPayQr();
        wechat1.Visibility = Visibility.Collapsed;
        wechat2.Visibility = Visibility.Visible;
        alipay1.Visibility = Visibility.Visible;
        alipay2.Visibility = Visibility.Collapsed;
    }

    private void WechatPayQr()
    {
        Dispatcher.BeginInvoke(() =>
        {

            try
            {
                if (string.IsNullOrEmpty(payAfter.Image))
                {
                    payQr.Visibility = Visibility.Collapsed;
                    loading.Visibility = Visibility.Visible;
                    return;
                }
                order.order_id = payAfter.Id;
                var imageBytes = Convert.FromBase64String(payAfter.Image);
                using (var msCopy = new MemoryStream(imageBytes))
                {
                    var bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.StreamSource = msCopy;
                    bitmapImage.EndInit();

                    ErCode.Source = bitmapImage;

                    payQr.Visibility = Visibility.Visible;
                    loading.Visibility = Visibility.Collapsed;
                    Log.Info("InitOrder .... WechatPayQr....224242424");
                }
                //var bitmapImage = new BitmapImage();
                //bitmapImage.BeginInit();
                //bitmapImage.UriSource = new Uri(imagePath);
                //bitmapImage.EndInit();
                //ErCode.Source = bitmapImage;
                //payQr.Visibility = Visibility.Visible;
                //loading.Visibility = Visibility.Collapsed;
                //Log.Info("InitOrder .... WechatPayQr....224242424");
            }
            catch (Exception ex)
            {
                Log.Error($"WechatPayQr Dispatcher.Invoke {ex}");
            }
        });

    }

    private async void SelectAlipay(object sender, EventArgs e)
    {
        try
        {
            if (payClient) return;
            if (alipayDetail == null)
            {
                await GetAlipayQr();
                payClient = false;
            }

            if (string.IsNullOrEmpty(alipayDetail?.image)) return;
            var imageBytes = Convert.FromBase64String(alipayDetail.image);
            using (var ms = new MemoryStream(imageBytes))
            {
                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.StreamSource = ms;
                bitmapImage.EndInit();
                ErCode.Source = bitmapImage;
            }

            payQr.Visibility = Visibility.Visible;
            loading.Visibility = Visibility.Collapsed;
            wechat1.Visibility = Visibility.Visible;
            wechat2.Visibility = Visibility.Collapsed;
            alipay1.Visibility = Visibility.Collapsed;
            alipay2.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            Growl.Error(ex.Message);
        }
    }
}

public class AlipayDetail
{
    public string id { get; set; }
    public string image { get; set; }
}

public struct Order
{
    public string order_id;
    public string filename;
    public double amount;
    public double order_amount;
    public double fee;
    public string device_id;
    public int type;
    public int copies;
    public int product_id;
    public int number;
    public string print_setting;
    public int no_printing;
    public List<int> pages;
    public List<int> file_ids;
    public List<PrintSetting> printSetting;
}