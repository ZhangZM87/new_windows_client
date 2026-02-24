using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using PrinterCore.Core.Listener;
using PrinterCore.Utils;
using PrinterQueueWatch;
using PrinterSmart.Message;
using PrinterSmart.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace PrinterSmart.Listener
{
    internal class PrintJobAddListener
    {
        private static PrinterMonitorComponent  _listener;
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrintJobAddListener));
        public static List<string> PrinterNames { get; set; } = [];
        private static readonly PausePrintJobService pausePrintJobService = App.Container?.Resolve<PausePrintJobService>();
        private static readonly IMessenger Messenger = App.Container?.Resolve<IMessenger>();

        public static void StartListener()
        {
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
            //_listener.JobSet += _listener_JobSet;
            var onchangeListener = new AllPrintJobStatusChangeListener(PrinterNames);
            onchangeListener.NotificationAction += args =>
            {
                if (!(args.NotificationInfos?.Length > 0)) return;
                var infoDataData = args.NotificationInfos[0]?.InfoData?.Data;
                if (infoDataData is not (uint and 1)) return;
                var jobId = (int)args.NotificationInfos[0].Id;
                var printerName = args.PrinterName;
                Debug.WriteLine($"jobs{jobId}");
                Messenger?.Send(new WinJobAddedMessage(printerName, jobId));
            };
            onchangeListener.StartListener();
        }

        private static void _listener_JobSet(object sender, PrintJobEventArgs e)
        {
            var printJob = e.PrintJob;
            if (!printJob.Spooling && !printJob.Printing && !printJob.Printed)
            {
                Messenger?.Send(new WinJobAddedMessage(e.PrintJob.PrinterName, e.PrintJob.JobId));
                Debug.WriteLine($" 文件已传输完毕，但尚未开始打印{e.PrintJob.JobId}");
            }
        }

        private static void Component_JobAdded(object sender, PrintJobEventArgs e)
        {
            var printerName = e.PrintJob.PrinterName;
            var jobId = e.PrintJob.JobId;
            pausePrintJobService.PausePrintJob(printerName, jobId);
            Log.Info($" OnNotification 555555 {jobId} ");
            Debug.WriteLine($"纸张 {e.PrintJob.PaperKind.ToString()}");
        }

    }
}
