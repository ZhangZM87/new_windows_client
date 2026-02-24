using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Models.Vo;
using PrinterFeeder.Library;
using MessageBox = System.Windows.MessageBox;

namespace PrinterFeeder;

/// <summary>
///     PayMoneyWindow.xaml 的交互逻辑
/// </summary>
public partial class PayMoneyPage : Page
{
    private readonly CancellationTokenSource cancellationTokenSource;
    private readonly ILog log = LogManager.GetLogger(typeof(PayMoneyPage));
    private AlipayDetail alipayDetail;
    private bool IsCircle = true;
    private readonly MediaPlayer mediaPlayer = new();
    private bool payClient;

    private int PayStatus;

    //public event EventHandler GoHome;
    public PayMoneyPage()
    {
        InitializeComponent();
        CountdownTimer.Instance.ResetTime(180);
        cancellationTokenSource = new CancellationTokenSource();
        InitInfo();
    }

    public event EventHandler GoOrderIndex;

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        var screenWidth = SystemParameters.PrimaryScreenWidth;
        var screenHeight = SystemParameters.PrimaryScreenHeight;
        var topPanelHeight = (int)(125 * screenHeight / 900);
        mainGrid.Width = screenWidth;
        mainGrid.Height = screenHeight - topPanelHeight - 100;
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        // 页面卸载时，清除循环
        IsCircle = false;
        cancellationTokenSource.Cancel();
        CloseMedia();
        DataContext = null;
    }

    private void InitInfo()
    {
        WechatPayQr();
        PriceNumber.Text = "￥" + PayAfterData.Amount.ToString("0.00");
        mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/PayMoney.MP3"));
        mediaPlayer.Volume = 1f;
        mediaPlayer.Play();
        _ = LoopGetDetailAsync();
    }

    private async Task GetAlipayQr()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/payAlipay?lang=" + Properties.Settings.Default.Lang;
        var postData = PayAfterData.order;
        try
        {
            payClient = true;
            var result = await CurlClient.PostAsync<ResultVo<AlipayDetail>>(url, postData);
            if (result.code == 200)
                alipayDetail = result.data;
            else
                Growl.Warning(string.IsNullOrEmpty(result.message) ? "支付配置失败，请稍后再试" : result.message);
        }
        catch (Exception ex)
        {
            log.Error("GoPay", ex);
            Growl.Warning("支付暂时不可用，请稍后再试");
        }
    }

    private async Task LoopGetDetailAsync()
    {
        while (IsCircle)
        {
            await GetDetail(); // 调用 GetDetailAsync 方法

            if (PayStatus == 1) // 根据 isPay.status 的值确定是否满足停止条件
            {
                IsCircle = false;
                GoOrderIndex?.Invoke(this, new MyEventArgs("订单详情"));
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
            var result = await CurlClient.PostAsync<ResultVo<IsPay>>(url, postData);
            postData = null;
            if (result.code == 200)
            {
                var resPay = result.data;
                //MessageBox.Show(JsonConvert.SerializeObject(resPay));
                PayStatus = resPay.PayStatus;
            }
        }
        catch (Exception ex)
        {
            log.Error(ex);
        }
    }

    private void CloseMedia()
    {
        mediaPlayer.Stop();
        mediaPlayer.Close();
    }

    private void GoDetail(object sender, EventArgs e)
    {
        //GoOrderIndex?.Invoke(this, new MyEventArgs("订单详情"));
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
        ErCode.Visibility = Visibility.Visible;
        loading.Visibility = Visibility.Collapsed;
        var imageBytes = Convert.FromBase64String(PayAfterData.Image);
        using (var ms = new MemoryStream(imageBytes))
        {
            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.StreamSource = ms;
            bitmapImage.EndInit();
            ErCode.Source = bitmapImage;
        }
    }

    private async void SelectAlipay(object sender, EventArgs e)
    {
        try
        {
            if (payClient) return;
            if (alipayDetail == null)
            {
                ErCode.Visibility = Visibility.Collapsed;
                loading.Visibility = Visibility.Visible;
                await GetAlipayQr();
                payClient = false;
                ErCode.Visibility = Visibility.Visible;
                loading.Visibility = Visibility.Collapsed;
            }

            if (string.IsNullOrEmpty(alipayDetail.image)) return;
            //BitmapImage bitmapImage = new BitmapImage();
            //bitmapImage.BeginInit();
            //bitmapImage.UriSource = new Uri("https://qr.alipay.com/bax03721kuj2lsaleuxb00ff", UriKind.RelativeOrAbsolute);
            //bitmapImage.EndInit();
            //ErCode.Source = bitmapImage;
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

            wechat1.Visibility = Visibility.Visible;
            wechat2.Visibility = Visibility.Collapsed;
            alipay1.Visibility = Visibility.Collapsed;
            alipay2.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    public class MyEventArgs : EventArgs
    {
        public MyEventArgs(string order)
        {
            Order = order;
        }

        public string Order { get; set; }
    }
}

public class AlipayDetail
{
    public string id { get; set; }
    public string image { get; set; }
}