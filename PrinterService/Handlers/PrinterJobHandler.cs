using Autofac;
using log4net;
using MediatR;
using Polly;
using Polly.Retry;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Interfaces;
using PrinterService.Listener;
using PrinterService.MediatR.Notification;
using PrinterService.MediatR.Request;
using PrinterService.Properties;
using PrinterService.Services;
using PrinterUtility.Mib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskStatus = PrinterCommon.Models.DbModel.TaskStatus;
namespace PrinterService.Handlers
{
    internal class PrinterJobHandler : INotificationHandler<JobAddedNotification>
        , INotificationHandler<PrintJobRemoveNotification>
        , INotificationHandler<PrintExceptionNotofication>
        , INotificationHandler<PrintIdleNotofication>
        , IPrintJobLogInterface
        , IRequestHandler<DeletePrintJobRequest>
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterJobHandler));
        private readonly PrinterJobService printerJobService = AutofacConfig.Container.Resolve<PrinterJobService>();
        private readonly PrintWinJobService winJobService = AutofacConfig.Container.Resolve<PrintWinJobService>();
        private static readonly PrinterJobsSyncListener SyncListener = AutofacConfig.Container.Resolve<PrinterJobsSyncListener>();
        private static readonly NewPrintJobRemoveListener RemoveListener = AutofacConfig.Container.Resolve<NewPrintJobRemoveListener>();
        private static readonly DeviceStatusListener DeviceStatusListener = AutofacConfig.Container.Resolve<DeviceStatusListener>();
        private static readonly PrintFailoverService PrintFailoverService = AutofacConfig.Container.Resolve<PrintFailoverService>();
        private static readonly PrinterJobsSyncListener printerJobsSyncListener = AutofacConfig.Container.Resolve<PrinterJobsSyncListener>();
        private static IMediator mediator = ServiceLocator.GetService<IMediator>();
        private static HashSet<string> printers;

        public static Dictionary<string, HashSet<string>> exceptionJobs = new();

        /// <summary>
        /// 重试策略：每 5 秒重试一次，并记录异常
        /// </summary>
        private static readonly AsyncRetryPolicy _retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryForeverAsync(
                sleepDurationProvider: _ => TimeSpan.FromSeconds(5),
                onRetryAsync: async (exception, retryCount, context) =>
                {
                    Log.Error($"""
                ❗打印重试中...
                    ▶ 异常类型: {exception.GetType().Name}
                    ▶ 异常信息: {exception.Message}
                    ▶ 异常方法: {exception.TargetSite}
                    ▶ 异常堆栈: {exception.StackTrace}
                """);
                    await Task.CompletedTask;
                });
        public async Task Handle(JobAddedNotification notification, CancellationToken cancellationToken)
        {
            await _retryPolicy.ExecuteAsync(async () =>
            {
                await printerJobService.UpdateJobId(notification);
                await winJobService.UpdateJobId(notification);
            });
        }

        public async Task Handle(PrintJobRemoveNotification notification, CancellationToken cancellationToken)
        {
            if (DeviceStatusListener.IsWithPage(notification.PrinterName))
            {
                if (printers == null)
                {
                    printers = [notification.PrinterName];
                    _ = RunPrintJobStatusWithPage();
                }
                printers.Add(notification.PrinterName);
            }
            else
            {
                await JobFinish(new PrintedNotification() { Document = notification.Document, PrinterName = notification.PrinterName, JobId = notification.JobId });
            }
        }

        public async Task Handle(PrintExceptionNotofication notification, CancellationToken cancellationToken)
        {
            var printJobs = await printerJobService.GetPrintingJobByIdsAsync(notification.PrinterName, notification.Ids);
            if (printJobs.Count > 0)
            {
                foreach (var printJob in printJobs)
                {
                    printJob.TaskStatus = TaskStatus.Exception;
                    printJob.Information = notification.ErrorMessage;
                    NamedPipeService.UpdatePendingPrintTask(printJob);
                }
            }

        }

        private async Task JobFinish(PrintedNotification notification)
        {
            try
            {
                Log.Info($"打印完成开始执行已完成操作Document {notification.Document}JobId {notification.JobId}PrinterName {notification.PrinterName}");
                await mediator.Publish(notification);
                await _retryPolicy.ExecuteAsync(async () =>
                {
                    await winJobService.PrintedTop(notification);
                    if (await winJobService.AllJobCompleted(notification.Document) || await printerJobService.AllJobCompleted(notification.Document))
                    {
                        RemoveListener.UnRegisterHandler(notification.Document);

                        // 取消打印任务状态监听
                        //PrintJobStatusChangeListener.UnRegisterHandler(jobId);
                        var _printJob = await printerJobService.GetByIdAsync(notification.Document);
                        if (_printJob != null)
                        {
       
                            if (RemoveListener.IsEmpty)
                            {
                                #region
                                await NamedPipeService.AllJobCompleted(_printJob.DeviceId);
                                #endregion
                            }
                            if (!string.IsNullOrEmpty(_printJob.JobSetting.Extend?.OrderNumber))
                            {
                                _ = mediator.Send(new EndRecordOrderRequest() { OrderJobId = _printJob.JobSetting.Extend?.OrderNumber });
                            }
                            if (exceptionJobs.TryGetValue(notification.PrinterName, out var values) && values.Contains(_printJob.Id))
                            {
                                var result = await printerJobService.SubmitStatus<ResultSuccess>([new PrinterCommon.Models.DbModel.JobsStatus() { JobId = _printJob.Id, Msg = "", Status = "0" }]);
                                if (result is not { code: 200 })
                                {
                                    printerJobsSyncListener.RegisterJob(_printJob.Id);
                                }
                            }
                            else
                            {
                                #region 打印完成
                                _printJob.TaskStatus = TaskStatus.Printed;
                                _printJob.Information = LangHelper.GetLocalizedString(nameof(Lang.TaskStatus_Printed));
                                _printJob.Status = 1;
                                NamedPipeService.UpdatePendingPrintTask(_printJob);
                                #endregion
                                if (!await printerJobService.UpdateStatusEndPrint(_printJob.Id))
                                {
                                    SyncListener.RegisterJob(_printJob.Id);
                                }
                            }
                        }
                        else
                        {
                            Log.Error($"JobFinish 未找到任务 Id {notification.Document}");
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Log.Error($"JobFinish {ex}");
            }



        }
        private async Task RunPrintJobStatusWithPage()
        {
            while (true)
            {
                try
                {
                    foreach (var printer in printers)
                    {
                        if (DeviceStatusListener.DeviceIps.TryGetValue(printer, out var ip))
                        {
                            if (MibInfos.GetPrintedPage(ip, out long page))
                            {
                                var list = PrintFailoverService.GetJobFinishPage(printer, page);
                                foreach (var job in list)
                                {
                                    await JobFinish(new PrintedNotification() { Document = job.OrderJobId, PrinterName = printer });
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Log.Error($"RunPrintJobStatusWithPage{ex}");
                }
                finally
                {
                    await Task.Delay(5000);
                }

            }
        }

        public async Task Handle(DeletePrintJobRequest request, CancellationToken cancellationToken)
        {
            if (exceptionJobs.TryGetValue(request.PrinteName, out var value))
            {
                foreach (var item in request.Ids)
                {
                    value.Add(item);
                }
            }
            else
            {
                var hashset = new HashSet<string>();
                foreach (var item in request.Ids)
                {
                    hashset.Add(item);
                }
                exceptionJobs.Add(request.PrinteName, hashset);

            }
            var printJobs = await printerJobService.GetByIdsAsync(request.Ids);
            var jobs = await winJobService.GetPrintingByOrderIds(request.PrinteName, request.Ids);
            var jobIds = jobs.Select(job => job.JobId).Where(x => x > 0).ToArray();
            WinPrintJobService.DeletePrintJobs(request.PrinteName, jobIds);
            foreach (var printJob in printJobs)
            {
                printJob.Status = 0;
                printJob.TaskStatus = TaskStatus.Exception;
                printJob.Information = LangHelper.GetLocalizedString("PaperJamCancelTask");
                NamedPipeService.UpdatePendingPrintTask(printJob);
            }

        }

        public async Task Handle(PrintIdleNotofication notification, CancellationToken cancellationToken)
        {
            if (exceptionJobs.TryGetValue(notification.PrinterName, out var value))
            {
                var printJobs = await printerJobService.GetByIdsAsync(value);
                foreach (var printJob in printJobs)
                {
                    printJob.TaskStatus = TaskStatus.PrintFail;
                    printJob.Information = LangHelper.GetLocalizedString("PaperJamIdelTask");
                    NamedPipeService.UpdatePendingPrintTask(printJob);
                    //value.Remove(printJob.Id);
                }
            }
        }
    }
}
