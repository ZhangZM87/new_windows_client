using System;
using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "Queue")]
[Database("Queue")]
public class Queue : BaseEntity<int>
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public override int Id { get; set; }

    public string Key { get; set; }
    public string Content { get; set; }
    public int? Status { get; set; }
    public DateTime ExecuteTime { get; set; }
}