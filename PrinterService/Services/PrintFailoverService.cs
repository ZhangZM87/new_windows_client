using Autofac;
using log4net;
using MediatR;
using PrinterCommon.Models.DbModel;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Jobs;
using PrinterService.Listener;
using PrinterService.MediatR.Notification;
using PrinterUtility.Mib;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PrinterService.Services
{
    [PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
    internal class PrintFailoverService : INotificationHandler<PrintedNotification>, INotificationHandler<UnableToPrintJobNotification>, INotificationHandler<PrintGetIpNotification>
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrintFailoverService));
        private readonly PrintWinJobService winJobService = AutofacConfig.Container.Resolve<PrintWinJobService>();
        private readonly NewPrintJobRemoveListener removeListener = AutofacConfig.Container.Resolve<NewPrintJobRemoveListener>();
        /// <summary>
        /// printName : jobId-> printedCount
        /// </summary>
        private static ConcurrentDictionary<string, List<PrintJobCount>> deviceTasks = new();

        /// <summary>
        /// printName : printedCount
        /// </summary>
        private static ConcurrentDictionary<string, long> deviceCount = new ConcurrentDictionary<string, long>();
        private static bool InExecution = false;

        public async Task Handle(UnableToPrintJobNotification request, CancellationToken cancellationToken)
        {
            try
            {
                if (InExecution)
                {
                    return;
                }
                InExecution = true;
                await Task.Delay(3000);
                var printerName = request.PrinteName;
                PrinterJobService _printerJobService = AutofacConfig.Container.Resolve<PrinterJobService>();
                if (!GetAndUpdatePrintePage(printerName, out var page))
                {
                    return;
                }
                var jobs = await winJobService.GetPrintingByOrderIds(printerName, request.Ids);
                if (!deviceTasks.TryGetValue(printerName, out var printjobs))
                {
                    return;
                }

                List<int> successJobs = new List<int>();


                foreach (var item in jobs)
                {
                    var tempJob = printjobs.FirstOrDefault(x => x.WinJobId == item.Id);

                    if (tempJob != null)
                    {
                        printjobs.Remove(tempJob);
                        if (page <= tempJob.EndPage)
                        {
                            successJobs.Add(item.JobId);
                            var startPage = tempJob.EndPage - page;
                            if (startPage > tempJob.TotalPages)
                            {
                                startPage = tempJob.TotalPages;
                            }
                            var pageRange = PrinterJobService.RecalculatePrintRange(item.PageRange, startPage);
                            item.PageRange = pageRange;
                            item.PrinterName = request.UsablePrinter;
                            // todo 任务转发状态
                            await winJobService.Update(item);
                            var printJobs = await _printerJobService.GetByIdAsync(item.OrderJobId);

                            // 同步状态
                            printJobs.TaskStatus = PrinterCommon.Models.DbModel.TaskStatus.Failover;
                            printJobs.Information = $"{printerName} {LangHelper.GetLocalizedString("TaskStatus_Failover")} --> {request.UsablePrinter}\n" +
                                $"已打印{tempJob.TotalPages - startPage}页\n " +
                                $"转发打印范围{pageRange}";
                            NamedPipeService.UpdatePendingPrintTask(printJobs);

                            var printWinOrderJob = new PrintWinOrderJob(item, printJobs);
                            await printWinOrderJob.StatPrint();
                        }
                    }
                }
                WinPrintJobService.DeletePrintJobs(printerName, successJobs);

            }
            finally
            {
                InExecution = false;
            }

        }




        public Task Handle(PrintedNotification request, CancellationToken cancellationToken)
        {
            if (deviceTasks.TryGetValue(request.PrinterName, out var list))
            {
                var first = list.FirstOrDefault(x => x.OrderJobId == request.Document);
                if (first != null)
                {
                    list.Remove(first);
                }
            }
            return Task.CompletedTask;
        }

        public Task Handle(PrintGetIpNotification notification, CancellationToken cancellationToken)
        {
            if (!MibInfos.GetPrintedPage(notification.Ip, out var page))
            {
                page = 0;
            }

            deviceCount.AddOrUpdate(notification.PrinterName, _ => page, (_, oldPage) =>
            {
                return page;
            });
            return Task.CompletedTask;
        }

        private bool GetAndUpdatePrintePage(string printerName, out long page)
        {
            page = 0;
            if (!DeviceStatusListener.DeviceIps.TryGetValue(printerName, out var ip))
            {
                return false;
            }
            MibInfos.GetPrintedPage(ip, out page);
            //page = MibInfos.GetPrintedPage(ip);
            var tempPage = page;
            return deviceCount.AddOrUpdate(printerName, _ => tempPage, (_, oldPage) =>
            {
                //var diff = page - oldPage;
                //if (deviceTasks.TryGetValue(printerName, out var list))
                //{
                //    list.ForEach(x => { x.StartPage += diff; x.EndPage += diff; });
                //}
                return tempPage;
            }) >= 0;
        }

        public bool NewJob(PrintWinJob jobs)
        {
            var printerName = jobs.PrinterName;
            if (!DeviceStatusListener.DeviceIps.TryGetValue(printerName, out var ip))
            {
                return false;
            }
            MibInfos.GetPrintedPage(ip, out var page);
            deviceCount.AddOrUpdate(printerName, _ => page, (_, oldPage) =>
            {
                //var diff = page - oldPage;
                //if (deviceTasks.TryGetValue(printerName, out var list))
                //{
                //    list.ForEach(x => { x.StartPage += diff; x.EndPage += diff; });
                //}
                return page;
            });

            var jobCount = InitJobPage(jobs);
            // 线程安全地获取或创建 jobCounts 列表
            var jobCounts = deviceTasks.GetOrAdd(printerName, _ => new List<PrintJobCount>());

            // 线程安全地添加 jobCount
            lock (jobCounts)
            {
                jobCounts.Add(jobCount);
            }
            return true;
        }

        private PrintJobCount InitJobPage(PrintWinJob jobs)
        {
            var jobCount = new PrintJobCount();

            try
            {
                jobCount.WinJobId = jobs.Id;
                var printerName = jobs.PrinterName;
                var result = PrinterJobService.CalculateTotalPagesAndCopies(jobs.PageRange, "1");
                jobCount.TotalPages = result.totalPages;
                jobCount.OrderJobId = jobs.OrderJobId;

                // 线程安全地更新总页数并获取累加前的值
                if (deviceCount.TryGetValue(printerName, out var page))
                {
                    if (deviceTasks.TryGetValue(printerName, out var list) && list.Count > 0)
                    {
                        long startPage = list.Last().EndPage;
                        jobCount.StartPage = startPage;
                    }
                    else
                    {
                        jobCount.StartPage = page;
                    }
                    jobCount.EndPage = jobCount.StartPage + jobCount.TotalPages;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
            return jobCount;
        }

        public List<PrintJobCount> GetJobFinishPage(string pritnerName, long page)
        {
            if (deviceTasks.TryGetValue(pritnerName, out var task))
            {
                var list = task.Where(x => x.EndPage <= page).ToList();
                return list;
            }
            return [];
        }
    }




    internal class PrintJobCount
    {
        public string OrderJobId { get; set; }

        public int WinJobId { get; set; }

        public long StartPage { get; set; }

        public long EndPage { get; set; }

        public long TotalPages { get; set; }
    }
}
