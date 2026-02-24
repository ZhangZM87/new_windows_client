using log4net;
using PrinterCommon.Models.DbModel;
using PrinterService.Interfaces;
using PrinterService.MediatR.Notification;
using PrinterUtility.Db;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace PrinterService.Services
{
    internal class PrintWinJobService(IFreeSql dbContext)
    : BaseServiceAsync<PrintWinJob, int>(dbContext), IPrintJobLogInterface
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrintWinJobService));
        public async Task<int> BatchCreate(List<PrintWinJob> jobs)
        {
            return await base.BatchCreate(jobs);
        }

        internal async Task<bool> AllJobCompleted(string document)
        {
            return !await this.DbContext.Select<PrintWinJob>()
            .Where(x => x.OrderJobId == document && !x.IsPrinted)
            .AnyAsync();
        }

        internal async Task<List<PrintWinJob>> GetByOrderIdListAsync(string id)
        {
            return await this.DbContext.Select<PrintWinJob>().Where(x => x.OrderJobId == id).ToListAsync();
        }

        internal async Task<List<PrintWinJob>> GetPrintingByOrderIds(string printerName, ICollection<string> ids)
        {
            return await this.DbContext.Select<PrintWinJob>().Where(x => ids.Contains(x.OrderJobId) && printerName.Equals(x.PrinterName)).ToListAsync();
        }

        internal async Task<List<string>> GetJobIdsByOrderIds(ICollection<string> ids)
        {
            return await this.DbContext.Select<PrintJobs>()
                .RightJoin<PrintWinJob>((l, r) => l.Id == r.OrderJobId)
                .Where(x => ids.Contains(x.OrderNo))
                .ToListAsync(y => y.Id);
        }

        internal async Task<int> PrintedTop(PrintedNotification notification)
        {
            using var unitOfWork = DbContext.CreateUnitOfWork();
            try
            {
                var d = unitOfWork.Orm.Select<PrintWinJob>().OrderBy(y => y.Id)
                     .Where(y => y.PrinterName == notification.PrinterName &&
                                 (y.JobId == notification.JobId || y.OrderJobId == notification.Document) && !y.IsPrinted)
                     .Limit(1)
                     .ToOne(y => y.Id);
                if (d == 0)
                {
                    Log.Error($"未找到待更新的打印任务。jobId {notification.JobId} Id {notification.Document} printer {notification.PrinterName}");
                    return 0;
                }

                // 执行更新
                var result = await unitOfWork.Orm.Update<PrintWinJob>()
                     .Set(x => x.IsPrinted, true)
                     .Where(x => x.Id == d)
                     .ExecuteAffrowsAsync();

                if (result > 0)
                {
                    unitOfWork.Commit();
                    Debug.WriteLine($"打印份数完成 {notification.PrinterName} {notification.Document} {notification.JobId} 任务id {d}");
                    return result;
                }
                else
                {
                    unitOfWork.Rollback();
                    throw new Exception($"打印任务更新失败，任务ID：{d}");
                }
            }
            catch (Exception ex)
            {
                unitOfWork.Rollback();
                Log.Error($"{ex}打印任务更新失败，jobId {notification.JobId} Id {notification.Document} printer {notification.PrinterName}");
                throw;
            }

        }

        internal async Task UpdateJobId(JobAddedNotification notification)
        {
            // 打印机名称不一样
            Debug.WriteLine($"{notification.Id} {notification.JobId} {notification.WinJobId} {notification.PrinterName}");
            await DbContext.Update<PrintWinJob>()
                .Set(x => x.JobId, notification.JobId)
                .Where(x => x.PrinterName == notification.PrinterName && x.Id == notification.WinJobId)
                .ExecuteAffrowsAsync();
        }

        internal async Task<int> UpdateLocalPath(string orderJobId, string localPath)
        {
            return await this.DbContext.Update<PrintWinJob>()
                .Set(x => x.LocalPath, localPath)
                .Where(x => x.OrderJobId == orderJobId)
                .ExecuteAffrowsAsync();
        }
    }
}
