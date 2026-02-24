using log4net;
using Newtonsoft.Json;
using PrinterCommon.Constant;
using PrinterFeeder.ViewModel;
using PrinterUtility.Config;
using System;
using System.Collections.Generic;

namespace PrinterFeeder.Config;

internal class DefaultConfig : IInitialize
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(DefaultConfig));
    public int Order()
    {
        return 999;
    }

    public void Initialize()
    {
        try
        {
            var xmlConfig = new XmlConfig();
            //#if DEBUG
            //        //Properties.Settings.Default.API_Route = "jfzapi";
            //        Properties.Settings.Default.DeviceId = "725030778082549760";
            //#else
            Properties.Settings.Default.DeviceId = xmlConfig.Read("DeviceId");
            Properties.Settings.Default.API_URL = xmlConfig.Read("API_URL");
            Properties.Settings.Default.RemoveAsh = xmlConfig.Read<bool>("RemoveAsh");
            //#endif
            if (bool.TryParse(xmlConfig.Read(SettingConstant.PLUGIN_QUEUE_SHOW), out var queueShow))
            {
                Properties.Settings.Default.Queue_Show = queueShow;
            }
            else
            {
                Properties.Settings.Default.Queue_Show = true;
            }
            Properties.Settings.Default.Password = xmlConfig.Read("Password");
            Properties.Settings.Default.SourceIndex = xmlConfig.Read("ScannerId");
            Properties.Settings.Default.Resolution = xmlConfig.Read("Resolution");
            Properties.Settings.Default.QrType = xmlConfig.Read("QrType");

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