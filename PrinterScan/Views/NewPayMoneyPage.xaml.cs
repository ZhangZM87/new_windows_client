using CustomControlLibrary.Enums;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using HandyControl.Controls;
using log4net;
using Microsoft.Xaml.Behaviors.Media;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterScan.Library;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MessageBox = System.Windows.MessageBox;
using PayMoneyModeViewModel = CustomControlLibrary.ViewModel.PayMoneyModeViewModel;
using PayMoneyPageViewModel = PrinterScan.ViewModel.PayMoneyPageViewModel;

namespace PrinterScan.Views;

/// <summary>
///     PayMoneyWindow.xaml 的交互逻辑
/// </summary>
public partial class NewPayMoneyPage : Page
{
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly ILog _log = LogManager.GetLogger(typeof(NewPayMoneyPage));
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
        _ = VoiceUtil.Play(LangHelper.GetLocalizedString("VoicePayMoney"));
        _ = LoopGetDetailAsync(_cancellationTokenSource.Token);
    }

    private async Task GetAlipayQr()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/payAlipay";
        var postData = PayAfterData.order;
        try
        {
            _payClient = true;
            var result = await CurlClient.PostAsync<ResultVo<AlipayDetail>>(url, postData);
            if (result.code == 200)
                _alipayDetail = result.data;
            else
                Growl.Warning(string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("PaymentConfigFailed") : result.message);
        }
        catch (Exception ex)
        {
            _log.Error("GoPay", ex);
            Growl.Warning(LangHelper.GetLocalizedString("PaymentUnavailable"));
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
                            GoOrderIndex?.Invoke(this, new MyEventArgs(LangHelper.GetLocalizedString("OrderDetails")));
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
        var url = $"/{Properties.Settings.Default.API_Route}/windows/orderDetail";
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
                Growl.Warning(LangHelper.GetLocalizedString("EmptyQRCode"));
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
                                _ = VoiceUtil.Play(LangHelper.GetLocalizedString("VoiceFacePrompt"));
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
