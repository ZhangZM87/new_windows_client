using System;
using PrinterCommon.Models.DbModel;

namespace NamedPipe.Messages;

/// <summary>
///     等待打印任务
/// </summary>
[Serializable]
public class PendingPrintTask
{
    public string Id { get; set; }

    /// <summary>
    ///     订单号
    /// </summary>
    public string OrderNo { get; set; }

    public string DeviceId { get; set; }

    public bool Sync { get; set; }

    public string FilePath { get; set; }

    public string FileUrl { get; set; }

    public string LocalPath { get; set; }

    public string DeviceName { get; set; }

    /// <summary>
    ///     打印份数
    /// </summary>
    public int? Copies { get; set; }

    /// <summary>
    ///     已打印份数
    /// </summary>
    public int PrintedCopies { get; set; }

    /// <summary>
    ///     总页数
    /// </summary>
    public int TotalPages { get; set; }


    /// <summary>
    ///     已打印页数
    /// </summary>
    public int PrintedPages { get; set; }

    public TaskStatus TaskStatus { get; set; }

    /// <summary>
    ///     其他信息
    /// </summary>
    public string Information { get; set; }


    public DateTime CreateTime
    {
        get;
        set;
    }
}