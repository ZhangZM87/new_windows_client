using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "WaitQueue")]
[Index("uc_WaitQueue_Name_PrinterTime", "Name,PrinterTime", true)]
[Database("Smark")]
public class WaitQueue
{
    public string Name { get; set; }
    public string PrinterTime { get; set; }
}