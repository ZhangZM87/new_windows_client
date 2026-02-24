using PrinterCommon.Models.DbModel;
using PrinterUtility.Db;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace PrinterService.Services;
public class OrderVideoService(IFreeSql dbContext)
    : BaseServiceAsync<OrderVideo, string>(dbContext)
{
    /// <summary>
    /// 录制完成订单
    /// </summary>
    /// <returns></returns>
    internal async Task<(string, List<OrderVideo>)> GetFirstUnSyncOrders()
    {
        // 第一步：查询所有符合条件的数据
        var allItems = await this.DbContext.Select<OrderVideo>()
            .Where(x => x.CreateTime.HasValue
                        && x.CreateTime.Value.Date == DateTime.Today
                        && !x.IsSync
                        && x.EndTime.HasValue
                        && !string.IsNullOrEmpty(x.OrderVideoPath)
                        )
            .ToListAsync();

        // 第二步：在内存中按 OrderVideoPath 分组，并取第一个分组
        var firstGroup = allItems.Where(x=>File.Exists(x.OrderVideoPath))
            .GroupBy(x => x.OrderVideoPath)
            .FirstOrDefault();

        if (firstGroup != null)
        {
            return (firstGroup.Key, firstGroup.ToList());
        }

        return new();
    }


    internal async Task UpdateByOrders(ICollection<string> orders)
    {
        await this.DbContext.Update<OrderVideo>()
             .Set(x => x.EndTime, DateTime.Now)
             .Where(x => orders.Contains(x.Id))
             .ExecuteAffrowsAsync();
    }

    internal async Task UpdateSyncByOrders(ICollection<string> orders)
    {
        await this.DbContext.Update<OrderVideo>()
       .Set(x => x.IsSync, true)
       .Where(x => orders.Contains(x.Id))
       .ExecuteAffrowsAsync();
    }
}
