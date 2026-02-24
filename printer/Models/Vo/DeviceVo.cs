using CustomControlLibrary.ViewModel;
using PrinterCommon.Models.DbModel;

namespace Printer.Models.Vo;

public class DeviceVo : ViewModelBase
{
    private string lastErrorText;

    private string printerName;

    private string runStatusText;

    public long Id { get; set; }
    public string Sn { get; set; }
    public string Name { get; set; }

    /// <summary>
    ///     '多设备类型:1=普通多设备,2=电脑计费桌面端',
    /// </summary>

    public string DeviceMergeType { get; set; }

    /// <summary>
    ///     '设备类型:1=普通设备,2=合并设备',
    /// </summary>
    public string DeviceType { get; set; }


    public DeviceConfig DeviceConfig { get; set; }

    public string PrinterName
    {
        get => printerName;
        set => SetProperty(ref printerName, value,nameof(PrinterName));
    }

    public string LastErrorText
    {
        get => lastErrorText;
        set => SetProperty(ref lastErrorText, value, nameof(LastErrorText));
    }
    //public DateTime? ErrorDate { get; set; }

    public string DeviceQrCode { get; set; }

    public string RunStatusText
    {
        get => runStatusText;
        set => SetProperty(ref runStatusText, value, nameof(RunStatusText));
    }

    public int ActiveStatus { get; set; }
    public int FeederStatus { get; set; }

    /// <summary>
    ///     电脑计费收银台
    /// </summary>
    public bool IsCashier { get; set; }

    /// <summary>
    ///     多设备
    /// </summary>
    public bool IsMultiDevice { get; set; }
}