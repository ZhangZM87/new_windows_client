using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Printing;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading.Tasks;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using PrinterSmart.Message;
using PrinterSmart.Models;

namespace PrinterSmart.Listener;

internal class PausePrintListener
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PausePrintListener));
    private static DateTime lastTime;
    private static int lastCount;
    private static uint lastJobId;
    private static string lastName;
    private static bool spoolStatus = true;
    private static readonly IMessenger messenger = App.Container?.Resolve<IMessenger>();

    public static void StartListening(bool isRunning)
    {
        //await Task.Run(() => GetLastPrinterFileTime());
        //await Task.Run(() => GetWinJobsStatus());
        // 获取本地打印服务器
        var printServer = new LocalPrintServer();
        // 获取所有打印队列
        var printQueues = printServer.GetPrintQueues();
        //var printerNames = CloudPrinter.GetPrinterNames();
        // 监听打印机删除事件
        messenger?.Register<WinJobDeletedMessage>(typeof(PrinterWatcher),
            (s, t) => { PrinterWatcher.JobFinish(t.jobId); });

        messenger?.Register<WinJobFinishMessage>(typeof(PrinterWatcher), (s, t) =>
        {
            Task.Run(async () =>
            {
                //十秒后删除任务
                await Task.Delay(1000 * 10);
                log.Info($"任务删除{t.JobIds}");
                Parallel.ForEach(t.JobIds, id => PrinterWatcher.JobFinish(id));
            });
        });
        foreach (var queue in printQueues)
        {
            var name = queue.Name;
            //printerList.Add(name);
            log.Info($"开始监听打印机{name}");
            Task.Run(async () => { await Listener(name); });
        }
    }

    public static async Task Listener(string printName)
    {
        try
        {
            while (true)
            {
                await PrinterWatcher.GetPrintJobAsync(printName);
                await Task.Delay(1);
            }
        }
        catch (Exception ex)
        {
            spoolStatus = false;
            log.Error("StartListening", ex);
        }
    }

  

 
    public static List<ManagementObject> AllPrintJobs()
    {
        var result = new List<ManagementObject>();
        var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob");
        foreach (var o in searcher.Get())
        {
            var printJob = (ManagementObject)o;
            result.Add(printJob);
        }

        return result;
    }

}