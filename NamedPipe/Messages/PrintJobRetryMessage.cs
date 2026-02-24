using System;

namespace NamedPipe.Messages;

[Serializable]
public class PrintJobRetryMessage
{
    public string Id { get; set; }
}