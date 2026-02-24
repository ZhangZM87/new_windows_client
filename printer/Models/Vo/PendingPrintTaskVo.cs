using CustomControlLibrary.ViewModel;
using PrinterCommon.Models.DbModel;
using System;

namespace Printer.Models.Vo;

/// <summary>
///     等待打印任务
/// </summary>
public class PendingPrintTaskVo : ViewModelBase
{

    private bool _executing;

    /// <summary>
    ///  执行中
    /// </summary>
    public bool Executing
    {
        get => _executing; set => SetProperty(ref _executing, value, nameof(Executing));
    }

    /// <summary>
    ///     4：新任务3 下载中 2 开始打印 1 打印完成 0 打印失败
    /// </summary>
    private TaskStatus _taskStatus;

    private string _filePath;

    private string _information;

    /// <summary>
    ///     打印完成份数
    /// </summary>
    private int _printedCopies;

    private int _printedPages;

    private string _statusMessage;
    public string Id { get; set; }

    /// <summary>
    ///     订单号
    /// </summary>
    public string OrderNo { get; set; }

    public string DeviceId { get; set; }

    public bool Sync { get; set; }

    public string FilePath
    {
        get => _filePath;
        set => SetProperty(ref _filePath, value);
    }

    public string FileUrl { get; set; }

    public string LocalPath { get; set; }

    public string DeviceName { get; set; }

    /// <summary>
    ///     打印份数
    /// </summary>
    public int? Copies { get; set; }

    public int PrintedCopies
    {
        get => _printedCopies;
        set => SetProperty(ref _printedCopies, value);
    }

    public TaskStatus TaskStatus
    {
        get => _taskStatus;
        set => SetProperty(ref _taskStatus, value);
    }

    /// <summary>
    ///     状态文本
    /// </summary>
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    /// <summary>
    ///     其他信息
    /// </summary>
    public string Information
    {
        get => _information;
        set => SetProperty(ref _information, value);
    }

    /// <summary>
    ///     总页数
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    ///     已打印页数
    /// </summary>
    public int PrintedPages
    {
        get => _printedPages;
        set => SetProperty(ref _printedPages, value);
    }


    public DateTime CreateTime
    {
        get;
        set;
    }
}