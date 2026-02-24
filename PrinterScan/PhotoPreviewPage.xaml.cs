using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using CustomControlLibrary.ViewModel;
using log4net;
using PrinterCommon.Statics;
using PrinterScan.Library;

namespace PrinterScan;

/// <summary>
///     PhotoUploadWindow.xaml 的交互逻辑
/// </summary>
public partial class PhotoPreviewPage : Page
{
    private readonly ILog log = LogManager.GetLogger(typeof(PriceWindow));
    private HandyControl.Controls.Dialog dialog;
    private readonly MediaPlayer mediaPlayer = new();

    private readonly PreviewImageModuleViewModel viewModel = new();

    public PhotoPreviewPage()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        DataContext = viewModel;
    }

    public event EventHandler GoOrderIndex;

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            viewModel.Loading = true;
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;

            mainGrid.Width = screenWidth;

            var filePage = GlobalFilePages.FilePages;
            if (filePage.Count == 0) return;
            mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceReaderSuccess")));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.UriSource = new Uri(filePage[0].Url.Replace("https://", "http://"), UriKind.Absolute);
            bitmapImage.EndInit();
            previewCard.Source = bitmapImage;

            var oldBitmapImage = new BitmapImage();
            oldBitmapImage.BeginInit();
            oldBitmapImage.UriSource = new Uri(filePage[0].OldPath, UriKind.Absolute);
            oldBitmapImage.EndInit();
            frondCard.Source = oldBitmapImage;
        }
        finally
        {
            viewModel.Loading = false;
        }
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        CloseMedia();
    }

    private void InitializeCountdownTimer()
    {
        CountdownTimer.Instance.ResetTime();
        //PopupCountdown.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        if (dialog != null) dialog.Close();
    }

    private void Cancel_Scan(object sender, EventArgs e)
    {
        dialog?.Close();
    }

    private void GoPrint(object sender, EventArgs e)
    {
        GoOrderIndex?.Invoke(this, new MyEventArgs(LangHelper.GetLocalizedString("order")));
    }

    private void CloseMedia()
    {
        mediaPlayer.Stop();
        mediaPlayer.Close();
    }
}