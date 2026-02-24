using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "Settings")]
[Database("Printer")]
public class Settings : BaseEntity<int>
{
    public override int Id { get; set; } 
    [Column(IsPrimary = true)] 
    public string Key { get; set; }

    public string Value { get; set; }
    public string Item1 { get; set; }
    public string Item2 { get; set; }
    public string Item3 { get; set; }
    public string Item4 { get; set; }
}