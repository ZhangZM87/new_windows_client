using System;

namespace NamedPipe.Messages;

[Serializable]
public class NewPrintJobMessage
{
    public string PrinterName { get; set; }
    public string DeviceName { get; set; }
}