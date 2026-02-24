using Autofac;
using log4net;
using Polly;
using Polly.Retry;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Interfaces;
using PrinterService.Services;
using PrinterUtility.Http;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Settings = PrinterService.Properties.Settings;
using ts = PrinterCommon.Models.DbModel.TaskStatus;

namespace PrinterService.Listener;

public class WaitOrderListener : IPrintJobLogInterface
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(WaitOrderListener));
    private static readonly PrinterJobService JobService = AutofacConfig.Container?.Resolve<PrinterJobService>();

    private static readonly ConcurrentDictionary<string, object> JobIds = new();
    private static readonly NewWaitOrderListener newWaitOrderListener = AutofacConfig.Container.Resolve<NewWaitOrderListener>();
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
    public static async Task StartListening(bool isRunning)
    {
        //while (isRunning)
        //{
        //    await GetWaitOrderJobs();
        //    await GetPrintFiles();
        //    await PrinterListener.PutJobsToPrinterAsync();
        //    await Task.Delay(2000);
        //}
        if (isRunning)
        {
            switch (SystemService.Service)
            {
                case PrinterCommon.Enum.SystemServiceEnum.None:
                    break;
                case PrinterCommon.Enum.SystemServiceEnum.Twain:
                    _ = GetWaitOrderJobMain();
                    _ = GetPrintFileMain();
                    break;
            }
            _ = PrintJobMain();
        }
    }

    private static async Task GetWaitOrderJobMain()
    {
        while (true)
        {
            await GetWaitOrderJobs();
            await Task.Delay(1000);
        }
    }

    private static async Task GetPrintFileMain()
    {
        while (true)
        {
            await GetPrintFiles();
            await Task.Delay(500);
        }
    }

    private static async Task PrintJobMain()
    {
        while (true)
        {
            await PrinterListener.PutJobsToPrinterAsync();
            await Task.Delay(200);
        }
    }

    /// <summary>
    ///     获取等待打印队列 加入到printJobs表中 获取到后，更改状态为4
    /// </summary>
    /// <returns></returns>
    private static async Task GetWaitOrderJobs()
    {
        var url = "/api/cloud/win/getWaitPrintJobs";
        var postData = new { sn = Settings.Default.DeviceSn }; // 替换为实际的POST数据对象
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<List<PrintJobs>>>(url, postData);
            if (result?.data != null)
            {
                var printJobsList = result.data;
                foreach (var printJob in printJobsList)
                {
                    await _retryPolicy.ExecuteAsync(async () =>
                    {
                        await newWaitOrderListener.PrintJob(printJob);
                    });
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error("GetWaitOrderJobs", ex);
        }
    }

    /// <summary>
    ///     获取等待上传文件 修改为等待打印 获取状态4任务更改状态3
    /// </summary>
    /// <returns></returns>
    public static async Task GetPrintFiles()
    {
        try
        {
            var printJobsList = await JobService.GetCurrentDayAllJobsAsync(4);
            foreach (var printJob in printJobsList) _ = DownLoadFile(printJob);
        }
        catch (Exception ex)
        {
            Log.Error("GetPrintFiles", ex);
        }
    }

    public static async Task DownLoadFile(PrintJobs printJob)
    {
        var filePath = printJob.Id;

        if (!JobIds.TryAdd(filePath, null))
        {
            return;
        }

        Debug.WriteLine(filePath);
        Log.Info($"printJob{printJob.Id}文件开始下载 path {printJob.FilePath}--url{printJob.FileUrl}");

        #region 更新消息新订单 开始下载

        printJob.TaskStatus = ts.BeginDownload;
        NamedPipeService.UpdatePendingPrintTask(printJob);

        #endregion

        await JobService.UpdateJobStatus(printJob);
        if (await DownLoadPrintFile(printJob))
        {
            //Log.Info($"printJob{printJob.Id}文件下载完成 path {printJob.FilePath}--url{printJob.FileUrl}");
            //printJob.Status = 3;
            //await JobService.UpdateJobStatus(printJob);
            JobIds.TryRemove(filePath, out _);
        }
        else
        {
            #region 更新文件下载状态

            printJob.TaskStatus = ts.DownloadFailed;
            NamedPipeService.UpdatePendingPrintTask(printJob);

            #endregion

            printJob.Status = 0;
            var message = "文件下载失败";
            await JobService.UpdateJobStatus(printJob);
            await JobService.UpdateOrderJobs(printJob.Id, printJob.Status, message);
            JobIds.TryRemove(filePath, out _);
        }



    }

    public static async Task<bool> DownLoadPrintFile(PrintJobs printJob)
    {

        try
        {
            var filePath = GetFilePathByIdName(printJob.FileUrl, printJob.Id);

            //var fileDir = GetFileDir();
            try
            {
                if (!await FlurlClient.ExistAsync(printJob.FileUrl, filePath))
                {
                    File.Delete(filePath);
                }
                else
                {
                    await Downloaded(printJob, filePath);
                    return true;
                }
                #region 更新消息新订单 开始下载

                printJob.TaskStatus = ts.BeginDownload;
                printJob.Information = string.Empty;
                NamedPipeService.UpdatePendingPrintTask(printJob);

                #endregion
                //if (i > 0)
                //{
                //    #region 更新文件下载状态 重试
                //    printJob.TaskStatus = ts.Retry;
                //    printJob.Information = LangHelper.GetLocalizedString("RetryCount", formatArgs: i.ToString());
                //    NamedPipeService.UpdatePendingPrintTask(printJob);
                //    #endregion
                //}

                var aria2DownLoader = new DownloaderManager();
                aria2DownLoader.DownFileSpeedEvent += s =>
                {
                    #region 更新文件下载状态

                    NamedPipeService.UpdateDownLoadStatus(printJob, printJob.TaskStatus, s);
                    printJob.Information = s;

                    #endregion
                };
                aria2DownLoader.DownloadErrorEvent += s =>
                {
                    var message = Aria2Helper.ErrCodeToMessage(s);

                    #region 更新文件下载状态

                    NamedPipeService.UpdateDownLoadStatus(printJob, printJob.TaskStatus, message);
                    printJob.Information = message;

                    #endregion
                };
                var result = await aria2DownLoader.DownloadFileAsync(printJob.FileUrl, filePath);

                if (result)
                {
                    await Downloaded(printJob, filePath);
                    return true;
                }
                //await Task.Delay(3000);
            }
            catch (Exception ex)
            {
                Log.Info("DownloadFile", ex);
                #region 更新文件下载状态
                NamedPipeService.UpdateDownLoadStatus(printJob, ts.DownloadFailed, LangHelper.GetLocalizedString("UnknownException", formatArgs: ex.Message));
                #endregion
                //await Task.Delay(3000);
            }

        }
        catch (Exception ex)
        {
            Log.Error("DownLoadPrintFile", ex);
        }

        return false;
    }


    private static async Task Downloaded(PrintJobs printJob, string filePath)
    {
        #region 更新文件下载状态
        printJob.TaskStatus = ts.Downloaed;
        printJob.Information = $"下载地址{printJob.FileUrl}";
        printJob.LocalPath = filePath;
        printJob.Status = 3;
        NamedPipeService.UpdatePendingPrintTask(printJob);
        #endregion
        await _retryPolicy.ExecuteAsync(async () =>
        {
            await JobService.DownFileStatusAsync(printJob);
        });
    }

    public static string GetFilePathByIdName(string fileUrl, string id)
    {
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory) ?? string.Empty, "Downloads");
        var todayFolder = Path.Combine(rootFolder, DateTime.Now.ToString("yyyyMMdd"));
        if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
        var filename = Path.Combine(todayFolder, id + Path.GetExtension(fileUrl));

        return Path.Combine(todayFolder, filename);
    }



    private static string GetFileDir()
    {
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory) ?? string.Empty, "Downloads");
        var todayFolder = Path.Combine(rootFolder, DateTime.Now.ToString("yyyyMMdd"));
        if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
        return todayFolder;
    }
}