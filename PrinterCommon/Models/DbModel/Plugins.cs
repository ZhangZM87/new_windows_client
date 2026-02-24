using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "Plugins")]
[Database("Printer")]
public class Plugins
{
    [Column(IsPrimary = true)] public long DeviceId { get; set; }

    public string Code { get; set; }
    public string PastDate { get; set; }
    public int? Status { get; set; }
    public int? RunStatus { get; set; }
    public string Item1 { get; set; }
    public string Item2 { get; set; }
    public string Item3 { get; set; }
    public string Item4 { get; set; }
}