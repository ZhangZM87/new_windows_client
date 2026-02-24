using Autofac;
using CommunityToolkit.Mvvm.Messaging;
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
using Window = System.Windows.Window;

namespace PrinterFeeder.Dialog;

public partial class ScanPopup : Window, IDisposable
{
    private readonly ILog _log = LogManager.GetLogger(typeof(ScanPopup));
    private readonly MediaPlayer _mediaPlayer = new();
    private readonly IScan _scan;
    private readonly string _type;
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    //private Thread _thread;
    private ScanSizeEnum _scanSize;
    //private readonly ManualResetEvent _scanCompletedEvent = new ManualResetEvent(false);
    public ScanPopup(IScan scan, string type = "scan")
    {
        InitializeComponent();
        Height = SystemParameters.PrimaryScreenWidth;
        Width = SystemParameters.PrimaryScreenHeight;
        InitializeCountdownTimer();
        // 初始化一下预览页面
        App.Container.ResolveNamed<CopyPreviewPage>(type);
        _type = type;
        _scan = scan;
        _scan.ScanFileEnd += Scanner_ScanFileEnd;
        _scan.ScannerEnd += Scanner_ScannerEnd;
        _scan.ScannerFail += Scanner_ScannerFail;
        // 指定视频文件的路径
        var currentDirectory = Directory.GetCurrentDirectory();
        var videoFilePath = Path.Combine(currentDirectory, "Resource", "WordScan.wmv");
        mediaElement.Source = new Uri(videoFilePath, UriKind.Absolute);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler EndScaning;
    public event EventHandler EndTime;
    public event EventHandler EndAudio;

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 启动自动播放
        mediaElement.Play();
        //_thread = new Thread(StartThread);
        //_thread.SetApartmentState(ApartmentState.STA);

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
        _scan.StopConsoleScan();
        _mediaPlayer.Stop();
        EndAudio?.Invoke(this, EventArgs.Empty);
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
        startScan.Visibility = Visibility.Visible;
        CancelBtn.Visibility = Visibility.Visible;
        scaning.Visibility = Visibility.Collapsed;
        PopupCountdown.Instance.Stop();
        Close();
    }

    private void Start_Scan(object sender, RoutedEventArgs e)
    {
        if (sender is not Border border)
        {
            return;
        }
        try
        {
            if (_scan.Scaning())
            {
                Growl.Warning("请等待扫描仪准备完毕！");
                return;
            }

            CountdownTimer.Instance.ResetTime();
            EndAudio?.Invoke(this, EventArgs.Empty);
            _mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/Scanning.MP3"));
            _mediaPlayer.Volume = 1f;
            _mediaPlayer.Play();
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
            Task.Run(() => StartThread(isA3: isA3));
            //_thread.Start();
            startScan.Visibility = Visibility.Collapsed;
            scaning.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            _log.Error("Start_Scan", ex);
        }
    }

    private async void StartThread(bool isA3)
    {
        await _scan.StartConsoleScan(false, isA3: isA3, removeAsh: Properties.Settings.Default.RemoveAsh);
    }

    private void Scanner_ScanFileEnd(object sender, ScanEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            _log.Info($"filepath :{e.FilePath}");
            GlobalVariables.Add(e.FilePath);
            //_scanCompletedEvent.Set();
        });
    }

    private void Scanner_ScannerEnd(object sender, EventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            _log.Info("Scanner End");
            _log.Info("mutex End");
            //_scanCompletedEvent.Set();
            EndScaning?.Invoke(this, EventArgs.Empty);
            messenger?.Send(new ScanNewFileMessage(GlobalVariables.GlobalStringList, _type));
        });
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
        Dispatcher.Invoke(() =>
        {
            _log.Info("Scanner Fail");
            EndScaning?.Invoke(this, EventArgs.Empty);
            //_scanCompletedEvent.Set();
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
    }

    ~ScanPopup()
    {
        _scan.ScanFileEnd -= Scanner_ScanFileEnd;
        _scan.ScannerEnd -= Scanner_ScannerEnd;
        _scan.ScannerFail -= Scanner_ScannerFail;
        Dispose();
    }
}