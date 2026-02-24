using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "ExceptionRecord")]
[Database("Printer")]
public class ExceptionRecord : BaseEntity<int>
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public override int Id { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }


    //public string Source { get; set; }
}