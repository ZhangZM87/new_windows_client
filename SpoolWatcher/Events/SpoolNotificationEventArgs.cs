using System;
using SpoolerWatcher.Events;

namespace SpoolerWatcher
{
    public class SpoolNotificationEventArgs : EventArgs
    {
        public PrinterChange PrinterChange { get; set; }

        public string PrinterName { get; set; }
        public NotificationInfo[] NotificationInfos { get; set; }
    }
}