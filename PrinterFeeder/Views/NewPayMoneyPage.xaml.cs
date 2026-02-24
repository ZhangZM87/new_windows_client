using CustomControlLibrary.Enums;
using CustomControlLibrary.Message;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Models.Vo;
using PrinterFeeder.Library;
using PrinterUtility.Util;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MessageBox = System.Windows.MessageBox;
using PayMoneyModeViewModel = CustomControlLibrary.ViewModel.PayMoneyModeViewModel;
using PayMoneyPageViewModel = PrinterFeeder.ViewModel.PayMoneyPageViewModel;

namespace PrinterFeeder.Views;

/// <summary>
///     PayMoneyWindow.xaml 的交互逻辑
/// </summary>
public partial class NewPayMoneyPage : Page
{
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly ILog _log = LogManager.GetLogger(typeof(PayMoneyPage));
    private AlipayDetail _alipayDetail;
    private bool _payClient;
    private int _payStatus;
    public event EventHandler GoOrderIndex;
    private readonly PayMoneyPageViewModel _viewModel;

    //public event EventHandler GoHome;
    public NewPayMoneyPage()
    {
        InitializeComponent();
        CountdownTimer.Instance.ResetTime(180);
        _cancellationTokenSource = new CancellationTokenSource();
        InitInfo();
        _viewModel = new PayMoneyPageViewModel();
        this.DataContext = _viewModel;
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        FacePayCtl.FaceDetectedEvent += FacePayCtl_FaceDetectedEvent;
    }

    private void FacePayCtl_FaceDetectedEvent(string obj)
    {
        // 图片不能大于5m
        _ = _viewModel.FacePay(obj);
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        // 页面卸载时，清除循环
        _cancellationTokenSource.Cancel();
        _viewModel.CancelPay();
        CloseMedia();
        DataContext = null;
    }

    private void InitInfo()
    {
        _ = VoiceUtil.Play("pack://siteoforigin:,,,/Resource/PayMoney.MP3");
        _ = LoopGetDetailAsync(_cancellationTokenSource.Token);
    }

    private async Task GetAlipayQr()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/payAlipay?lang=" + Properties.Settings.Default.Lang;
        var postData = PayAfterData.order;
        try
        {
            _payClient = true;
            var result = await CurlClient.PostAsync<ResultVo<AlipayDetail>>(url, postData);
            if (result.code == 200)
                _alipayDetail = result.data;
            else
                Growl.Warning(string.IsNullOrEmpty(result.message) ? "支付配置失败，请稍后再试" : result.message);
        }
        catch (Exception ex)
        {
            _log.Error("GoPay", ex);
            Growl.Warning("支付暂时不可用，请稍后再试");
        }
    }

    private async Task LoopGetDetailAsync(CancellationToken token)
    {
        await Task.Run(async () =>
        {
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    await GetDetail(); // 调用 GetDetailAsync 方法

                    if (_payStatus == 1) // 根据 isPay.status 的值确定是否满足停止条件
                    {
                        this.Dispatcher.Invoke(() =>
                        {
                            GoOrderIndex?.Invoke(this, new MyEventArgs("订单详情"));
                        });
                        break; // 如果满足停止条件，则跳出循环
                    }

                    await Task.Delay(1000, token); // 在每次循环之间添加延迟，例如 1 秒钟
                }

            }
            catch (OperationCanceledException exception)
            {
                _log.Info("支付已取消");
            }

        }, token);


    }

    private async Task GetDetail()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/orderDetail?lang=" + Properties.Settings.Default.Lang;
        var postData = new { id = PayAfterData.Id };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<IsPay>>(url, postData);
            if (result.code == 200)
            {
                var resPay = result.data;
                //MessageBox.Show(JsonConvert.SerializeObject(resPay));
                _payStatus = resPay.PayStatus;
            }
        }
        catch (Exception ex)
        {
            _log.Error(ex);
        }
    }

    private void CloseMedia()
    {
        VoiceUtil.Stop();
    }


    private void WechatPayQr(PayMoneyModeViewModel viewModel)
    {
        this.Dispatcher.Invoke(() =>
        {
            var qr = PayAfterData.Image;
            viewModel.Image = qr;
        });
    }

    private async Task SelectAlipay(PayMoneyModeViewModel viewModel)
    {
        try
        {
            if (_payClient) return;
            if (_alipayDetail == null)
            {
                await GetAlipayQr();
                _payClient = false;
            }

            if (_alipayDetail == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(_alipayDetail.image))
            {
                Growl.Warning("二维码为空");
                return;
            }
            this.Dispatcher.Invoke(() =>
            {
                viewModel.Image = _alipayDetail.image;
            });

        }
        catch (Exception ex)
        {
            this.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(ex.Message);
            });
        }

    }

    private void Selector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        foreach (var item in e.RemovedItems)
        {
            if (item is PayMoneyModeViewModel view)
            {
                view.IsSelected = false;
            }
        }

        foreach (var item in e.AddedItems)
        {
            if (item is not PayMoneyModeViewModel view) continue;
            view.IsSelected = true;
            Task.Run(async () =>
            {
                try
                {
                    view.IsLoading = true;
                    CancelPay();
                    switch (view.PayMode)
                    {
                        case PayMoneyEnum.WeChatPay:
                            await _viewModel.Pay();
                            WechatPayQr(view);
                            break;
                        case PayMoneyEnum.Alipay:
                           
                            await SelectAlipay(view);
                            break;
                        case PayMoneyEnum.IcCard:
                            
                            _viewModel.ReadIcCard();
                            break;
                        case PayMoneyEnum.FaceRecognition:
                            if (FacePayCtl.Start())
                            {
                                _ = VoiceUtil.Play("pack://siteoforigin:,,,/Resource/FacePrompt.MP3");
                            }
                            break;
                        case PayMoneyEnum.Coin:
                            _viewModel.Uca2PayPrint();
                            break;
                        case PayMoneyEnum.QRPhPaymentSystem:
                            await _viewModel.PayPaycools();
                            break;
                        default:
                            break;
                    }
                }
                finally
                {
                    this.Dispatcher.Invoke(() =>
                    {
                        view.IsLoading = false;
                    });
                }
            });

        }
    }

    private void CancelPay()
    {
        FacePayCtl.Stop();
        _viewModel.CancelPay();
    }
}
