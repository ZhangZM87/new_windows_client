using CustomControlLibrary.Enums;
using CustomControlLibrary.Library;
using CustomControlLibrary.View.Dialogs;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Constant;
using PrinterCommon.Models.Dto;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterScan.Library;
using PrinterScan.Properties;
using PrinterUtility.Enums;
using PrinterUtility.Library;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace PrinterScan.ViewModel;

public class PayMoneyPageViewModel : ViewModelBase
{
    public ObservableCollection<PayMoneyModeViewModel> Modes { get; set; }
    private CancellationTokenSource _tokenSource;
    private const int MAX_FACE_SCAN = 5;
    private volatile int _faceScanNumber = 0;
    private volatile bool paying;
    private static readonly ILog Log = LogManager.GetLogger(typeof(PayMoneyModeViewModel));
    private PayAfter payPaycoolsAfter = null;
    private UCA2 uCA2;
    public static List<string> PayModes { get; set; }
    public PayMoneyPageViewModel()
    {
        Modes = new();

        var payModes = Properties.Settings.Default.PayModes;
        foreach (var item in payModes)
        {
            switch (item)
            {
                case "WeChatPayEnable":
                    {
                        Modes.Add(new PayMoneyModeViewModel
                        {
                            Icon = "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/weChat_pay.png",
                            PayMode = PayMoneyEnum.WeChatPay,
                            PayModeText = LangHelper.GetLocalizedString("WeChatPay")
                        });
                    }
                    break;
                case "AlipayEnable":
                    {
                        Modes.Add(new PayMoneyModeViewModel
                        {
                            Icon = "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/Alipay.png",
                            PayMode = PayMoneyEnum.Alipay,
                            PayModeText = LangHelper.GetLocalizedString("Alipay")
                        });
                    }
                    break;
                case "IcCardEnable":
                    {
                        Modes.Add(new PayMoneyModeViewModel
                        {
                            Icon = "pack://application:,,,/resource/image/IcCardIcon.png",
                            Image = "pack://application:,,,/resource/image/IcCard.png",
                            PayMode = PayMoneyEnum.IcCard,
                            PayModeText = LangHelper.GetLocalizedString("ic_card_payment"),
                            Tip = LangHelper.GetLocalizedString("PlaceICCardForPayment")
                        });
                    }
                    break;
                case "CoinEnable":
                    {
                        var facePay = new PayMoneyModeViewModel
                        {
                            Icon = "pack://application:,,,/resource/image/Coin_Operated_Printing.png",
                            Image = "",
                            PayMode = PayMoneyEnum.Coin,
                            PayModeText = LangHelper.GetLocalizedString("Coin_Operated_Printing"),
                            //Tip = LangHelper.GetLocalizedString("FaceRecognitionPayment")
                        };
                        Modes.Add(facePay);
                    }
                    break;
                case "FacePaymentEnabled":
                    {
                        var facePay = new PayMoneyModeViewModel
                        {
                            Icon = "pack://application:,,,/resource/image/FaceIcon.png",
                            Image = "pack://application:,,,/resource/image/FaceRecognition.png",
                            PayMode = PayMoneyEnum.FaceRecognition,
                            PayModeText = LangHelper.GetLocalizedString("face_payment"),
                            Tip = LangHelper.GetLocalizedString("FaceRecognitionPayment")
                        };
                        Modes.Add(facePay);
                    }
                    break;
                case "QRPhPaymentSystem":
                    {
                        var facePay = new PayMoneyModeViewModel
                        {
                            Icon = "pack://application:,,,/resource/image/Qr.png",
                            Image = "",
                            PayMode = PayMoneyEnum.QRPhPaymentSystem,
                            PayModeText = LangHelper.GetLocalizedString("PHQRPay"),
                            Tip = LangHelper.GetLocalizedString("QRPhPaymentSystemPayment")
                        };
                        Modes.Add(facePay);
                    }
                    break;
                default:
                    break;
            }
        }
        SelectedItem = Modes.First();
        PayPrice = PayAfterData.Amount;
        AmountPaid = _amountPaid;
    }

    private PayMoneyModeViewModel _selectedItem;
    public PayMoneyModeViewModel SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value, nameof(SelectedItem));
    }

    public double _payPrice;
    public double PayPrice { get => _payPrice; set => SetProperty(ref _payPrice, value, nameof(PayPrice)); }

    public double _unpaidAmount;
    public double UnpaidAmount { get => _unpaidAmount; set => SetProperty(ref _unpaidAmount, value, nameof(UnpaidAmount)); }


    public double _changeAmount;
    public double ChangeAmount { get => _changeAmount; set => SetProperty(ref _changeAmount, value, nameof(ChangeAmount)); }


    public static double _amountPaid = 0;
    public double AmountPaid
    {
        get => _amountPaid;
        set
        {
            SetProperty(ref _amountPaid, value, nameof(AmountPaid));
            UnpaidAmount = PayPrice - _amountPaid > 0 ? (PayPrice - _amountPaid) : 0;
            ChangeAmount = _amountPaid - PayPrice > 0 ? (_amountPaid - _amountPaid) : 0;
        }
    }

    public void ReadIcCard()
    {
        _tokenSource = new CancellationTokenSource();
        var tokenSourceToken = _tokenSource.Token;
        var icCard = new IcCard();
        icCard.AsyncReadCardSuccessEvent += IcCard_ReadCardSuccessEvent;

        icCard.ReadCardErrEvent += IcCard_ReadCardErrEvent;
        try
        {
            icCard.AutoReadCard(tokenSourceToken);
        }
        catch (OperationCanceledException ex)
        {
            Log.Info("取消支付ic卡");
        }
    }

    private void IcCard_ReadCardErrEvent(string obj)
    {

        Application.Current.Dispatcher.Invoke(() =>
        {
            string message;
            switch (obj)
            {
                case nameof(ICCardErrCodes.NoAvailablePort):
                case nameof(ICCardErrCodes.PortOpenFailed):
                    message = LangHelper.GetLocalizedString(obj);
                    break;
                default:
                    message = obj;
                    break;
            }
            var tipPopup = new TipPopup
            {
                ButtonText = LangHelper.GetLocalizedString("ClickToReturn"),
                Title = LangHelper.GetLocalizedString("CardReadingFailed"),
                Message = message
            };
            var dialog = HandyControl.Controls.Dialog.Show(tipPopup);
            tipPopup.ChildWindowCancel += (_, _) =>
            {
                dialog.Close();
            };
        });

    }

    private async Task IcCard_ReadCardSuccessEvent(string id)
    {
        var pOrder = PayAfterData.order;
        if (pOrder is not Order order)
        {
            return;
        }

        order.card_num = id;
        order.device_id = Settings.Default.DeviceId;
        foreach (var item in GlobalFilePages.FilePages)
        {
            order.pages.Add(item.Id);
            order.file_ids.Add(item.FileId);
        }

        var url = $"/{Settings.Default.API_Route}/windows/payCard";
        var postData = order;
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(
                url,
                postData
            );
            if (result.code == 200)
            {
                _tokenSource.Cancel();
                var payAfter = result.data;
                order.order_id = payAfter.Id;
                PayAfterData.Id = payAfter.Id;
                PayAfterData.Image = payAfter.Image;
                PayAfterData.Amount = order.amount;
                PayAfterData.order = order;
                // 触发操作
                //GoOrderIndex?.Invoke(this, new MyEventArgs("支付"));
            }
            else
            {
                Growl.Warning(
                    string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("PaymentConfigFailed") : result.message
                    , Tokens.PreviewMessage);
            }
        }
        catch (Exception ex)
        {
            Log.Error("GoPay", ex);
            Growl.Warning(LangHelper.GetLocalizedString(keys: ["ic_card_payment", "TemporaryUnavailable"]), Tokens.PreviewMessage);
        }


    }

    public void CancelPay()
    {
        paying = false;
        _tokenSource?.Cancel();
        uCA2?.Dispose();
    }

    /// <summary>
    ///  todo 读取人脸5次，全部失败返回上一页
    /// </summary>
    /// <returns></returns>

    public async Task FacePay(string base64)
    {
        if (paying)
        {
            return;
        }
        paying = true;
        Interlocked.Add(ref _faceScanNumber, 1);
        if (_faceScanNumber >= MAX_FACE_SCAN)
        {
            Growl.Warning(LangHelper.GetLocalizedString("FacePaymentFailed"), Tokens.PreviewMessage);
            _ = VoiceUtil.Play(LangHelper.GetLocalizedString("VoiceFacePayFailed"));
            SelectedItem = Modes.First();
            Interlocked.Exchange(ref _faceScanNumber, 0);
            return;
        }
        _tokenSource = new CancellationTokenSource();
        var tokenSourceToken = _tokenSource.Token;
        _ = Task.Run(async () =>
        {
            try
            {
                var order = (Order)PayAfterData.order;
                order.image = base64;
                var url = $"/{Properties.Settings.Default.API_Route}/windows/payFace";
                var postData = order;
                tokenSourceToken.ThrowIfCancellationRequested();
                var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(
                    url,
                    postData
                );
                if (result.code == 200)
                {
                    tokenSourceToken.ThrowIfCancellationRequested();
                    //GoOrderIndex?.Invoke(this, new MyEventArgs("支付"));
                }
                else
                {
                    Growl.Warning(
                        string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("PaymentConfigFailed") : result.message
                        , Tokens.PreviewMessage);
                }
                await Task.Delay(3000, tokenSourceToken);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("操作已取消");

            }
            catch (Exception ex)
            {
                Log.Error("payFace", ex);
                Growl.Warning(LangHelper.GetLocalizedString(keys: ["face_payment", "TemporaryUnavailable"]), Tokens.PreviewMessage);
            }
            finally
            {
                paying = false;
            }

        }, tokenSourceToken);
    }

    public async Task Pay()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/pay";

        if (PayAfterData.order is Order order)
        {
            var postData = order;
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(url, postData);
                if (result?.code == 200)
                {
                    var payAfter = result.data;
                    order.order_id = payAfter.Id;
                    PayAfterData.Id = payAfter.Id;
                    PayAfterData.Image = payAfter.Image;
                    PayAfterData.Amount = order.amount;
                    PayAfterData.order = order;
                }
                else
                {
                    Growl.Warning(string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("PaymentConfigFailed") : result.message);
                }
            }
            catch (Exception ex)
            {
                Log.Error("GoPay", ex);
                Growl.Warning(LangHelper.GetLocalizedString("PaymentUnavailable"));
            }
        }

    }

    /// <summary>
    /// 海外支付
    /// </summary>
    /// <returns></returns>
    public async Task PayPaycools()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/payPaycools";

        if (PayAfterData.order is Order order)
        {
            var postData = order;
            if (payPaycoolsAfter == null)
            {
                try
                {
                    var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(url, postData);
                    if (result?.code == 200)
                    {
                        var payAfter = result.data;
                        order.order_id = payAfter.Id;
                        PayAfterData.Id = payAfter.Id;
                        PayAfterData.Image = payAfter.Image;
                        PayAfterData.Amount = order.amount;
                        PayAfterData.order = order;
                        App.Current.Dispatcher.Invoke(() =>
                        {
                            this.SelectedItem.Image = payAfter.Image;
                        });
                    }
                    else
                    {
                        Growl.Warning(string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("PaymentConfigFailed") : result.message);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("GoPay", ex);
                    Growl.Warning(LangHelper.GetLocalizedString("PaymentUnavailable"));
                }
            }
            else
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    this.SelectedItem.Image = payPaycoolsAfter.Image;
                });
            }
            
        }

    }


    internal void Uca2PayPrint()
    {
        //PayPrint();
        _tokenSource = new CancellationTokenSource();
        var tokenSourceToken = _tokenSource.Token;
        uCA2 = new UCA2();
        uCA2.AcceptingEvent += UCA2_AcceptingEvent;
        uCA2.UCA2ErrEvent += UCA2_UCA2ErrEvent;
        try
        {
            uCA2.InitUca(token: tokenSourceToken);
        }
        catch (OperationCanceledException ex)
        {
            Log.Info("取消投币支付");
        }
    }

    private void UCA2_UCA2ErrEvent(string obj)
    {
        Growl.Error(LangHelper.GetLocalizedString(obj), Tokens.PreviewMessage);
    }

    private void UCA2_AcceptingEvent(int obj)
    {
        AmountPaid += obj;
        if (AmountPaid >= PayAfterData.Amount)
        {
            Log.Info($"订单 {PayAfterData.order.ToString()}投币完成：总金额{PayAfterData.Amount} 总投币{AmountPaid} ");
            _ = PayPrint();
        }
    }

    internal async Task PayPrint()
    {
        var pOrder = PayAfterData.order;
        if (pOrder is not Order order)
        {
            return;
        }
        order.device_id = Settings.Default.DeviceId;
        //foreach (var item in GlobalFilePages.FilePages)
        //{
        //    order.pages.Add(item.Id);
        //    order.file_ids.Add(item.FileId);
        //}

        var url = $"/{Settings.Default.API_Route}/windows/payPrint";
        var postData = order;
        try
        {
            while (true)
            {
                var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(
                url,
                postData);
                if (result?.code == 200)
                {
                    _tokenSource.Cancel();
                    AmountPaid = 0;
                    var payAfter = result.data;
                    order.order_id = payAfter.Id;
                    PayAfterData.Id = payAfter.Id;
                    PayAfterData.Image = payAfter.Image;
                    PayAfterData.Amount = order.amount;
                    PayAfterData.order = order;
                    break;
                    // 触发操作
                    //GoOrderIndex?.Invoke(this, new MyEventArgs("支付"));
                }
                else
                {
                    Growl.Warning(string.IsNullOrEmpty(result?.message) ? LangHelper.GetLocalizedString("PaymentConfigFailed") : result.message, Tokens.PreviewMessage);
                    await Task.Delay(1000);
                    continue;
                }
            }

        }
        catch (Exception ex)
        {
            Log.Error("PayPrint", ex);
            Growl.Warning(ex.Message, Tokens.PreviewMessage);
        }

    }
}