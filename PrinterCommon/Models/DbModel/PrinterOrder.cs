using System;
using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "PrinterOrder")]
[Database("Printer")]
public class PrinterOrder : BaseEntity<int>
{
    [Column(IsPrimary = true)] public override int Id { get; set; }

    public int? Status { get; set; }
    public DateTime? PrinterTime { get; set; }
}