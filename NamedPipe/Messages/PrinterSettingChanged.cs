using System;

namespace NamedPipe.Messages
{
    [Serializable]
    public class PrinterSettingChanged
    {
        public long DeviceId { get; set; }
        public string PrinterName { get; set; }
        public string OldName { get; set; }
        public string Ip { get; set; }

    }
}
