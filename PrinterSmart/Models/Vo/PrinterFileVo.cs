using System;
using PrinterSmart.Enum;
using PrinterSmart.ViewModel;

namespace PrinterSmart.Models.Vo;

public class PrinterFileVo : BaseViewModel
{
    private bool _isDownLoaded;
    private FileReceivingStatus _receivingStatus;
    public int Id { get; set; }
    public string DeviceSN { get; set; }
    public string Code { get; set; }
    public int FileId { get; set; }
    public string FileUrl { get; set; }
    public string LocalPath { get; set; }
    public string FileName { get; set; }
    public DateTime CreatedAt { get; set; }


    public bool IsDownLoaded
    {
        get => _isDownLoaded;
        set => SetProperty(ref _isDownLoaded, value);
    }

    public int Status { get; set; }
    public int Deleted { get; set; }

    /// <summary>
    ///     文件下载状态
    /// </summary>
    public FileReceivingStatus ReceivingStatus
    {
        get => _receivingStatus;
        set => SetProperty(ref _receivingStatus, value);
    }

    public string Item1 { get; set; }
    public string Item2 { get; set; }
    public string Item3 { get; set; }
    public string Item4 { get; set; }
}