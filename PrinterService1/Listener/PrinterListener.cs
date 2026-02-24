using Autofac;
using log4net;
using PrinterCommon.Models.DbModel;
using PrinterService.Config;
using PrinterService.Interfaces;
using PrinterService.Jobs;
using PrinterService.Services;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using TaskStatus = PrinterCommon.Models.DbModel.TaskStatus;

namespace PrinterService.Listener;

public class PrinterListener : IPrintJobLogInterface
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterListener));
    private static readonly PrinterJobService JobService = AutofacConfig.Container?.Resolve<PrinterJobService>();
    private static readonly PrintWinJobService winJobService = AutofacConfig.Container?.Resolve<PrintWinJobService>();
    private static readonly FileValiderService FileValider = AutofacConfig.Container?.Resolve<FileValiderService>();
    private static readonly PrinterQueueService PrinterQueueService = AutofacConfig.Container?.Resolve<PrinterQueueService>();
    private static readonly ConcurrentDictionary<string, int> FileValiderDictionary = new();

    /// <summary>
    ///     推送打印队列
    /// </summary>
    public static async Task PutJobsToPrinterAsync()
    {
        // 查询打印任务状态为3的任务
        var printJobsList = await JobService.GetCurrentDayWaitJobsByDict();

        if (printJobsList.Count == 0) return;

        //string id = JobsQueue.DequeueItems();

        var task = printJobsList.Select(async x =>
        {
            var printJobs = x.Value;
            if (PrintJobCancelService.IsCanceled(printJobs.Id))
            {
                // 打印任务取消
                return;
            }

            printJobs.Status = 2;
            Log.Info($"准备开始打印文件 printJobs.JobSetting.Type {printJobs.JobSetting.Type} print Jobs{printJobs?.Id}");
            var res = await JobService.UpdateJobStatus(printJobs);
            if (res <= 0) return;

            if (!FileValider.Valid(printJobs.LocalPath, out var message))
            {
                printJobs.TaskStatus = TaskStatus.Exception;
                printJobs.Information = message;
                NamedPipeService.UpdatePendingPrintTask(printJobs);
                if (!FileValiderDictionary.TryGetValue(printJobs.Id, out var value))
                {
                    FileValiderDictionary.TryAdd(printJobs.Id, 1);
                    // 文件验证失败 重新下载一次
                    _ = WaitOrderListener.DownLoadPrintFile(printJobs);
                    // 异常文件一样去打印，一部分文件读取异常，但是可以进行打印
                    return;
                }
            }

            if (await PrinterQueueService.Insert(printJobs) <= 0)
            {
                // 阻止多次重复打印
                return;
            }
            #region 准备开始打印文件

            printJobs.TaskStatus = TaskStatus.BeginPrint;
            printJobs.Information = $"本地文件 {printJobs.LocalPath}";
            NamedPipeService.UpdatePendingPrintTask(printJobs);
            #endregion

            var winJobs = await winJobService.GetByOrderIdListAsync(printJobs.Id);

            foreach (var item in winJobs)
            {
                var printJob = new PrintWinOrderJob(item, printJobs);
                if (await printJob.StatPrint())
                {
                    continue;
                }
                break;
            }
        }).ToList();

        await Task.WhenAll(task);
    }




    private static bool IsValidPageRange(string pageRange, int totalPages)
    {
        if (string.IsNullOrEmpty(pageRange))
            return true;

        string[] ranges = pageRange.Split(',');

        foreach (var range in ranges)
        {
            string[] bounds = range.Split('-');

            if (bounds.Length == 1) // 单页情况，如 "2"
            {
                if (!int.TryParse(bounds[0], out int page) || page < 1 || page > totalPages)
                    return false;
            }
            else if (bounds.Length == 2) // 范围情况，如 "1-3"
            {
                if (!int.TryParse(bounds[0], out int start) || !int.TryParse(bounds[1], out int end))
                    return false;

                if (start < 1 || end > totalPages || start > end)
                    return false;
            }
            else // 格式错误
            {
                return false;
            }
        }

        return true;
    }


    private static async Task WaitFileDown(PrintJobs printJob)
    {
        var currentTime = DateTime.Now;
        var timeDifference = currentTime - printJob.CreateTime;
        if (timeDifference?.TotalMinutes > 3)
        {
            printJob.Status = 4;
            await JobService.UpdateJobStatus(printJob);
        }
    }
}