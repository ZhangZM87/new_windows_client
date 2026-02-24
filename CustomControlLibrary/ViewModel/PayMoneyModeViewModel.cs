using CustomControlLibrary.Enums;

namespace CustomControlLibrary.ViewModel;

public class PayMoneyModeViewModel : SelectableViewModel
{
    private string _tip;
    public string Tip
    {
        get => _tip;
        set => SetProperty(ref _tip, value, nameof(Tip));
    }

    private string _icon;
    public string Icon
    {
        get => _icon;
        set => SetProperty(ref _icon, value, nameof(Icon));
    }

    private string _payModeText;
    public string PayModeText
    {
        get => _payModeText;
        set => SetProperty(ref _payModeText, value, nameof(PayModeText));
    }


    private PayMoneyEnum _payMode;
    public PayMoneyEnum PayMode
    {
        get => _payMode;
        set => SetProperty(ref _payMode, value, nameof(PayMode));
    }


    private string _image;
    public string Image
    {
        get => _image;
        set => SetProperty(ref _image, value, nameof(Image));
    }



    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value, nameof(IsLoading));
    }



}