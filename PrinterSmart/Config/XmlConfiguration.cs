using PrinterUtility.Config;
using System;
using System.IO;
using PrinterSmart.Library;
using PrinterSmart.Properties;

namespace PrinterSmart.Config
{
    internal class XmlConfiguration : IInitialize
    {
        public int Order()
        {
            return 999;
        }

        public void Initialize()
        {
            var xmlConfig = new XmlConfig();
            var deviceSn = xmlConfig.Read("DeviceSn");
            
            if (!string.IsNullOrEmpty(deviceSn)) Settings.Default.DeviceSn = deviceSn;

            var defaultApiUrl = xmlConfig.Read("API_URL");
            if (!string.IsNullOrEmpty(defaultApiUrl)) Settings.Default.API_URL = defaultApiUrl;

            //string payFreePassword = xmlConfig.Read("PayPwd");
            //Settings.Default.PayFreePassword = payFreePassword;

            Settings.Default.Save();
        }
    }
}
