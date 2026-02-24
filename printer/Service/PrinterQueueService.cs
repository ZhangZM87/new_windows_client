using PrinterCommon.Models.DbModel;
using PrinterUtility.Db;
using System;
using System.Threading.Tasks;

namespace Printer.Service;

public class PrinterQueueService(IFreeSql dbContext) : BaseServiceAsync<PrinterQueue, long>(dbContext)
{
    internal async Task Initialize()
    {
        var today = DateTime.Today;

        // 删除创建时间在今天之前的数据
        await DbContext.Delete<PrinterQueue>()
             .Where(x => !x.CreateTime.HasValue || x.CreateTime.Value < today)
            .ExecuteAffrowsAsync();

        // 更新今天创建的数据的 isDeleted 字段为 1
        await DbContext.Update<PrinterQueue>()
            .Set(x => x.Deleted, true)
            .Where(x => x.CreateTime.HasValue && x.CreateTime.Value >= today)
            .ExecuteAffrowsAsync();
    }
}