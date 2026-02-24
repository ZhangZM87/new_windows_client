namespace PrinterCommon.Models.DbModel;

public enum TaskStatus : byte
{
    /// <summary>
    ///     无状态
    /// </summary>
    None = 0,

    /// <summary>
    ///     等待下载
    /// </summary>
    WaitingDownload,

    /// <summary>
    ///     开始下载
    /// </summary>
    BeginDownload,

    /// <summary>
    ///     重试
    /// </summary>
    Retry,

    /// <summary>
    ///     下载失败
    /// </summary>
    DownloadFailed,

    /// <summary>
    ///     已下载
    /// </summary>
    Downloaed,

    /// <summary>
    ///     等待打印
    /// </summary>
    WaitingPrint,

    /// <summary>
    ///     准备开始打印
    /// </summary>
    ReadyForPlayPrint,

    /// <summary>
    ///     开始打印
    /// </summary>
    BeginPrint,

    /// <summary>
    ///     打印中
    /// </summary>
    Printing,

    /// <summary>
    ///     打印失败
    /// </summary>
    PrintFail,

    /// <summary>
    ///     打印完成
    /// </summary>
    Printed,

    /// <summary>
    ///     失败
    /// </summary>
    Failure,

    /// <summary>
    ///     主动删除
    /// </summary>
    Deleted,
    /// <summary>
    /// 打印超时
    /// </summary>
    Timeout,

    /// <summary>
    /// 已发送至打印机
    /// </summary>
    SendToPrinter,

    /// <summary>
    /// 打印异常
    /// </summary>
    Exception,

    /// <summary>
    /// 打印机异常，任务转发
    /// </summary>
    Failover,

    /// <summary>
    /// 打印任务取消
    /// </summary>
    Canceled

}