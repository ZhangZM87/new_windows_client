using Autofac;
using log4net;
using Newtonsoft.Json;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Models.Vo;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PrinterService.Services;

[PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
internal class PrintJobCancelService
{
    private readonly static ILog Log = LogManager.GetLogger(typeof(PrintJobCancelService));

    private static HashSet<string> CancelIds;

    public static async Task CancelJob(object message)
    {
        try
        {
            var jobVo = JsonConvert.DeserializeObject<JobCancelVO>(message.ToString());
            if (jobVo is null || jobVo.JobIds is null) return;
            CancelIds ??= new HashSet<string>();
            foreach (var item in jobVo.JobIds)
            {
                CancelIds.Add(item);
            }

            _ = Task.Run(async () =>
            {
                try
                {
                    // todo 取消以下发打印任务
                    var printJobService = AutofacConfig.Container.Resolve<PrinterJobService>();
                    var winJobService = AutofacConfig.Container?.Resolve<PrintWinJobService>();
                    List<int> successJobs = new List<int>();
                    foreach (var item in jobVo.JobIds)
                    {
                        var printJob = await printJobService.GetByIdAsync(item);
                        if (printJob is null)
                        {
                            Log.Error($"未查询到打印任务{item}");
                            continue;
                        };
                        // 优化后代码
                        if (printJob.CreateTime?.Date != DateTime.Today)
                        {
                            Log.Error($"打印任务 {item} 非当天任务无法取消");
                            continue;
                        }
                        printJob.TaskStatus = PrinterCommon.Models.DbModel.TaskStatus.Canceled;
                        printJob.Status = 0;
                        printJob.Information = !string.IsNullOrEmpty(jobVo.Msg) ? jobVo.Msg : LangHelper.GetLocalizedString("TaskStatus_Canceled");
                        NamedPipeService.UpdatePendingPrintTask(printJob);

                        var winJobs = await winJobService.GetByOrderIdListAsync(printJob.Id);
                        var printerName = string.Empty;
                        foreach (var winJob in winJobs)
                        {
                            printerName = winJob.PrinterName;
                            if (winJob.JobId >= 0)
                            {
                                successJobs.Add(winJob.JobId);
                            }
                        }
                        if (!string.IsNullOrEmpty(printerName) && successJobs.Count > 0)
                        {
                            WinPrintJobService.DeletePrintJobs(printerName, successJobs);
                        }
                        else
                        {
                            Log.Error($"未查询到打印机{printerName}中打印任务 {successJobs.Count} 条");
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    Log.Error($"ex{ex}");
                }

            });
        }
        catch (System.Exception ex)
        {
            Log.Error($"ex{ex}");
        }
    }


    public static bool IsCanceled(string jobId)
    {
        return CancelIds is not null && CancelIds.Contains(jobId);
    }
}
