using PrinterSmart.ViewModel;

namespace PrinterSmart.Dialog;

/// <summary>
///     消息提示框，全局只有一个
/// </summary>
public sealed partial class MessagePopup
{
    public MessagePopup(MessagePopupViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}