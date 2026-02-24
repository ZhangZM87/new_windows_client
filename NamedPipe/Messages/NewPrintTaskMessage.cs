using System;

namespace NamedPipe.Messages;

[Serializable]
public class NewPrintTaskMessage
{
    public string PrinterName { get; set; }
}