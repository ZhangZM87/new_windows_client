using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterUtility.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Threading.Tasks;
using Settings = PrinterService.Properties.Settings;

namespace PrinterService.Services;

public class CloudPrinterService(IFreeSql dbContext)
    : BaseServiceAsync<CloudPrinter, int>(dbContext)
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(CloudPrinterService));

    public async Task<CloudPrinter> Parse(PrintQueue data, CloudPrinter printer, List<string> pageSize = null,
        List<string> mediaType = null, List<string> bins = null)
    {
        var res = PrintSpoolerService.PrinterStatus(data.Name);
        var spoolPrinter = PrintSpoolerService.GetPrinterStatusMessage(res);
        var result = printer;
        printer.PrinterName = data.Name;
        printer.IsTonerLow = Convert.ToInt32(data.IsTonerLow) + Convert.ToInt32(spoolPrinter.IsTonerLow);
        printer.IsDoorOpened = Convert.ToInt32(data.IsDoorOpened) + Convert.ToInt32(spoolPrinter.IsDoorOpened);
        printer.IsBidiEnabled = Convert.ToInt32(data.IsBidiEnabled) + Convert.ToInt32(spoolPrinter.IsBidiEnabled);
        printer.IsInError = Convert.ToInt32(data.IsInError) + Convert.ToInt32(spoolPrinter.IsInError);
        printer.IsIoActive = Convert.ToInt32(data.IsIOActive) + Convert.ToInt32(spoolPrinter.IsIoActive);
        printer.IsOutOfPaper = Convert.ToInt32(data.IsOutOfPaper) + Convert.ToInt32(spoolPrinter.IsOutOfPaper);
        //IsOffline = Convert.ToInt32(data.IsOffline) + Convert.ToInt32(spoolPrinter.IsOffline),
        printer.IsPaperJammed = Convert.ToInt32(data.IsPaperJammed) + Convert.ToInt32(spoolPrinter.IsPaperJammed);
        printer.IsPaused = Convert.ToInt32(data.IsPaused) + Convert.ToInt32(spoolPrinter.IsPaused);
        printer.IsWarmingUp = Convert.ToInt32(data.IsWarmingUp) + Convert.ToInt32(spoolPrinter.IsWarmingUp);
        printer.IsManualFeedRequired = Convert.ToInt32(data.IsManualFeedRequired) +
                Convert.ToInt32(spoolPrinter.IsManualFeedRequired);
        printer.IsServerUnknown = Convert.ToInt32(data.IsServerUnknown) + Convert.ToInt32(spoolPrinter.IsServerUnknown);
        printer.PrinterStatus = 1;
        printer.ErrorMsg = PrinterStatusMsg(data) + "," + spoolPrinter.ErrorMsg;
        //if (deviceId > 0) result.DeviceId = deviceId;
        if (pageSize != null) printer.PageSize = pageSize;
        if (mediaType != null) printer.MediaType = mediaType;
        if (bins != null) printer.Bins = bins;
        var cloudPrinterModel = await GetByDeviceIdAsync(printer.DeviceId);
        var failStatus = cloudPrinterModel == null || cloudPrinterModel.FailStatus == null
            ? null
            : JsonConvert.DeserializeObject<List<string>>(cloudPrinterModel.FailStatus);
        //if (failStatus != null && failStatus.Contains("IsInError"))
        //{
        //    result.IsInError = 0;
        //    result.IsCoverOpen = 0;
        //}
        //if (failStatus != null && failStatus.Contains("IsOffline"))
        //{
        //    result.IsOffline = 0;
        //}
        if (failStatus != null && failStatus.Contains("IsPaperJammed")) result.IsPaperJammed = 0;
        if (failStatus != null && failStatus.Contains("IsTonerLow")) result.IsTonerLow = 0;
        if (failStatus != null && failStatus.Contains("IsManualFeedRequired"))
        {
            result.IsOutOfPaper = 0;
            result.IsManualFeedRequired = 0;
        }

        var code = result.IsTonerLow + result.IsDoorOpened + result.IsInError + result.IsIoActive +
                   result.IsOutOfPaper + result.IsOffline + result.IsPaperJammed + result.IsPaused +
                   result.IsManualFeedRequired;
        if (code > 0) result.PrinterStatus = 0;
        if (failStatus != null && failStatus.Contains("Fault"))
        {
            result.IsInError = 0;
            result.IsOffline = 0;
            result.IsPaperJammed = 0;
            result.IsTonerLow = 0;
            result.IsOutOfPaper = 0;
            result.IsManualFeedRequired = 0;
            result.PrinterStatus = 1;
            result.IsCoverOpen = 0;
            result.ErrorMsg = "";
        }

        result.ErrorMsg = result.ErrorMsg.Replace("None,", "").Replace("None", "");
        try
        {
            if (await UpdateCloudPrinter(result) > 0) return result;
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }

        return null;
    }

    private string PrinterStatusMsg(PrintQueue data)
    {
        var msg = new List<string>();
        if (data.IsTonerLow) msg.Add("打印机缺墨");
        if (data.IsDoorOpened) msg.Add("打印机门打开");
        if (data.IsInError) msg.Add("出错状态");
        if (data.IsIOActive) msg.Add("收发数据或信号");
        if (data.IsManualFeedRequired) msg.Add("打印机缺纸");
        if (data.IsWaiting) msg.Add("脱机");
        if (data.IsPaperJammed) msg.Add("卡纸");
        if (data.IsPaused) msg.Add("已暂停");
        if (data.IsPrinting) msg.Add("正在打印");
        if (data.IsProcessing) msg.Add("正在处理打印");
        if (data.IsWaiting) msg.Add("准备");
        msg.Add(data.QueueStatus.ToString());
        return string.Join(",", msg);
    }


    /// <summary>
    ///     本地更新打印机状态
    /// </summary>
    /// <param name="cloudPrinter"></param>
    /// <returns></returns>
    public async Task<int> UpdateCloudPrinter(CloudPrinter cloudPrinter)
    {
        try
        {
            Log.Info("更新本地打印机状态-----------------------begin");
            //var lastStatusTime = DateTime.Now;

            // 使用 FreeSql 进行更新操作
            var updateCount = await DbContext
                .Update<CloudPrinter>()
                .Set(a => a.PrinterStatus, cloudPrinter.PrinterStatus)
                .Set(a => a.ErrorMsg, cloudPrinter.ErrorMsg)
                .Set(a => a.IsTonerLow, cloudPrinter.IsTonerLow)
                .Set(a => a.IsBidiEnabled, cloudPrinter.IsBidiEnabled)
                .Set(a => a.IsDoorOpened, cloudPrinter.IsDoorOpened)
                .Set(a => a.IsInError, cloudPrinter.IsInError)
                .Set(a => a.IsIoActive, cloudPrinter.IsIoActive)
                .Set(a => a.IsCoverOpen, cloudPrinter.IsCoverOpen)
                .Set(a => a.IsOutOfPaper, cloudPrinter.IsOutOfPaper)
                .Set(a => a.IsOffline, cloudPrinter.IsOffline)
                .Set(a => a.IsPaperJammed, cloudPrinter.IsPaperJammed)
                .Set(a => a.IsPaused, cloudPrinter.IsPaused)
                .Set(a => a.IsWarmingUp, cloudPrinter.IsWarmingUp)
                //.Set(a => a.LastStatusTime, lastStatusTime)
                .Where(a => a.PrinterName == cloudPrinter.PrinterName)
                .ExecuteAffrowsAsync();  // 执行更新并返回受影响的行数

            Log.Info("更新本地打印机状态-----------------------end");
            return updateCount;
        }
        catch (Exception ex)
        {
            Log.Info("更新本地打印机状态-----------------------err", ex);
        }

        return 0;
    }

    //打印机
    public async Task<List<long>> GetDeviceIdByPrinterName(string printerName)
    {
        try
        {
            return await DbContext.Select<CloudPrinter>().Where(x => x.PrinterName == printerName && x.DeviceSN == Properties.Settings.Default.DeviceSn).ToListAsync(x=>x.DeviceId);
        }
        catch (Exception ex)
        {
            Log.Error("GetByPrinterName", ex);
        }

        return [];
    }

    /// <summary>
    ///     获取本地已配置云端打印机
    /// </summary>
    /// <returns></returns>
    public async Task<List<CloudPrinter>> ListCloudPrinters()
    {
        var list = new List<CloudPrinter>();
        try
        {
            list = await dbContext.Select<CloudPrinter>().Where(x => x.DeviceSN == Settings.Default.DeviceSn
            && !string.IsNullOrEmpty(x.PrinterName)
            ).ToListAsync();

            var url = "/api/cloud/win/getDeviceList";
            var postData = new { sn = Settings.Default.DeviceSn }; // 替换为实际的POST数据对象

            var result = await CurlClient.PostAsync<ResultVo<List<Device>>>(url, postData);
            if (result?.data != null)
            {
                var ids = result.data.Select(c => c.Id).ToList();
                return list.Where(c => ids.Contains(c.DeviceId)).ToList();
            }
        }
        catch (Exception ex)
        {
            Log.Error("ListCloudPrinters", ex);
        }

        return list;
    }

    /// <summary>
    ///     删除本地打印机
    /// </summary>
    /// <returns></returns>
    public async Task<int> DeleteByDeviceId(long deviceId)
    {

        try
        {
            return await dbContext.Delete<CloudPrinter>().Where(x => x.DeviceId == deviceId).ExecuteAffrowsAsync();
        }
        catch (Exception ex)
        {
            Log.Error("ListCloudPrinters", ex);
        }

        return -1;
    }

    internal async Task<CloudPrinter> GetByDeviceIdAsync(long deviceId)
    {
        try
        {
            var printerName = await DbContext
                .Select<CloudPrinter>()
                .Where(x => x.DeviceId == deviceId)
                .ToOneAsync();

            return printerName;
        }
        catch (Exception ex)
        {
            Log.Error("GetNameByIdAsync", ex);
        }

        return null;
    }

    internal async Task<string> GetNameByDeviceIdAsync(long deviceId)
    {
        try
        {
            var printerName = await DbContext
                .Select<CloudPrinter>()
                .Where(x => x.DeviceId == deviceId)
                .ToOneAsync(x => x.DeviceName);

            return printerName;
        }
        catch (Exception ex)
        {
            Log.Error("GetNameByDeviceIdAsync", ex);
        }

        return string.Empty;
    }

    internal async Task<string> GetPrinterNameByDeviceIdAsync(long deviceId)
    {
        try
        {
            var printerName = await DbContext
                .Select<CloudPrinter>()
                .Where(x => x.DeviceId == deviceId)
                .ToOneAsync(x => x.PrinterName);

            return printerName;
        }
        catch (Exception ex)
        {
            Log.Error("GetPrinterNameByDeviceIdAsync", ex);
        }

        return string.Empty;
    }

}