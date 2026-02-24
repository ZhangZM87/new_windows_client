using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using log4net;
using SpoolerWatcher;

namespace PrinterCore.Core.Listener;

/// <summary>
///     所有打印任务添加事件监听
/// </summary>
public class AllAddPrintJobListener : IListener
{

    private static readonly ILog Log = LogManager.GetLogger(typeof(AllAddPrintJobListener));
    private readonly List<string> _printNames;
    private readonly List<SpoolWatcher> _spoolWatchers;

    public AllAddPrintJobListener(List<string> printNames, Action<SpoolNotificationEventArgs> onNotification)
    {
        _printNames = printNames;
        _spoolWatchers = new List<SpoolWatcher>(printNames.Count);
        NotificationAction += onNotification;
    }


    public void StartListener()
    {
        Parallel.ForEach(_printNames, StartListener);
    }


    private void StartListener(string printName)
    {
        Log.Info($"打印机{printName} 准备监听");
        var spoolWatcher = new SpoolWatcher(printName, PrinterNotifyCategory.Category2D);
        spoolWatcher.PrinterChange = PrinterChange.PRINTER_CHANGE_ADD_JOB;
        var jobNotifyFilters = JobNotifyFilters.DATATYPE;
        spoolWatcher.JobNotifyFilter = jobNotifyFilters;
        spoolWatcher.SpoolerNotificationReached += SpoolWatcher_SpoolerNotificationReached;
        _spoolWatchers.Add(spoolWatcher);
        spoolWatcher.Start();
        Log.Info($"打印机{printName} 开始监听");
    }


    public void StopListener()
    {
        Parallel.ForEach(_spoolWatchers, spoolWatcher =>
        {
            spoolWatcher.Stop();
            spoolWatcher.Dispose();
        });
    }

    private event Action<SpoolNotificationEventArgs> NotificationAction;

    private void SpoolWatcher_SpoolerNotificationReached(object sender, SpoolNotificationEventArgs e)
    {
        //Debug.WriteLine($"sender{sender},e.PrinterChange{e.PrinterChange} e.NotificationsData.Length{e.NotificationsData.Length} ");
        NotificationAction?.Invoke(e);
    }

    public void AddListener(string printerName)
    {
        StartListener(printerName);
    }
}