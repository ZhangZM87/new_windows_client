using System;

namespace NamedPipe.Messages;

[Serializable]
public class PrinterMonitorMessage
{

}
[Serializable]
public class PrinterMonitorStatusMessage
{
    public string MonitorVersion { get; set; }
    public bool HasError { get; set; }
    public string ErrMessage { get; set; }
}

[Serializable]
public class PrinterMonitorUpdateMessage
{

    /// <summary>
    ///    更新包地址
    /// </summary>
    public string ElfFile
    {
        get; set;
    }

    /// <summary>
    ///     配置文件地址
    /// </summary>
    public string ConfigFile
    {
        get; set;
    }

    /// <summary>
    ///     配置文件地址
    /// </summary>
    public bool AutoUpdate
    {
        get; set;
    }
}