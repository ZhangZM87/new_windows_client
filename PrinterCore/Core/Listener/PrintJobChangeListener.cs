using System;
using SpoolerWatcher;

namespace PrinterCore.Core.Listener;

public class PrintJobChangeListener(string printNames) : IListener
{
    private SpoolWatcher _spoolWatcher;

    public void StartListener()
    {
        _spoolWatcher = new SpoolWatcher(printNames, PrinterNotifyCategory.Category2D);
        _spoolWatcher.PrinterChange = PrinterChange.PRINTER_CHANGE_WRITE_JOB;
        var jobNotifyFilters = JobNotifyFilters.TOTAL_PAGES;
        _spoolWatcher.JobNotifyFilter = jobNotifyFilters;

        _spoolWatcher.SpoolerNotificationReached += SpoolWatcher_SpoolerNotificationReached;
        _spoolWatcher.Start();
    }

    public void StopListener()
    {
        _spoolWatcher.Stop();
    }

    public event Action<SpoolNotificationEventArgs> NotificationAction;

    private void SpoolWatcher_SpoolerNotificationReached(object sender, SpoolNotificationEventArgs e)
    {
        NotificationAction?.Invoke(e);
    }
}