using Autofac;
using CustomControlLibrary.Factory;
using CustomControlLibrary.Library;
using HandyControl.Controls;
using PrinterFeeder.Library;
using PrinterUtility.Util;
using Scaner;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using DrawingImage = PrinterFeeder.Library.DrawingImage;

namespace PrinterFeeder.Dialog;

/// <summary>
///     PhotoPopup.xaml 的交互逻辑
/// </summary>
public partial class PhotoPopup : IDisposable
{
    // 指定视频文件的路径

    private static readonly string VideoFilePath =
        Path.Combine(Directory.GetCurrentDirectory(), "Resource", "CardScan.wmv");

    private readonly MediaPlayer mediaPlayer = new();
    private readonly IScan scan;

    public PhotoPopup(string title)
    {
        InitializeComponent();
        InitializeCountdownTimer();
        scanTitle.Text = title;

        scan = App.Container.Resolve<IScan>();
        scan.ScanFileEnd += Scanner_ScanFileEnd;
        scan.ScannerEnd += Scanner_ScannerEnd;
        scan.ScannerFail += Scanner_ScannerFail;
        mediaElement.Source = new Uri(VideoFilePath, UriKind.Absolute);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler EndScaning;
    public event EventHandler EndAudio;
    public event EventHandler CloseMedia;

    private void InitializeCountdownTimer()
    {
        PopupCountdown.Instance.ResetTime();
        PopupCountdown.Instance.Start();
        PopupCountdown.Instance.CountdownFinished += (_, _) => ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 启动自动播放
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
        startScan.Visibility = Visibility.Visible;
        CancelBtn.Visibility = Visibility.Visible;
        scaning.Visibility = Visibility.Collapsed;
    }

    private void Start_Scan(object sender, RoutedEventArgs e)
    {
        CloseMedia?.Invoke(this, EventArgs.Empty);
        if (scan.Scaning())
        {
            Growl.Warning("请等待扫描仪准备完毕！");
            return;
        }

        CountdownTimer.Instance.ResetTime();
        EndAudio?.Invoke(this, EventArgs.Empty);
        mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/Scanning.MP3"));
        mediaPlayer.Volume = 1f;
        mediaPlayer.Play();
        DrawingImage.GetFilePath();
        //await Task.Run(() => new ScannerJob(filepath));
        startScan.Visibility = Visibility.Collapsed;
        scaning.Visibility = Visibility.Visible;
        _ = Task.Run(() => scan.StartConsoleScan(false, removeAsh: Properties.Settings.Default.RemoveAsh));
    }

    private void Scanner_ScannerEnd(object sender, EventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            _ = VoiceUtil.Play("pack://siteoforigin:,,,/Resource/FinishScan.MP3");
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
        var info = GrowlInfoFactory.Create(message, 5, "previewMessage");
        Growl.Warning(info);
        Dispatcher.Invoke(() => { mediaPlayer.Stop(); });
        Cancel_Scan(this, null);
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

    ~PhotoPopup()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}