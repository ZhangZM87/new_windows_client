using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Factory;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Enum;
using PrinterFeeder.Constant;
using PrinterFeeder.Library;
using PrinterFeeder.Services;
using PrinterUtility.Util;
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

public partial class FeederPopup : Window
{
    //public event EventHandler GoHome;
    private readonly ILog _log = LogManager.GetLogger(typeof(FeederPopup));

    //private string _type = "scan";
    private readonly MediaPlayer _mediaPlayer = new();
    private readonly IScan _scanner;
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();

    private readonly string type = "feeder";
    //private Thread _thread;
    private ScanSizeEnum _scanSize;

    public event EventHandler ChildWindowCancel;
    public event EventHandler EndScaning;
    public event EventHandler EndTime;
    public event EventHandler EndAudio;

    public FeederPopup(IScan scanner)
    {
        _scanner = scanner;
        InitializeComponent();
        InitializeCountdownTimer();
        Height = SystemParameters.PrimaryScreenWidth;
        Width = SystemParameters.PrimaryScreenHeight;
        _scanner.ScanFileEnd += Scanner_ScanFileEnd;
        _scanner.ScannerEnd += Scanner_ScannerEnd;
        _scanner.ScannerFail += Scanner_ScannerFail;
        // 初始化一下预览页面
        App.Container.ResolveNamed<CopyPreviewPage>(type);

        // 指定视频文件的路径
        var currentDirectory = Directory.GetCurrentDirectory();
        var videoFilePath = Path.Combine(currentDirectory, "Resource", "WordScan.wmv");
        feederMediaElement.Source = new Uri(videoFilePath, UriKind.Absolute);
    }



    private  void Window_Loaded(object sender, RoutedEventArgs e)
    {
        feederMediaElement.Play();
        //_thread = new Thread(StartThread)
        //{
        //    IsBackground = true
        //};
        //_thread.SetApartmentState(ApartmentState.STA);

        _scanSize =  ClassifyService.CanScanSize();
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
        feederMediaElement.Position = TimeSpan.Zero;
        feederMediaElement.Play();
    }

    private void Cancel_Scan(object sender, RoutedEventArgs e)
    {
        try
        {
            EndAudio?.Invoke(this, EventArgs.Empty);
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
            startScan.Visibility = Visibility.Visible;
            CancelBtn.Visibility = Visibility.Visible;
            scaning.Visibility = Visibility.Collapsed;
            PopupCountdown.Instance.Stop();
            Close();
        }
        catch (Exception ex)
        {
            _log.Error($"取消扫描失败ex: {ex}");
        }
    }

    private void Start_Feeder(object sender, RoutedEventArgs e)
    {
        if (sender is not Border border)
        {
            return;
        }
        titleTxt.Text = "输稿器正在扫描";
        if (GlobalScanStatus.IsScaning)
        {
            Growl.Warning("请等待扫描仪准备完毕！");
            return;
        }

        GlobalScanStatus.IsScaning = true;
        GlobalScanStatus.type = type;
        CountdownTimer.Instance.ResetTime(600);
        CountdownTimer.Instance.Start();
        PopupCountdown.Instance.ResetTime(360);
        EndAudio?.Invoke(this, EventArgs.Empty);

        _ = VoiceUtil.Play(VoiceUris.FEEDER_SCANNING);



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

    private async void StartThread(object parameter, bool isA3)
    {
        try
        {
            var result = await _scanner.StartConsoleScan(bool.Parse(parameter.ToString()), isA3: isA3,removeAsh: Properties.Settings.Default.RemoveAsh);
            if (result) return;
            GlobalScanStatus.IsScaning = false;
        }
        catch (Exception ex)
        {
            _log.Error(ex);
            Dispatcher.Invoke(() => Growl.Warning("扫描仪连接异常！"));
            GlobalScanStatus.IsScaning = false;
        }
    }

    private void Scanner_ScanFileEnd(object sender, ScanEventArgs e)
    {
        //log.Info($"filepath:{e.filePath}");
        if (GlobalScanStatus.IsScaning) GlobalVariables.Add(e.FilePath);
    }

    private void Scanner_ScannerEnd(object sender, EventArgs e)
    {
        _log.Info("Scanner End");
        GlobalScanStatus.IsScaning = false;
        _log.Info("FileCount：" + GlobalVariables.GlobalStringList.Count);
        Dispatcher.Invoke(() =>
        {
            _mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/FinishScan.MP3"));
            _mediaPlayer.Volume = 1f;
            _mediaPlayer.Play();
            _log.Info("Scan File Count：" + GlobalVariables.GlobalStringList.Count);
            Close();
            EndScaning?.Invoke(this, EventArgs.Empty);
        });
        messenger?.Send(new ScanNewFileMessage(GlobalVariables.GlobalStringList, this.type));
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
        //Growl.WarningGlobal(e.ErrMessage);
        _log.Info("Scanner Fail");
        GlobalScanStatus.IsScaning = false;
        Dispatcher.Invoke(() =>
        {
            _mediaPlayer.Stop();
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
        GlobalScanStatus.IsScaning = false;
        EndTime?.Invoke(this, EventArgs.Empty);
        Close();
    }

    ~FeederPopup()
    {
        _scanner.ScanFileEnd -= Scanner_ScanFileEnd;
        _scanner.ScannerEnd -= Scanner_ScannerEnd;
        _scanner.ScannerFail -= Scanner_ScannerFail;
    }
}