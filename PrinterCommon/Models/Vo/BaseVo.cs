using System;

namespace PrinterCommon.Models.Vo;

public class BaseVo<TId>
{
    public virtual TId Id { get; set; }
    public DateTime? CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }

    public bool Deleted { get; set; }
}