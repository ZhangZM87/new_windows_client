using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SpoolerWatcher;

namespace PrinterCore.Core.Listener;

public class AllPrintJobStatusChangeListener(List<string> printNames) : IListener
{
    private List<SpoolWatcher> _spoolWatchers;

    public void StartListener()
    {
        _spoolWatchers = new List<SpoolWatcher>(printNames.Count);
        Parallel.ForEach(printNames, printName =>
        {
            var spoolWatcher = new SpoolWatcher(printName, PrinterNotifyCategory.Category2D);
            spoolWatcher.PrinterChange = PrinterChange.PRINTER_CHANGE_JOB;
            var jobNotifyFilters = JobNotifyFilters.STATUS;
            spoolWatcher.JobNotifyFilter = jobNotifyFilters;
            spoolWatcher.SpoolerNotificationReached += SpoolWatcher_SpoolerNotificationReached;
            spoolWatcher.Start();
            _spoolWatchers.Add(spoolWatcher);
        });
    }

    public void StopListener()
    {
        Parallel.ForEach(_spoolWatchers, spoolWatcher => { spoolWatcher.Stop(); });
    }

    public event Action<SpoolNotificationEventArgs> NotificationAction;

    private void SpoolWatcher_SpoolerNotificationReached(object sender, SpoolNotificationEventArgs e)
    {
        NotificationAction?.Invoke(e);
    }
}