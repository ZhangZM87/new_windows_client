using PrinterCommon.Enum;
using System;

namespace NamedPipe.Messages
{
    [Serializable]
    public class PerformScanMessage
    {
        public string JobId { get; set; }
        public string ScanName { get; set; }
        public ScanDriver Driver { get; set; }
        public ScanCommand Command { get; set; }
        public bool IsA3 { get; set; }
    }
}
