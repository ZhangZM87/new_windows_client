using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Newtonsoft.Json;
using Printer.Config;
using PrinterCommon.Enum;
using PrinterCommon.Models.DbModel;
using PrinterUtility.Db;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Printer.Service;

internal class CloudPrinterService(IFreeSql dbContext) : BaseServiceAsync<CloudPrinter, int>(dbContext)
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(CloudPrinterService));
    private readonly PipeClient pipeClient = PipeClientConfig.Client;

    //保存打印机
    public async Task<int> Insert(CloudPrinter cloudPrinter)
    {
        // 根据 deviceId 查找是否已存在该设备
        var existingPrinter = await GetById(cloudPrinter.DeviceId);

        if (existingPrinter != null)
        {
            // 更新现有的记录
            existingPrinter.PrinterName = cloudPrinter.PrinterName;
            existingPrinter.DeviceName = cloudPrinter.DeviceName;
            existingPrinter.DeviceSN = cloudPrinter.DeviceSN;
            // 更新其他需要更新的字段...
            return await DbContext.Update<CloudPrinter>()
                .Set(x => x.PrinterName, existingPrinter.PrinterName)
                .Set(x => x.DeviceName, existingPrinter.DeviceName)
                .Set(x => x.DeviceSN, existingPrinter.DeviceSN)
                .Where(x => x.DeviceId == cloudPrinter.DeviceId)
                .ExecuteAffrowsAsync();
        }
        else
        {
            // 插入新的记录
            return await Create(cloudPrinter);
        }

    }


    public async Task<CloudPrinter> GetById(long deviceId)
    {
        return await DbContext.Select<CloudPrinter>().Where(p => p.DeviceId == deviceId).FirstAsync();
    }

    /// <summary>
    ///     更新失败状态
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="printerName"></param>
    /// <param name="failStatus"></param>
    /// <param name="driver"></param>
    /// <param name="mibEnable"></param>
    /// <param name="description"></param>
    /// <returns></returns>
    public async Task<int> UpdateFailStatus(
        long deviceId,
        string printerName,
        List<string> failStatus,
        PrinterDriver driver,
        bool enableFailoverPrinter,
        string failoverPrinter,
         string ip,
         int mibEnable = 0,
        string description = null,
        bool enableDeviceStatusRecovery = false
    )
    {
        if (failStatus == null) return 0;

        try
        {
            var oldName = await this.DbContext.Select<CloudPrinter>().Where(x => x.DeviceId == deviceId).FirstAsync(x => x.PrinterName);

            var status = JsonConvert.SerializeObject(failStatus);

            // 使用 FreeSql 进行更新操作
            var affectedRows = await this.DbContext.Update<CloudPrinter>()
                .Set(a => a.FailStatus, status)
                .Set(a => a.MibEnable, mibEnable)
                .Set(a => a.PrinterDriver, driver)
                .Set(a => a.Description, description)
                .Set(a => a.PrinterName, printerName)
                .Set(a => a.EnableFailoverPrinter, enableFailoverPrinter)
                .Set(a => a.FailoverPrinter, failoverPrinter)
                .Set(a => a.Ip, ip)
                .Set(a => a.EnableDeviceStatusRecovery, enableDeviceStatusRecovery)
                .Where(a => a.DeviceId == deviceId)
                .ExecuteAffrowsAsync();
            pipeClient.SendMessage(PipeNames.Printer, new PrinterSettingChanged() { DeviceId = deviceId, PrinterName = printerName, OldName = oldName, Ip = ip });
            return affectedRows; // 返回受影响的行数
        }
        catch (Exception ex)
        {
            Log.Error("UpdateFailStatus", ex);
        }

        return 0;
    }


    public async Task<int> UpdatePrinterNameById(long deviceId, string printerName)
    {
        try
        {
            // 使用 FreeSql 的异步更新方法
            var affectedRows = await DbContext.Update<CloudPrinter>()
                .Set(a => a.PrinterName, printerName) // 设置要更新的字段
                .Where(a => a.DeviceId == deviceId) // 根据 DeviceId 进行条件筛选
                .ExecuteAffrowsAsync(); // 执行异步更新并返回受影响的行数

            return affectedRows;
        }
        catch (Exception ex)
        {
            Log.Error("UpdatePrinterNameAsync", ex);
        }

        return 0;
    }

}