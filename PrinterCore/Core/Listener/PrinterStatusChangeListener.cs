using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SpoolerWatcher;

namespace PrinterCore.Core.Listener;

/// <summary>
///     所有打印机设置变更事件监听
/// </summary>
public class PrinterStatusChangeListener : IListener
{
    private readonly List<string> _printNames;
    private readonly List<SpoolWatcher> _spoolWatchers;

    public PrinterStatusChangeListener(List<string> printNames, Action<SpoolNotificationEventArgs> onNotification)
    {
        _printNames = printNames;
        _spoolWatchers = new List<SpoolWatcher>(printNames.Count);
        NotificationAction += onNotification;
    }


    public void StartListener()
    {
        Parallel.ForEach(_printNames, printName =>
        {
            try
            {
                var spoolWatcher = new SpoolWatcher(printName, PrinterNotifyCategory.Category2D);
                spoolWatcher.PrinterChange = PrinterChange.PRINTER_CHANGE_PRINTER;
                var printerNotifyFilters = PrinterNotifyFilters.STATUS | PrinterNotifyFilters.STATUS_STRING;
                spoolWatcher.PrinterNotifyFilter = printerNotifyFilters;
                spoolWatcher.SpoolerNotificationReached += SpoolWatcher_SpoolerNotificationReached;
                _spoolWatchers.Add(spoolWatcher);
                spoolWatcher.Start();
            }
            catch (Exception ex)
            {
            }
        });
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
}