namespace PrinterService.Models;

public class PrinterInfo
{
    public string Ip { get; set; }
    public string PrinterName { get; set; }

    /// <summary>
    ///     总打印计数
    /// </summary>
    public int PrtMarkerLifeCount { get; set; }

    /// <summary>
    ///     本次开机后计数
    /// </summary>
    public int PrtMarkerPowerOnCount { get; set; }
}