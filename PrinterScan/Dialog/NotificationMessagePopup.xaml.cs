using System.Windows.Controls;
using PrinterScan.ViewModel;
using XamlAnimatedGif;

namespace PrinterScan.Dialog;

/// <summary>
///     消息提示框，全局只有一个
/// </summary>
public sealed partial class MessagePopup
{
    public MessagePopup(MessagePopupViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        Init();
    }

    private void Init()
    {
        if (DataContext is MessagePopupViewModel model)
            if (model.Uri != null)
            {
                var gif = new Image();
                gif.Width = 500;
                gif.Height = 500;
                AnimationBehavior.SetSourceUri(gif, model.Uri);
                ShowStackPanel.Children.Insert(0, gif);
            }
    }
}