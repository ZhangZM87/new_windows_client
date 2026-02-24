using CustomControlLibrary.ViewModel;
using PrinterCommon.Models.Vo;

namespace PrinterFeeder.ViewModel;

internal class MainWindowViewModel : ViewModelBase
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

    public bool SwitchFreePrint => deviceInfo?.DeviceConfig is { SwitchFreePrint: true };

    public DeviceInfo deviceInfo { get; set; }
}