using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Printing;
using log4net;
using PrinterCore.Core;
using PrinterCore.Core.Helper;
using PrinterCore.Core.Listener;
using SpoolerWatcher;

namespace PrinterService.Listener;

/// <summary>
///     打印任务状态变化监听
/// </summary>
///
[Obsolete("不再需要打印机页数监听")]
internal class PrintJobStatusChangeListener : IListener
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrintJobStatusChangeListener));
    private readonly ConcurrentDictionary<long, Action<PrintJobStatus, int>> _jobActions = new();

    private IListener listener;
    public List<string> PrinterNames { get; set; } = [];

    /// <summary>
    ///     开始监听,注意事项 打印机如果异常状态，则无法监听？？
    /// </summary>
    public void StartListener()
    {
        if (PrinterNames.Count <= 0) return;

        var changeListener = new AllPrintJobSetPageChangeListener(PrinterNames);
        changeListener.NotificationAction += ChangeListener_NotificationAction;
        try
        {
            changeListener.StartListener();
        }
        catch (Exception ex)
        {
            Log.Error("StartListener 打印任务状态监听异常");
        }

        listener = changeListener;
    }

    public void StopListener()
    {
        listener.StopListener();
    }

    /// <summary>
    ///     注册一个任务jobId的处理程序
    /// </summary>
    /// <param name="jobId"></param>
    /// <param name="hanAction"></param>
    public void RegisterHandler(long jobId, Action<PrintJobStatus, int> hanAction)
    {
        _jobActions.TryAdd(jobId, hanAction);
    }

    /// <summary>
    ///     取消注册一个任务jobId的处理程序
    /// </summary>
    /// <param name="jobId"></param>
    public void UnRegisterHandler(long jobId)
    {
        _jobActions.TryRemove(jobId, out _);
    }

    private void ChangeListener_NotificationAction(SpoolNotificationEventArgs args)
    {
        var argsNotificationInfos = args.NotificationInfos;
        if (argsNotificationInfos.Length <= 0) return;
        var jobId = argsNotificationInfos[0].Id;
        if (!_jobActions.TryGetValue(jobId, out var action)) return;
        if (!int.TryParse(argsNotificationInfos[0].InfoData.Data.ToString(), out var page)) return;
        using var localPrintServer = new LocalPrintServer();
        using var queue = localPrintServer.GetPrintQueue(args.PrinterName);
        try
        {
            var printSystemJobInfo = queue.GetJob((int)jobId);
            printSystemJobInfo.Refresh();
            var printJobStatus = printSystemJobInfo.JobStatus;
            Console.WriteLine(
                $"ChangeListener_NotificationAction printeName {args.PrinterName}: printJobStatus {printJobStatus}--{printJobStatus.ToDescriptionString()} page {page}");

            action?.Invoke(printJobStatus, page);
        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
            Log.Error("ChangeListener_NotificationAction 打印任务状态监听异常",e);
        }
    }
}