using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;
using System;

namespace PrinterCommon.Models.DbModel;
[Table(Name = "OrderVideo")]
[Database("Printer")]
public class OrderVideo : BaseEntity<string>
{
    [Column(IsPrimary = true)]
    public override string Id { get; set; }

    public string OrderVideoPath { get; set; }
    /// <summary>
    /// 订单开始记录时间
    /// </summary>
    public DateTime? StartTime { get; set; }
    /// <summary>
    /// 订单结束记录时间
    /// </summary
    public DateTime? EndTime { get; set; }
    /// <summary>
    /// 是否同步至服务端
    /// </summary>
    public bool IsSync { get; set; }
    ///// <summary>
    ///// 视频是否上传
    ///// </summary>
    //public bool IsUpload { get; set; }
}
