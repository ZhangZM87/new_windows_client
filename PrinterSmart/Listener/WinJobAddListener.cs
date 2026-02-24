using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using PrinterCore.Core;
using PrinterCore.Core.Listener;
using PrinterCore.Utils;
using PrinterSmart.Message;
using PrinterSmart.Services;
using SpoolerWatcher;
using SpoolerWatcher.Events;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace PrinterSmart.Listener;

/// <summary>
///     打印机添加任务监听
/// </summary>
[Obsolete("总是部分暂停失败")]
internal class WinJobAddListener
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(WinJobAddListener));

    private static readonly IMessenger Messenger = App.Container?.Resolve<IMessenger>();
    private static readonly PausePrintJobService pausePrintJobService = App.Container?.Resolve<PausePrintJobService>();

    //private static HashSet<string> _printNames;
    //private static IListener _listener;

    public static Task StartListening(bool isRunning)
    {
        #region 监听打印机删除事件

        //messenger?.Register<WinJobDeletedMessage>(typeof(PrinterWatcher), (s, t) =>
        //{
        //    PrinterWatcher.JobFinish(t.jobId);
        //});

        //messenger?.Register<WinJobFinishMessage>(typeof(PrinterWatcher), (s, t) =>
        //{
        //    Task.Run(async () =>
        //    {
        //        //十秒后删除任务
        //        await Task.Delay(1000 * 10);
        //        log.Info($"任务删除{t.JobIds}");
        //        Parallel.ForEach(t.JobIds, id => PrinterWatcher.JobFinish(id));
        //    });

        //});

        #endregion

        var printers = LocalPrintUtil.LocalPrints();
        //_printNames = [.. printers];
        //_listener = new AllAddPrintJobListener(printers, OnNotification);
        //_listener.StartListener();
        //printers.ForEach(x => Log.Error($"StartListening 打印机{x}开始监听"));

        var onchangeListener = new AllPrintJobStatusChangeListener(printers);
        onchangeListener.NotificationAction += args =>
        {
            if (!(args.NotificationInfos?.Length > 0)) return;
            var infoDataData = args.NotificationInfos[0]?.InfoData?.Data;
            if (infoDataData is not (uint and 1)) return;
            var jobId = (int)args.NotificationInfos[0].Id;
            var printerName = args.PrinterName;
            Debug.WriteLine($"jobs{infoDataData}");
            pausePrintJobService.PausePrintJob(printerName, jobId);
            Messenger?.Send(new WinJobAddedMessage(printerName, jobId));
        };
        onchangeListener.StartListener();
        return Task.CompletedTask;
    }

    private static async void OnNotification(SpoolNotificationEventArgs args)
    {
        switch (args.PrinterChange)
        {
            case PrinterChange.PRINTER_CHANGE_ADD_JOB:
                AddJob(args.NotificationInfos, args.PrinterName);
                break;
            case PrinterChange.PRINTER_CHANGE_SET_JOB:
                break;
            case PrinterChange.PRINTER_CHANGE_DELETE_JOB:
                break;
            case PrinterChange.PRINTER_CHANGE_WRITE_JOB:
                break;
        }
    }

    private static void AddJob(NotificationInfo[] data, string printerName)
    {
        try
        {
            //// 获取本地打印服务器
            //using var localPrintServer = new LocalPrintServer();
            //using var queue = localPrintServer.GetPrintQueue(printerName);
            var item = data[0];
            var infoData = item.InfoData;
            var dataType = infoData?.DataType;
            //queue.Refresh();
            switch (item.Type)
            {
                case NotifyType.Printer:
                case NotifyType.Job:
                    var jobId = (int)item.Id;
                    pausePrintJobService.PausePrintJob(printerName, jobId);
                    Log.Info($" OnNotification 555555 {jobId} ");
                    //var printSystemJobInfo = queue.GetJob(jobId);
                    //if (!printSystemJobInfo.IsPaused)
                    //{
                    //    printSystemJobInfo.Pause();
                    //    queue.Refresh();
                    //    if (printSystemJobInfo.IsPaused)
                    //    {
                    //        Log.Info($"{jobId} 暂停成功");
                    //    }
                    //    else
                    //    {
                    //        Log.Info($"{jobId} 暂停失败");
                    //    }
                    //}
                    break;
                default:
                    break;
            }
            //Log.Info($" itemId {item.Id.ToString()},argsPrinterChange{argsPrinterChange} , infoData.DataType {dataType} infoData.Data {infoData?.Data}");
        }
        catch (Exception ex)
        {
            Log.Error($"OnNotification: {ex.Message}");
        }
    }


}