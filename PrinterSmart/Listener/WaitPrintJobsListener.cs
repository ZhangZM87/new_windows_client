using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using PrinterSmart.Library;
using PrinterSmart.Message;
using PrinterSmart.Services;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Management;
using System.Threading;
using System.Threading.Tasks;

namespace PrinterSmart.Listener;

internal class WaitPrintJobsListener
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(WaitPrintJobsListener));
    private static readonly IMessenger Messenger = App.Container?.Resolve<IMessenger>();

    private static readonly ConcurrentDictionary<string, ManagementObject> PrintQueue = new();

    /// <summary>
    ///     是否拦截服务端打印任务
    /// </summary>
    private static readonly bool InterceptsServerTasks = Properties.Settings.Default.InterceptsServerTasks;

    public static async Task StartListening(bool isRunning)
    {
        //DeletePrintJob();
        Models.WinJobs.DeleteAllJob();
        if (!isRunning) return;
        Messenger?.Register<WinJobAddedMessage>(typeof(WaitPrintJobsListener), OnAddedJobHandler);
    }

    private static async void OnAddedJobHandler(object recipient, WinJobAddedMessage message)
    {
        // todo
        var printerName = message.PrinterName;
        var jobId = (uint)message.JobId;
        //int type = 2;
        Log.Info($"jobID{message.JobId}");

        await Task.Run(async () =>
        {
            //using PrintServer server = new PrintServer();
            //using PrintQueue queue = new PrintQueue(server, printerName);
            //using var job = queue.GetJob((int)jobId);
            //job.Refresh();
            var init = false;
            while (!init)
            {
                //等待一秒，打印队列属性还未初始化好
                await Task.Delay(500);
                using var searcher =
                    new ManagementObjectSearcher($"SELECT * FROM Win32_PrintJob where JobId = {jobId}");
                var count = searcher.Get().Count;
                if (count <= 0) break;
                var printJob = searcher.Get().Cast<ManagementObject>().FirstOrDefault();
                if (printJob != null)
                {
                    init = await Process(jobId, printerName, printJob, init);
                }
            }

            Log.Info($"jobID{message.JobId} 任务完成");
        });
    }

    /// <summary>
    ///     将任务添加到数据库
    /// </summary>
    /// <param name="printJob"></param>
    private static async Task<bool> Process(uint jobId, string printerName, ManagementObject printJob, bool init)
    {

        try
        {
            // 找到要查询的打印作业，获取打印机设置信息
            //PrintJobInfo printJobInfo = PrintJobInfo.Parse(printJob);
            var name = printJob["Name"].ToString();
            var document = printJob["Document"].ToString();

            Log.Info($"打印队列{name} 新加任务{document}");
            if (!string.IsNullOrEmpty(document)
                && document.Length == 18
                && !InterceptsServerTasks)
            {
                while (true)
                {
                    try
                    {
                        if (PrintJobsService.IsExist(document))
                        {
                            Log.Info($"打印队列{name}任务{document} 准备恢复");
                            WinjobService.ResumeByJobId((int)jobId, printerName);
                            //printJob.InvokeMethod("Resume", null);
                            return true;
                        }
                        Log.Info($"打印队列{name}任务{document} 数据库中不存在");
                        break;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex);
                    }
                    await Task.Delay(500);
                }
            }
            if (document.Contains("_PreparatoryJob_"))
            {
                Log.Info($"_PreparatoryJob_:{name}");
                return init;
            }
            //var submitted = GetPrintJobSettings(printJob, "TimeSubmitted");
            //Models.LocalQueue.InsertOrIgnore(name, submitted);
            var type = 2;
            var res = GetPrintNewJobInfo.GetPrintJob(printerName, jobId, type, printJob, ref init);
            if (res > 0)
            {
                GlobalSurcharge.jobWindow = true;
                init = true;
            }
        }
        catch (Exception ex)
        {
            Log.Error("GetWinJobsStatus", ex);
        }
        return init;
    }

    private static string GetPrintJobSettings(ManagementObject printJob, string propertyName)
    {
        //// 获取打印机设置信息
        //PrintDocument printDocument = new PrintDocument();
        //string name = printJob["Name"].ToString();
        //printDocument.PrinterSettings.PrinterName = name.Substring(0, name.LastIndexOf(","));
        //// 通过 PrintDocument 获取打印配置信息
        //PrinterSettings printerSettings = printDocument.PrinterSettings;
        //string document = printJob["Document"].ToString();
        //// 从 Win32_PrintJob 对象中提取打印设置信息并返回
        //string printerName = printerSettings.PrinterName;
        //string paperSize = printerSettings.DefaultPageSettings.PaperSize.PaperName;
        //bool landscape = printerSettings.DefaultPageSettings.Landscape;
        //// string copies = printJob.Properties["Copies"].Value.ToString();
        //string color = printJob["Color"].ToString();
        //int totalPages = int.Parse(printJob["TotalPages"].ToString());
        ////log.Info(document + "：" + $"Property Name: Color" + $"Property Value: {color}");
        ////log.Info(document + "：" + $"Property Name: TotalPages" + $"Property Value: {totalPages}");
        foreach (var property in printJob.Properties)
            //log.Info($"Property Name: {property.Name}" + $"Property Value: {property.Value}");
            if (propertyName == property.Name)
                return property.Value == null ? string.Empty : property.Value.ToString();
        return "";
    }
}