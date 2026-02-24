using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PrinterFeeder.Library;

namespace PrinterFeeder;

/// <summary>
///     PhotoUploadWindow.xaml 的交互逻辑
/// </summary>
public partial class PhotoGuidePage : Page
{
    private MediaPlayer _mediaPlayer = new();

    public PhotoGuidePage()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        GlobalVariables.GlobalStringList.Clear();
    }

    public event EventHandler GoReadPage;

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        Init();
    }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        CloseMedia();
    }

    private void Init()
    {
        if (_mediaPlayer != null && _mediaPlayer.Source != null)
        {
            _mediaPlayer.Play();
        }
        else
        {
            _mediaPlayer = new MediaPlayer();
            _mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/CardReader.MP3"));
            _mediaPlayer.Volume = 1f;
            _mediaPlayer.Position = TimeSpan.Zero;
            //mediaPlayer.MediaEnded += CloseMedia;
            _mediaPlayer.Play();
        }
    }

    private void InitializeCountdownTimer()
    {
        //CountdownTimer.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        CountdownTimer.Instance.ResetTime();
    }

    private void GoRead(object sender, EventArgs e)
    {
        GoReadPage?.Invoke(this, EventArgs.Empty);
    }

    private void CloseMedia()
    {
        _mediaPlayer.Stop();
        _mediaPlayer.Close();
    }
}