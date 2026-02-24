using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "LocalQueue")]
[Database("Smark")]
[Index("uc_LocalQueue_Name_PrinterTime", "Name,PrinterTime", true)]
public class LocalQueue
{
    public string Name { get; set; }
    public string PrinterTime { get; set; }
}