using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "Users")]
[Database("Printer")]
public class User : BaseEntity<string>
{
    [Column(IsPrimary = true)] public override string Id { get; set; }

    public string DeviceSn { get; set; }
    public string Password { get; set; }
    public string DeviceOldSn { get; set; }
    public string Item1 { get; set; }
    public string Item2 { get; set; }
    public string Item3 { get; set; }
    public string Item4 { get; set; }
}