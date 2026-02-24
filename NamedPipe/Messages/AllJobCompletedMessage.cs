using System;

namespace NamedPipe.Messages;
[Serializable]
public class AllJobCompletedMessage
{
    public string PrinterName { get; set; }
    public string DeviceName { get; set; }
}