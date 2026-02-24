using log4net;
using MediatR;
using NamedPipe;
using NamedPipe.Messages;
using PrinterCore.Core;
using PrinterCore.Utils;
using PrinterQueueWatch;
using PrinterService.Config;
using PrinterService.Interfaces;
using PrinterService.MediatR.Notification;
using PrinterService.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
namespace PrinterService.Listener
{
    internal class NewPrintJobRemoveListener(LocalPrinterService localPrinterService)
        : IListener, IMessageHandler<PrinterSettingChanged>, IPrintJobLogInterface
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(NewPrintJobRemoveListener));

        private readonly ConcurrentDictionary<string, Tuple<Action<string>, Action<string>>> _jobActions = new();
        private readonly ConcurrentDictionary<string, int> _jobIds = new();
        private static IMediator mediator;

        public bool IsEmpty => _jobActions.IsEmpty;

        private PrinterMonitorComponent _listener;

        public List<string> PrinterNames { get; set; } = [];

        /// <summary>
        ///     开始监听,注意事项 打印机如果异常状态，则无法监听？？
        /// </summary>
        public async void StartListener()
        {
            mediator = ServiceLocator.GetService<IMediator>();
            _listener = new PrinterMonitorComponent();
            // todo 待优化，虚拟打印机没有配置打印机名称
            PrinterNames = LocalPrintUtil.LocalPrints();
            //PrinterNames = await localPrinterService.GetCanListenerDevices();

            foreach (var item in PrinterNames)
            {
                Log.Error($"打印机{item} 开始监听>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
                try
                {
                    _listener.AddPrinter(item);
                }
                catch (Exception ex)
                {
                    Log.Error(ex);
                }
            }
            _listener.JobAdded += Component_JobAdded;
            _listener.JobDeleted += Component_JobDeleted;
        }


        private void Component_JobDeleted(object sender, PrintJobEventArgs e)
        {
            var color = e.PrintJob.Color;
            var printerName = e.PrintJob.PrinterName;
            var document = e.PrintJob.Document;
            var copies = e.PrintJob.Copies;
            var jobId = e.PrintJob.JobId;
            var totalPages = e.PrintJob.TotalPages;
            var id = Path.GetFileNameWithoutExtension(document);
            if (_jobActions.TryGetValue(id, out var handler))
            {
                handler.Item1?.Invoke(id);
            }
            // 任务转移时旧驱动的移除不发布消息
            mediator.Publish(new PrintJobRemoveNotification { Document = id, JobId = jobId, PrinterName = printerName });
            Log.Info($"打印机：{printerName} 任务移除 jobId {jobId} 文件名{document} 页数{totalPages} 份数 {copies} 颜色{color}");
            Debug.WriteLine($"打印机：{printerName} 任务移除 jobId {jobId} 文件名{document} 页数{totalPages} 份数 {copies} 颜色{color}");
        }

        private void Component_JobAdded(object sender, PrintJobEventArgs e)
        {
            var color = e.PrintJob.Color;
            var printerName = e.PrintJob.PrinterName;
            var document = e.PrintJob.Document;
            var copies = e.PrintJob.Copies;
            var jobId = e.PrintJob.JobId;
            var totalPages = e.PrintJob.TotalPages;
            _jobIds.AddOrUpdate(printerName, _ => jobId, (_, _) => jobId);
            Log.Info($"打印机：{printerName} 任务添加 jobId {jobId} 文件名{document} 页数{totalPages} 份数 {copies} 颜色{color}");
            Debug.WriteLine($"打印机：{printerName} 任务添加 jobId {jobId} 文件名{document} 页数{totalPages} 份数 {copies} 颜色{color}");
            var id = Path.GetFileNameWithoutExtension(document);
            mediator.Publish(new JobAddedNotification { Id = id, JobId = jobId, PrinterName = printerName });
            //暂时不需要超时发送状态消息
            //Task.Run(async () =>
            //{
            //    var cancellationTokenSource = new CancellationTokenSource();
            //    try
            //    {
            //        // 设置定时取消任务，避免长时间未检测到任务删除
            //        await Task.Delay(TimeSpan.FromMinutes(2), cancellationTokenSource.Token).ContinueWith(t =>
            //        {
            //            if (t.IsCanceled) return;
            //            Log.Info($"打印任务 {jobId} 监控已超时，停止监控");

            //            if (_jobActions.TryGetValue(id, out var handler))
            //            {
            //                handler.Item2.Invoke(id);
            //            }
            //        }, cancellationTokenSource.Token);
            //    }
            //    catch (Exception ex)
            //    {
            //        Log.Error($"打印任务{jobId} 异常 {ex}");
            //    }

            //});
        }


        public void StopListener()
        {
            PrinterNames.ForEach(_listener.RemovePrinter);
        }


        /// <summary>
        ///     注册一个任务jobId的处理程序
        /// </summary>
        /// <param name="jobId"></param>
        /// <param name="successAction"></param>
        /// <param name="timeoutAction"></param>
        public void RegisterHandler(string jobId, Action<string> successAction, Action<string> timeoutAction)
        {
            // 使用元组来存储两个 Action
            _jobActions.TryAdd(jobId, new Tuple<Action<string>, Action<string>>(successAction, timeoutAction));
        }



        /// <summary>
        ///     取消注册一个任务jobId的处理程序
        /// </summary>
        /// <param name="jobId"></param>
        public void UnRegisterHandler(string jobId)
        {
            _jobActions.TryRemove(jobId, out _);
        }

        public void Handle(PrinterSettingChanged message)
        {
            try
            {
                var messagePrinterName = message.PrinterName;
                Log.Info($"Handle(PrinterSettingChanged message) message {messagePrinterName}");
                if (string.IsNullOrEmpty(messagePrinterName)) return;
                if (PrinterNames.Contains(messagePrinterName)) return;
                if (localPrinterService.CanListener(messagePrinterName))
                {
                    _listener.AddPrinter(messagePrinterName);
                    PrinterNames.Add(messagePrinterName);
                    Log.Error($"打印机{messagePrinterName}开始监听");
                }
                else
                {
                    Log.Error($"打印机{messagePrinterName}无法监听，打印机驱动未安装");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Handle {ex}");
            }

        }

        internal ICollection<string> GetPrintingJobIds()
        {
            return _jobActions.Keys;
        }

        internal int GetLastJobIdByPrinterName(string printerName)
        {
            if (_jobIds.TryGetValue(printerName, out var jobId))
            {
                return jobId;
            }
            return -1;
        }
    }
}
