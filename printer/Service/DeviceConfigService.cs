using log4net;
using Printer.Tools;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using System;
using System.Threading.Tasks;
using Settings = Printer.Properties.Settings;

namespace Printer.Service;

internal class DeviceConfigService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(DeviceConfigService));

    public static async Task<bool> UpdateDeviceConfig(long deviceId, DeviceConfig formData)
    {
        var url = "/api/cloud/win/devPrinter";
        var postData = new { sn = Settings.Default.DeviceSn, device_id = deviceId, deviceConfig = formData };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<Device>>(url, postData);
            if (result is { code: 200 }) return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }

        return false;
    }


    public static async Task<bool> SetDeviceToRicoh(long deviceId, bool isRicoh)
    {

        var url = "/api/windows/setDeviceToRicoh";
        var postData = new { device_id = deviceId, status = isRicoh };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<object>>(url, postData);
            if (result is { code: 200 }) return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }

        return false;
    }

    public static async Task<bool> UpdateDeviceVersion()
    {
        var url = "/api/cloud/win/updateVersion";
        var postData = new { sn = Settings.Default.DeviceSn, version = AssemblyUtil.GetCurrentVersion()?.ToString() };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<object>>(url, postData);
            if (result is { code: 200 }) return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }

        return false;
    }
}