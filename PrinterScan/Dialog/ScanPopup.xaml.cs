using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Enum;
using PrinterScan.Library;
using PrinterScan.Services;
using Scaner;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DrawingImage = PrinterScan.Library.DrawingImage;

namespace PrinterScan.Dialog;

public partial class ScanPopup
{
    private static readonly IMessenger messenger = App.Container?.Resolve<IMessenger>();
    private readonly ILog _log = LogManager.GetLogger(typeof(ScanPopup));

    private readonly MediaPlayer _mediaPlayer = new();
    private readonly List<string> files = new();

    private readonly IScan scan;

    //public event EventHandler GoHome;
    private string _filepath;
    public bool IsListener;
    private ScanSizeEnum _scanSize;
    public ScanPopup()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        // todo
        scan = App.Container.Resolve<IScan>();
        scan.ScanFileEnd += Scanner_ScanFileEnd;
        scan.ScannerEnd += Scanner_ScannerEnd;
        scan.ScannerFail += Scanner_ScannerFail;
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler EndScaning;
    public event EventHandler EndTime;
    public event EventHandler EndAudio;

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 指定视频文件的路径
        var currentDirectory = Directory.GetCurrentDirectory();
        var videoFilePath = Path.Combine(currentDirectory, "Resource", "WordScan.wmv");
        mediaElement.Source = new Uri(videoFilePath, UriKind.Absolute);
        // 启动自动播放
        mediaElement.Play();

        _scanSize = ClassifyService.CanScanSize();
        switch (_scanSize)
        {
            case PrinterCommon.Enum.ScanSizeEnum.All:
                SelectSize.Visibility = Visibility.Visible;
                break;
            case PrinterCommon.Enum.ScanSizeEnum.A3:
            case PrinterCommon.Enum.ScanSizeEnum.A4:
                SelectSize.Visibility = Visibility.Collapsed;
                break;
            default:
                break;
        }
    }

    private void mediaElement_MediaEnded(object sender, RoutedEventArgs e)
    {
        // 当视频播放结束时，重新开始播放
        mediaElement.Position = TimeSpan.Zero;
        mediaElement.Play();
    }

    private void Cancel_Scan(object sender, RoutedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            scan.StopConsoleScan();
            PopupCountdown.Instance.Stop();
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
            EndAudio?.Invoke(this, EventArgs.Empty);
            mediaElement.Close();
            _mediaPlayer.Close();
            IsListener = false;
            startScan.Visibility = Visibility.Visible;
            CancelBtn.Visibility = Visibility.Visible;
            scaning.Visibility = Visibility.Collapsed;
        });
    }

    private async void Start_Scan(object sender, RoutedEventArgs e)
    {
        if (sender is not Border border)
        {
            return;
        }
        try
        {
            if (scan.Scaning())
            {
                Growl.Warning(LangHelper.GetLocalizedString("ScannerReady"));
                return;
            }

            CountdownTimer.Instance.ResetTime();
            EndAudio?.Invoke(this, EventArgs.Empty);
            _mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceScanning")));
            _mediaPlayer.Volume = 1f;
            _mediaPlayer.Play();
            _filepath = DrawingImage.GetFilePath();
            //await Task.Run(() => new ScannerJob(_filepath));
            if (File.Exists(_filepath) && !IsFileLocked(_filepath)) return;
            if (scan.Scaning())
            {
                Growl.Warning(LangHelper.GetLocalizedString("ScannerPreparing"));
                return;
            }

            startScan.Visibility = Visibility.Collapsed;
            scaning.Visibility = Visibility.Visible;
            IsListener = true;

            var isA3 = false;
            switch (_scanSize)
            {
                case PrinterCommon.Enum.ScanSizeEnum.All:
                    isA3 = border.Tag.ToString() == "A3";
                    break;
                case PrinterCommon.Enum.ScanSizeEnum.A3:
                    isA3 = true; 
                    break;
                case PrinterCommon.Enum.ScanSizeEnum.A4:
                    isA3 = false;
                    break;
                default:
                    break;
            }


            await Task.Run(() => scan.StartConsoleScan(false, isA3: isA3, removeAsh: Properties.Settings.Default.RemoveAsh));
        }
        catch (Exception ex)
        {
            Growl.Warning(ex.Message);
            _log.Error($"Start_Scan ex{ex}");
        }
    }

    private void Scanner_ScannerEnd(object sender, EventArgs e)
    {
        IsListener = false;
        files.ForEach(GlobalVariables.Add);
        Dispatcher.Invoke(() =>
        {
            _mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceFinishScan")));
            _mediaPlayer.Volume = 1f;
            _mediaPlayer.Play();
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
            EndScaning?.Invoke(this, EventArgs.Empty);
            messenger?.Send(new ScanNewFileMessage(files, "scan"));
        });
        _log.Info("扫描完成。。。。");
    }


    private void Scanner_ScanFileEnd(object sender, ScanEventArgs e)
    {
        files.Add(e.FilePath);
    }

    private void Scanner_ScannerFail(object sender, ScannerFailEventArgs e)
    {
        var message = LangHelper.GetLocalizedString(e.ErrMessage, formatArgs: e.Param);
        if (string.IsNullOrEmpty(message))
        {
            message = e.ErrMessage;
        }
        //var info = GrowlInfoFactory.Create(e.ErrMessage, 5, "previewMessage");
        Growl.WarningGlobal(message);
        Dispatcher.Invoke(() => { _mediaPlayer.Stop(); });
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

    private void InitializeCountdownTimer()
    {
        PopupCountdown.Instance.Stop();
        PopupCountdown.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        PopupCountdown.Instance.ResetTime();

        PopupCountdown.Instance.Start();
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        IsListener = false;
        startScan.Visibility = Visibility.Collapsed;
        CancelBtn.Visibility = Visibility.Collapsed;
        scaning.Visibility = Visibility.Visible;
        EndTime?.Invoke(this, EventArgs.Empty);
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}