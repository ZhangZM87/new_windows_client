using System;
using log4net;
using Printer.Properties;
using PrinterCommon.Models.Vo;

namespace Printer.Service;

internal class ClientConfigService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(ClientConfigService));

    internal static async void UpdatePassword(string password = null, string cashierPassword = null)
    {
        try
        {
            var url = "/api/windows/updateDevice";
            var postData = new { sn = Settings.Default.DeviceSn, password, cashier_password = cashierPassword };
            _ = await CurlClient.PostAsync<ResultSuccess>(url, postData);
        }
        catch (Exception exception)
        {
            Log.Error($"UpdatePassword 更新密码失败{exception}");
        }
    }
}