using log4net;
using PrinterCommon.Constant;
using PrinterService.Properties;
using PrinterUtility.Config;
using System;
using System.IO;

namespace PrinterService.Config;

internal class XmlConfiguration : IInitialize
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(XmlConfiguration));
    void IInitialize.Initialize()
    {
        try
        {
            var xmlConfig = new XmlConfig();
            var deviceSn = xmlConfig.Read("DeviceSn");
            var defaultDbFilePath = xmlConfig.Read("DbFilePath");

            if (!string.IsNullOrEmpty(deviceSn)) Settings.Default.DeviceSn = deviceSn;
            // 配置文件数据库有可能未保存成功
            if (string.IsNullOrEmpty(defaultDbFilePath))
            {
                var folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                defaultDbFilePath = Path.Combine(folderPath, @"Printer", @"Database", "PrinterDb.db");
            }

            Settings.Default.DbFilePath = defaultDbFilePath;

            var defaultApiUrl = xmlConfig.Read("API_URL");
            if (!string.IsNullOrEmpty(defaultApiUrl)) Settings.Default.API_URL = defaultApiUrl;

            var autoReBoot = xmlConfig.Read(SettingConstant.AUTO_REBOOT);
            if (!string.IsNullOrEmpty(autoReBoot))
            {
                Settings.Default.AutoReBoot = bool.TryParse(autoReBoot, out var reboot) && reboot;
            }

            var useAdobe = xmlConfig.Read(SettingConstant.UseAdobe);
            if (!string.IsNullOrEmpty(useAdobe))
            {
                Settings.Default.UseAdobe = bool.TryParse(useAdobe, out var adobe) && adobe;
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }

        Settings.Default.Save();
    }

    int IOrder.Order()
    {
        return 999;
    }
}