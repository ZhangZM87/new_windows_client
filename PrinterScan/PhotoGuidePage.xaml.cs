using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CustomControlLibrary.Library;
using PrinterScan.Library;

namespace PrinterScan;

/// <summary>
///     PhotoUploadWindow.xaml 的交互逻辑
/// </summary>
public partial class PhotoGuidePage : Page
{
    private MediaPlayer mediaPlayer = new();
    //public event EventHandler GoHome;

    public PhotoGuidePage()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        GlobalVariables.GlobalStringList.Clear();
    }

    public event EventHandler GoReadPage;

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        init();
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        DataContext = null;
        CloseMedia();
    }

    private void init()
    {
        if (mediaPlayer != null && mediaPlayer.Source != null)
        {
            mediaPlayer.Play();
        }
        else
        {
            mediaPlayer = new MediaPlayer();
            mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceCardReader")));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Position = TimeSpan.Zero;
            //mediaPlayer.MediaEnded += CloseMedia;
            mediaPlayer.Play();
        }
    }

    private void InitializeCountdownTimer()
    {
        //CountdownTimer.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        CountdownTimer.Instance.ResetTime();
    }

    private void GoRead(object sender, EventArgs e)
    {
        GoReadPage?.Invoke(this, new EventArgs());
    }

    private void CloseMedia()
    {
        mediaPlayer.Stop();
        mediaPlayer.Close();
    }
}