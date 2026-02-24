using PrinterCommon.Models.Vo;

namespace PrinterScan.ViewModel;

public class MainWindowViewModel : BaseViewModel
{
    private bool carouselLoading;

    public MainWindowViewModel()
    {
        CarouselLoading = true;
    }

    /// <summary>
    ///     轮播图加载中
    /// </summary>
    public bool CarouselLoading
    {
        get => carouselLoading;
        set => SetProperty(ref carouselLoading, value);
    }

    public bool SwitchFreePrint => deviceInfo.DeviceConfig is { SwitchFreePrint: true };

    public DeviceInfo deviceInfo { get; set; }
}