using System.Collections.Generic;
using PrinterCommon.Enum;

namespace PrinterCommon.Models.Dto;

public class Scanner
{
    public string Name { get; set; }
    public string Id { get; set; }


    public List<string> Resolutions { get; set; }

    /// <summary>
    ///     分辨率
    /// </summary>
    public List<int> DpiCaps { get; set; }

    public ScanDriver Driver { get; set; }

    public override string ToString()
    {
        string dpiCapsDisplay = DpiCaps is { Count: > 0 } ? string.Join(", ", DpiCaps) : "无";
        return $"Id: {Id} --> Name: {Name}, DpiCaps: [{dpiCapsDisplay}]";
    }
}