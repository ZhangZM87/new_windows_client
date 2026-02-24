using PrinterCommon.Constant;
using PrinterScreen.Properties;
using PrinterUtility.Config;

namespace PrinterScreen.Config
{
    internal class XmlPropertiesConfig : IInitialize
    {
        void IInitialize.Initialize()
        {
            var xmlConfig = new XmlConfig();
            Settings.Default.DeviceId = xmlConfig.Read("DeviceId");
            Settings.Default.API_URL = xmlConfig.Read("API_URL");
#if DEBUG
            //Settings.Default.API_URL = "https://devapi.jingzaowu.cn";
#endif
            if (bool.TryParse(xmlConfig.Read(SettingConstant.PLUGIN_QUEUE_SHOW), out var queueShow))
            {
                Properties.Settings.Default.Queue_Show = queueShow;
            }
            else
            {
                Properties.Settings.Default.Queue_Show = true;
            }
            Settings.Default.Password = xmlConfig.Read("Password");
            var qrType = xmlConfig.Read("QrType");
            Settings.Default.QrType = qrType;
            Settings.Default.Save();
        }

        int IOrder.Order()
        {
            return 999;
        }
    }
}