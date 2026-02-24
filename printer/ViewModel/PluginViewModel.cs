using CommunityToolkit.Mvvm.Input;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using Newtonsoft.Json;
using Printer.Library;
using PrinterCommon.Constant;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Printer.ViewModel
{
    internal class PluginViewModel : ViewModelBase
    {
        private List<string> payModes = new();

        public string PluginScreenImagePath { get; set; }
        public string XmlConfigName { get; set; } = "feeder.xml";
        private bool _facePaymentEnabled;
        public bool FacePaymentEnabled { get => _facePaymentEnabled; set => SetProperty(ref _facePaymentEnabled, value, nameof(FacePaymentEnabled)); }

        private bool _weChatPayEnable;
        public bool WeChatPayEnable { get => _weChatPayEnable; set => SetProperty(ref _weChatPayEnable, value, nameof(WeChatPayEnable)); }


        private bool _alipayEnable;
        public bool AlipayEnable { get => _alipayEnable; set => SetProperty(ref _alipayEnable, value, nameof(AlipayEnable)); }


        private bool _icCardEnable;
        public bool IcCardEnable { get => _icCardEnable; set => SetProperty(ref _icCardEnable, value, nameof(IcCardEnable)); }


        private bool _coinEnable;
        public bool CoinEnable { get => _coinEnable; set => SetProperty(ref _coinEnable, value, nameof(CoinEnable)); }


        private bool _qRPhPaymentSystem;
        public bool QRPhPaymentSystem { get => _qRPhPaymentSystem; set => SetProperty(ref _qRPhPaymentSystem, value, nameof(QRPhPaymentSystem)); }


        public PluginViewModel()
        {

        }

        public ICommand PayModeChangedCommand { get; set; }

        public void InitPayModes()
        {
            var xmlConfig = new XmlConfig();
            var paymModes = xmlConfig.Read(SettingConstant.PayModes, XmlConfigName);
            if (string.IsNullOrEmpty(paymModes))
            {
                payModes = [nameof(WeChatPayEnable), nameof(AlipayEnable)];
                WeChatPayEnable = true;
                AlipayEnable = true;
                xmlConfig.Update(XmlConfigName, SettingConstant.PayModes, JsonConvert.SerializeObject(payModes));
            }
            else
            {
                payModes = JsonConvert.DeserializeObject<List<string>>(paymModes);
                WeChatPayEnable = payModes.Contains(nameof(WeChatPayEnable));
                AlipayEnable = payModes.Contains(nameof(AlipayEnable));
                IcCardEnable = payModes.Contains(nameof(IcCardEnable));
                CoinEnable = payModes.Contains(nameof(CoinEnable));
                FacePaymentEnabled = payModes.Contains(nameof(FacePaymentEnabled));
                QRPhPaymentSystem = payModes.Contains(nameof(QRPhPaymentSystem));
            }
            PayModeChangedCommand = new AsyncRelayCommand<string>(PayModeChanged);
        }

        private async Task PayModeChanged(string payMode)
        {
            // 获取当前支付方式的启用状态
            bool isChecked = GetPayModeStatus(payMode);

            // 检查是否尝试取消唯一的已启用支付方式
            if (isChecked)
            {
                payModes.Add(payMode);
            }
            else
            {
                if (payModes.Count <= 1)
                {
                    Growl.Warning(LangHelper.GetLocalizedString("PleaseSelectAtLeastOnePaymentMethod"));

                    // 反转选中项
                    ReversePayModeSelection(payMode);
                    return;
                }

                payModes.Remove(payMode);
            }

            // 更新支付方式配置文件
            var xmlConfig = new XmlConfig();
            xmlConfig.Update(XmlConfigName, SettingConstant.PayModes, JsonConvert.SerializeObject(payModes));
        }

        /// <summary>
        /// 获取支付方式的启用状态
        /// </summary>
        /// <param name="payMode">支付方式名称</param>
        /// <returns>返回支付方式的启用状态</returns>
        private bool GetPayModeStatus(string payMode)
        {
            return payMode switch
            {
                "WeChatPayEnable" => WeChatPayEnable,
                "AlipayEnable" => AlipayEnable,
                "IcCardEnable" => IcCardEnable,
                "CoinEnable" => CoinEnable,
                "QRPhPaymentSystem" => QRPhPaymentSystem,
                "FacePaymentEnabled" => FacePaymentEnabled,
                _ => false
            };
        }

        /// <summary>
        /// 反转指定支付方式的选中状态
        /// </summary>
        /// <param name="payMode">支付方式名称</param>
        private void ReversePayModeSelection(string payMode)
        {
            switch (payMode)
            {
                case "WeChatPayEnable":
                    WeChatPayEnable = !WeChatPayEnable;
                    break;
                case "AlipayEnable":
                    AlipayEnable = !AlipayEnable;
                    break;
                case "IcCardEnable":
                    IcCardEnable = !IcCardEnable;
                    break;
                case "CoinEnable":
                    CoinEnable = !CoinEnable;
                    break;
                case "QRPhPaymentSystem":
                    QRPhPaymentSystem = !QRPhPaymentSystem;
                    break;
                case "FacePaymentEnabled":
                    FacePaymentEnabled = !FacePaymentEnabled;
                    break;
                default:
                    break;
            }
        }

    }
}
