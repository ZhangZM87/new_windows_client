using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "ErrorQueue")]
[Database("Queue")]
public class ErrorQueue : BaseEntity<int>
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public override int Id { get; set; }

    [Column(IsNullable = true)] public int AlertCode { get; set; }

    public string ErrorOrigin { get; set; }
    public string JobId { get; set; }
}