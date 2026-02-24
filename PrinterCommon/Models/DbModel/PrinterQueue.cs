using System;
using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "PrinterQueue")]
[Database("Printer")]
public class PrinterQueue : BaseEntity<long>
{
    [Column(IsPrimary = true)] public override long Id { get; set; }

    public int? Status { get; set; }
    public int? JobId { get; set; }
    public DateTime? PrinterTime { get; set; }
}