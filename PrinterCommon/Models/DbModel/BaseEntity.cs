using System;
using FreeSql.DataAnnotations;

namespace PrinterCommon.Models.DbModel;

public class BaseEntity<TId>
{
    public virtual TId Id { get; set; }
    public DateTime? CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }

    [Column(DbType = "BOOLEAN default false")]
    public bool Deleted { get; set; }

}