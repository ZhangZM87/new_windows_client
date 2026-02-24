using Autofac;
using CustomControlLibrary.Factory;
using CustomControlLibrary.Library;
using HandyControl.Controls;
using PrinterScan.Library;
using PrinterUtility.Util;
using Scaner;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace PrinterScan.Dialog;

/// <summary>
///     PhotoPopup.xaml 的交互逻辑
/// </summary>
public partial class PhotoPopup
{
    private static readonly string VideoFilePath =
        Path.Combine(Directory.GetCurrentDirectory(), "Resource", "CardScan.wmv");

    private readonly MediaPlayer mediaPlayer = new();
    private readonly IScan scan;

    public PhotoPopup(string title)
    {
        InitializeComponent();
        startScan.Visibility = Visibility.Visible;
        CancelBtn.Visibility = Visibility.Visible;
        scaning.Visibility = Visibility.Collapsed;
        InitializeCountdownTimer();
        scanTitle.Text = title;
        scan = App.Container.Resolve<IScan>();
        scan.ScanFileEnd += Scanner_ScanFileEnd;
        scan.ScannerEnd += Scanner_ScannerEnd;
        scan.ScannerFail += Scanner_ScannerFail;

    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler EndScaning;
    public event EventHandler EndAudio;
    public event EventHandler CloseMedia;

    private void InitializeCountdownTimer()
    {
        PopupCountdown.Instance.ResetTime();
        PopupCountdown.Instance.CountdownFinished += (s, e) => ChildWindowCancel?.Invoke(s, e);
        PopupCountdown.Instance.Start();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 指定视频文件的路径

        mediaElement.Source = new Uri(VideoFilePath, UriKind.Absolute);
        mediaElement.Play();
    }

    private void Window_Unloaded(object sender, RoutedEventArgs e)
    {
        Close_Media();
    }

    private void mediaElement_MediaEnded(object sender, RoutedEventArgs e)
    {
        // 当视频播放结束时，重新开始播放
        mediaElement.Position = TimeSpan.Zero;
        mediaElement.Play();
    }

    private void Cancel_Scan(object sender, RoutedEventArgs e)
    {
        scan.StopConsoleScan();
        PopupCountdown.Instance.Stop();
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void Start_Scan(object sender, RoutedEventArgs e)
    {
        CloseMedia?.Invoke(this, EventArgs.Empty);
        if (scan.Scaning())
        {
            Growl.Warning(LangHelper.GetLocalizedString("ScannerReady"));
            return;
        }

        CountdownTimer.Instance.ResetTime();
        EndAudio?.Invoke(this, EventArgs.Empty);
        mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceScanning")));
        mediaPlayer.Volume = 1f;
        mediaPlayer.Play();
        //await Task.Run(() => new ScannerJob(filepath));
        startScan.Visibility = Visibility.Collapsed;
        scaning.Visibility = Visibility.Visible;
        _ = Task.Run(() => scan.StartConsoleScan(false, removeAsh: Properties.Settings.Default.RemoveAsh));
    }

    private void Scanner_ScannerEnd(object sender, EventArgs e)
    {
        Dispatcher.BeginInvoke(() =>
        {
            _ = VoiceUtil.Play(LangHelper.GetLocalizedString("VoiceFinishScan"));
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
            EndScaning?.Invoke(this, EventArgs.Empty);
        });
    }

    private void Scanner_ScanFileEnd(object sender, ScanEventArgs e)
    {
        GlobalVariables.Add(e.FilePath);
    }

    private void Scanner_ScannerFail(object sender, ScannerFailEventArgs e)
    {
        var message = LangHelper.GetLocalizedString(e.ErrMessage, formatArgs: e.Param);
        if (string.IsNullOrEmpty(message))
        {
            message = e.ErrMessage;
        }
        Growl.Warning(GrowlInfoFactory.Create(message, 5));
        Dispatcher.Invoke(() =>
        {
            mediaPlayer.Stop();
            PopupCountdown.Instance.Stop();
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
        });
    }

    private static bool IsFileLocked(string filePath)
    {
        try
        {
            using var fileStream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            fileStream.Close();
            return false;
        }
        catch (IOException)
        {
            return true;
        }
    }

    private void Close_Media()
    {
        mediaPlayer.Stop();
        mediaPlayer.Close();
    }
}