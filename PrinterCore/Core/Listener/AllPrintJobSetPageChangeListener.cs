using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using log4net;
using SpoolerWatcher;

namespace PrinterCore.Core.Listener;

/// <summary>
///     正在打印页数变化事件
/// </summary>
/// <param name="printNames"></param>
public class AllPrintJobSetPageChangeListener(List<string> printNames) : IListener
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(AllPrintJobSetPageChangeListener));
    private List<SpoolWatcher> _spoolWatchers;

    public void StartListener()
    {
        _spoolWatchers = new List<SpoolWatcher>(printNames.Count);
        Parallel.ForEach(printNames, printName =>
        {
            try
            {
                var spoolWatcher = new SpoolWatcher(printName, PrinterNotifyCategory.Category2D);
                spoolWatcher.PrinterChange = PrinterChange.PRINTER_CHANGE_SET_JOB;
                var jobNotifyFilters = JobNotifyFilters.PAGES_PRINTED;
                spoolWatcher.JobNotifyFilter = jobNotifyFilters;
                spoolWatcher.SpoolerNotificationReached += SpoolWatcher_SpoolerNotificationReached;
                spoolWatcher.Start();
                _spoolWatchers.Add(spoolWatcher);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                Log.Error($"打印页数变化监听异常{ex.Message}");
            }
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