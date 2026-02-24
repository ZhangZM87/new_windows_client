using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using log4net;
using PrinterSmart.Library;
using PrinterSmart.Models;
using PrinterSmart.Properties;
using PrinterSmart.Services;

namespace PrinterSmart.Listener;
[Obsolete("弃用")]
internal class WaitPrintListener
{
    private static readonly ILog log = LogManager.GetLogger(typeof(WaitPrintListener));

    private static readonly ConcurrentDictionary<string, ManagementObject> PrintQueue = new();

    /// <summary>
    ///     是否拦截服务端打印任务
    /// </summary>
    private static readonly bool _interceptsServerTasks = Settings.Default.InterceptsServerTasks;

    public static async void StartListening(bool isRunning)
    {
        //DeletePrintJob();
        WinJobs.DeleteAllJob();
        while (isRunning)
        {
            await GetWinJobsStatus();
            await Task.Delay(800);
        }
    }

    /// <summary>
    ///     获取电脑打印队列状态
    /// </summary>
    private static async Task GetWinJobsStatus()
    {
        using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob"))
        {
            var count = searcher.Get().Count;
            if (count <= 0) return;
            var tasks = new List<Task>(count);
            foreach (var printJob in searcher.Get().Cast<ManagementObject>())
                tasks.Add(Task.Run(() => { Process(printJob); }));
            await Task.WhenAll(tasks);
        }
    }

    private static void Process(ManagementObject printJob)
    {
        log.Info($"打印队列存在任务{printJob}");
        try
        {
            var type = 0;
            // 找到要查询的打印作业，获取打印机设置信息
            //PrintJobInfo printJobInfo = PrintJobInfo.Parse(printJob);
            var name = printJob["Name"].ToString();
            var printerName = name.Substring(0, name.LastIndexOf(","));
            var document = printJob["Document"].ToString();
            if (document.Contains("_PreparatoryJob_"))
            {
                log.Info($"_PreparatoryJob_:{name}");
                return;
            }

            var Submitted = GetPrintJobSettings(printJob, "TimeSubmitted");
            var status = GetPrintJobSettings(printJob, "JobStatus");

            if (!string.IsNullOrEmpty(document) && document.Length == 18 && PrintJobsService.IsExist(document) &&
                !_interceptsServerTasks)
            {
                printJob.InvokeMethod("Resume", null);
                return;
            }

            if ((status == "已暂停" || status == "Paused") && LocalQueue.InsertOrIgnore(name, Submitted) > 0)
            {
                type = 2;
                GlobalSurcharge.jobWindow = true;
            }

            var jobId = uint.Parse(printJob["JobId"].ToString());

            var res = GetPrintJobInfo.GetPrintJob(printerName, jobId, type, printJob);
            //TestPrintJobList.GetPrintJob(printerName, uint.Parse(printJob["JobId"].ToString()));
        }
        catch (Exception ex)
        {
            log.Error("GetWinJobsStatus", ex);
        }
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

    private static bool IsNumeric(string input)
    {
        // 使用正则表达式判断是否是数字字符串
        var regex = new Regex(@"^\d+$");
        return regex.IsMatch(input);
    }
}