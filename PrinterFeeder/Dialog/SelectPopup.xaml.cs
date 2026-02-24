using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Factory;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Enum;
using PrinterFeeder.Library;
using PrinterFeeder.Services;
using Scaner;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GlobalScanStatus = PrinterCommon.Statics.GlobalScanStatus;
using Window = System.Windows.Window;

namespace PrinterFeeder.Dialog;

public partial class SelectPopup : Window, IDisposable
{
    private readonly IScan _scan;

    //public event EventHandler GoHome;
    private readonly ILog log = LogManager.GetLogger(typeof(SelectPopup));
    private readonly MediaPlayer mediaPlayer = new();

    // 主页面消息
    private readonly string messageToken = "MainGrowl";
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    //private Thread thread;
    public string Type = "scan";

    public SelectPopup(IScan scan)
    {
        _scan = scan;
        _scan.ScanFileEnd += Scanner_ScanFileEnd;
        _scan.ScannerEnd += Scanner_ScannerEnd;
        _scan.ScannerFail += Scanner_ScannerFail;
        InitializeComponent();
        Height = SystemParameters.PrimaryScreenWidth;
        Width = SystemParameters.PrimaryScreenHeight;
        InitializeCountdownTimer();
        // 初始化一下预览页面
        App.Container.ResolveNamed<CopyPreviewPage>("feeder");
        App.Container.ResolveNamed<CopyPreviewPage>("scan");

        // 指定视频文件的路径
        var currentDirectory = Directory.GetCurrentDirectory();
        var videoFilePath = Path.Combine(currentDirectory, "Resource", "WordScan.wmv");
        mediaElement.Source = new Uri(videoFilePath, UriKind.Absolute);
        feederMediaElement.Source = new Uri(videoFilePath, UriKind.Absolute);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler EndScaning;
    public event EventHandler EndTime;
    public event EventHandler EndAudio;
    private ScanSizeEnum _scanSize;
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        mediaElement.Play();
        feederMediaElement.Play();
        //thread = new Thread(StartThread);
        //thread.SetApartmentState(ApartmentState.STA);

        //mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/feederScan.MP3"));
        //mediaPlayer.Volume = 1f;
        //mediaPlayer.Play();

        _scanSize = ClassifyService.CanScanSize();
        switch (_scanSize)
        {
            case PrinterCommon.Enum.ScanSizeEnum.All:
                SelectSize.Visibility = Visibility.Visible;
                break;
            case PrinterCommon.Enum.ScanSizeEnum.A3:
            case PrinterCommon.Enum.ScanSizeEnum.A4:
                SelectSize.Visibility = Visibility.Collapsed;
                SelectFedderSize.Visibility = Visibility.Collapsed;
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
        feederMediaElement.Position = TimeSpan.Zero;
        feederMediaElement.Play();
    }

    private void Cancel_Scan(object sender, RoutedEventArgs e)
    {
        _scan.StopConsoleScan();
        EndAudio?.Invoke(this, EventArgs.Empty);
        mediaPlayer.Stop();
        //EndScaning?.Invoke(this, EventArgs.Empty);
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
        Close();
        Dispose();
    }

    private void Start_Scan(object sender, RoutedEventArgs e)
    {
        if (sender is not Border border)
        {
            return;
        }
        try
        {
            titleTxt.Text = "正在扫描";
            if (_scan.Scaning())
            {
                Growl.Warning("请等待扫描仪准备完毕！");
                return;
            }

            GlobalScanStatus.type = "scan";
            CountdownTimer.Instance.ResetTime();
            EndAudio?.Invoke(this, EventArgs.Empty);
            mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/Scanning.MP3"));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
            //thread.Start(false);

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
            //thread.Start(true);
            Task.Run(() => StartThread(false, isA3: isA3));
            startScan.Visibility = Visibility.Collapsed;
            scaning.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            log.Error($"Start_Scan ex {ex}");
            Scanner_ScannerFail(this, new ScannerFailEventArgs(ex.Message));
        }
    }

    private void Start_Feeder(object sender, RoutedEventArgs e)
    {
        if (sender is not Border border)
        {
            return;
        }
        try
        {
            titleTxt.Text = "输稿器正在扫描";
            if (_scan.Scaning())
            {
                Growl.Warning("请等待扫描仪准备完毕！");
                return;
            }

            GlobalScanStatus.type = "feeder";
            CountdownTimer.Instance.ResetTime(600);
            PopupCountdown.Instance.ResetTime(360);
            EndAudio?.Invoke(this, EventArgs.Empty);
            mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/feederScanning.MP3"));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();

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
            //thread.Start(true);
            Task.Run(() => StartThread(true, isA3: isA3));
            startScan.Visibility = Visibility.Collapsed;
            scaning.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            log.Error("Start_Feeder ,ex {ex}");
            Scanner_ScannerFail(this, new ScannerFailEventArgs(ex.Message));
        }
    }

    private async void StartThread(object parameter, bool isA3)
    {
        try
        {
            var isFedder = bool.Parse(parameter.ToString());

            #region canner 扫描

            var result = await _scan.StartConsoleScan(isFedder, isA3: isA3,removeAsh: Properties.Settings.Default.RemoveAsh);

            #endregion

            if (result)
                return;
        }
        catch (Exception ex)
        {
            log.Error(ex);
            Scanner_ScannerFail(this, new ScannerFailEventArgs(ScanErrorCodes.SE1005));
        }
    }

    private void Scanner_ScanFileEnd(object sender, ScanEventArgs e)
    {
        log.Info($"filepath:{e.FilePath}");
        GlobalVariables.Add(e.FilePath);
    }

    private void Scanner_ScannerEnd(object sender, EventArgs e)
    {
        log.Info("FileCount：" + GlobalVariables.GlobalStringList.Count);
        Dispatcher.Invoke(() =>
        {
            log.Info(
                $"Scan File Count：{GlobalVariables.GlobalStringList.Count} GlobalStringList[0]: {GlobalVariables.GlobalStringList}"
            );
            Close();
            EndScaning?.Invoke(this, EventArgs.Empty);
        });
        messenger?.Send(
            new ScanNewFileMessage(GlobalVariables.GlobalStringList, GlobalScanStatus.type)
        );
        log.Info("mutex End");
    }

    private void Scanner_ScannerFail(object sender, ScannerFailEventArgs e)
    {
        var message = LangHelper.GetLocalizedString(e.ErrMessage, formatArgs: e.Param);
        if (string.IsNullOrEmpty(message))
        {
            message = e.ErrMessage;
        }
        var info = GrowlInfoFactory.Create(message, 5);
        info.Token = messageToken;
        Growl.Warning(info);

        log.Warn($"Scanner Fail GlobalScanStatus.IsScaning = {_scan.Scaning()}");
        Dispatcher.Invoke(() =>
        {
            mediaPlayer.Stop();
            EndScaning?.Invoke(this, EventArgs.Empty);
            Close();
        });
    }

    private void InitializeCountdownTimer()
    {
        PopupCountdown.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        PopupCountdown.Instance.Stop();
        PopupCountdown.Instance.ResetTime();
        PopupCountdown.Instance.Start();
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        startScan.Visibility = Visibility.Collapsed;
        CancelBtn.Visibility = Visibility.Collapsed;
        scaning.Visibility = Visibility.Visible;
        EndTime?.Invoke(this, EventArgs.Empty);
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    ~SelectPopup()
    {
        _scan.ScanFileEnd -= Scanner_ScanFileEnd;
        _scan.ScannerEnd -= Scanner_ScannerEnd;
        _scan.ScannerFail -= Scanner_ScannerFail;
        Dispose();
    }
}