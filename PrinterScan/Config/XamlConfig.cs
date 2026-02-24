using log4net;
using Newtonsoft.Json;
using PrinterCommon.Constant;
using PrinterScan.ViewModel;
using PrinterUtility.Config;
using System;
using System.Collections.Generic;

namespace PrinterScan.Config
{
    internal class XamlConfig : IInitialize
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(XamlConfig));
        public int Order()
        {
            return 999;
        }

        public void Initialize()
        {
            try
            {
                var xmlConfig = new XmlConfig();
                Properties.Settings.Default.DeviceId = xmlConfig.Read("DeviceId");
                Properties.Settings.Default.Password = xmlConfig.Read("Password");
                Properties.Settings.Default.QrType = xmlConfig.Read("QrType");
                var defaultApiUrl = xmlConfig.Read("API_URL");
                Properties.Settings.Default.RemoveAsh = xmlConfig.Read<bool>("RemoveAsh");
                if (!string.IsNullOrEmpty(defaultApiUrl)) Properties.Settings.Default.API_URL = defaultApiUrl;

                var lang = xmlConfig.Read(SettingConstant.Lang);
                Properties.Settings.Default.Lang = lang;
                if (bool.TryParse(xmlConfig.Read(SettingConstant.PLUGIN_QUEUE_SHOW), out var queueShow))
                {
                    Properties.Settings.Default.Queue_Show = queueShow;
                }
                else
                {
                    Properties.Settings.Default.Queue_Show = true;
                }
                Properties.Settings.Default.SourceIndex = xmlConfig.Read("ScannerId");
                Properties.Settings.Default.Resolution = xmlConfig.Read("Resolution");
                var modes = xmlConfig.Read(SettingConstant.PayModes);
                Properties.Settings.Default.PayModes = new System.Collections.Specialized.StringCollection();
                if (!string.IsNullOrEmpty(modes))
                {
                    var payModes = JsonConvert.DeserializeObject<string[]>(modes);

                    Properties.Settings.Default.PayModes.AddRange(payModes);
                    //Properties.Settings.Default.WeChatPayEnable = payModes.Contains("WeChatPayEnable");
                    //Properties.Settings.Default.AlipayEnable = payModes.Contains("AlipayEnable");
                    //Properties.Settings.Default.IcCardEnable = payModes.Contains("IcCardEnable");
                    //Properties.Settings.Default.CoinEnable = payModes.Contains("CoinEnable");
                    //Properties.Settings.Default.FacePaymentEnabled = payModes.Contains("FacePaymentEnabled");
                    //Properties.Settings.Default.QRPhPaymentSystem = payModes.Contains("QRPhPaymentSystem");
                }
                else
                {
                    Properties.Settings.Default.PayModes.Add("WeChatPayEnable");
                    Properties.Settings.Default.PayModes.Add("AlipayEnable");
                }
                Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }


        }
    }
}
