using System;

namespace NamedPipe.Messages;

[Serializable]
public class CloudPrinterChangeMessage
{
    public string Data { get; set; }
}

[Serializable]
public struct CloudPrinterAddMessage
{
    public long DeviceId { get; set; }

    public string DeviceType { get; set; }

    public string DeviceMergeType { get; set; }
}

[Serializable]
public struct CloudPrinterRemoveMessage
{
    public long DeviceId { get; set; }
}