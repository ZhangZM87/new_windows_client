using System;

namespace SpoolerWatcher
{
    public interface ISpoolWatcher : IDisposable
    {
        PrinterNotifyFilters PrinterNotifyFilter { get; set; }
        JobNotifyFilters JobNotifyFilter { get; set; }
        PrinterChange PrinterChange { get; set; }
        event EventHandler<SpoolNotificationEventArgs> SpoolerNotificationReached;
        void Start();
        void Stop();
    }
}