using SpoolerWatcher;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PrinterCore.Core.Listener;

/// <summary>
///     所有打印任务添加事件监听
/// </summary>
public class AllRemovePrintJobListener : IListener
{
    private readonly List<string> _printNames;
    private readonly List<SpoolWatcher> _spoolWatchers;
    public event Action<SpoolNotificationEventArgs> NotificationEvent;

    public AllRemovePrintJobListener(List<string> printNames)
    {
        _printNames = printNames;
        _spoolWatchers = new List<SpoolWatcher>(printNames.Count);
    }


    public void StartListener()
    {
        Parallel.ForEach(_printNames, StartListener);
    }


    private void StartListener(string printName)
    {
        var spoolWatcher = new SpoolWatcher(printName, PrinterNotifyCategory.Category2D);
        spoolWatcher.PrinterChange = PrinterChange.PRINTER_CHANGE_DELETE_JOB;
        var jobNotifyFilters = JobNotifyFilters.PRINTER_NAME;
        spoolWatcher.JobNotifyFilter = jobNotifyFilters;
        //spoolWatcher.PrinterNotifyFilter = PrinterNotifyFilters.CJOBS;

        spoolWatcher.SpoolerNotificationReached += SpoolWatcher_SpoolerNotificationReached;
        _spoolWatchers.Add(spoolWatcher);

        spoolWatcher.Start();
    }

    public void AddListener(string printerName)
    {
        StartListener(printerName);
    }

    public void StopListener()
    {
        Parallel.ForEach(_spoolWatchers, spoolWatcher =>
        {
            spoolWatcher.Stop();
            spoolWatcher.Dispose();
        });
    }


    private void SpoolWatcher_SpoolerNotificationReached(object sender, SpoolNotificationEventArgs e)
    {
        //Debug.WriteLine($"sender{sender},e.PrinterChange{e.PrinterChange} e.NotificationsData.Length{e.NotificationsData.Length} ");
        NotificationEvent?.Invoke(e);
    }
}