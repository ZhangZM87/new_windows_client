using System;
using System.IO;
using System.Management;
using System.Threading.Tasks;
using System.Windows;
using HandyControl.Controls;
using log4net;
using PrinterFeeder.Library;

namespace PrinterFeeder.Dialog;

public partial class DiskPopup : IDisposable
{
    private readonly ILog log = LogManager.GetLogger(typeof(DiskPopup));

    public DiskPopup()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        SetupUsbWatcher();
        startScan.Visibility = Visibility.Visible;
        CancelBtn.Visibility = Visibility.Visible;
        scaning.Visibility = Visibility.Collapsed;
        // // 加载窗口时加载视频 指定视频文件的路径
        var currentDirectory = Directory.GetCurrentDirectory();
        var videoFilePath = Path.Combine(currentDirectory, "Resource", "UScan.wmv");
        mediaElement.Source = new Uri(videoFilePath, UriKind.Absolute);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler EndScanDisk;
    public event EventHandler EndTime;
    public event EventHandler EndAudio;

    private void SetupUsbWatcher()
    {
        var watcherInsert = new ManagementEventWatcher();
        var insertQuery = new WqlEventQuery("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 2");
        watcherInsert.EventArrived += (s, e) => UsbInserted();
        watcherInsert.Query = insertQuery;
        watcherInsert.Start();

        var watcherRemove = new ManagementEventWatcher();
        var removeQuery = new WqlEventQuery("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 3");
        watcherRemove.EventArrived += (s, e) => USBRemoved();
        watcherRemove.Query = removeQuery;
        watcherRemove.Start();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 启动自动播放
        mediaElement.Play();
    }

    private void mediaElement_MediaEnded(object sender, RoutedEventArgs e)
    {
        // 当视频播放结束时，重新开始播放
        mediaElement.Position = TimeSpan.Zero;
        mediaElement.Play();
    }

    private void UsbInserted()
    {
        // U盘插入事件处理
        // 遍历U盘内文件
        GetDiskInfo();
    }

    private void GetDiskInfo()
    {
        try
        {
            var drives = DriveInfo.GetDrives();
            GlobalDrivers.driverList.Clear();
            foreach (var drive in drives)
                if (drive.DriveType == DriveType.Removable)
                {
                    GlobalDrivers.Add(drive);
                    log.Info("DriveInfo:" + drive.Name);
                }
        }
        catch (Exception ex)
        {
            log.Error("GetDiskInfo", ex);
        }
    }

    private void USBRemoved()
    {
        // U盘拔出事件处理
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
            GlobalScanStatus.IsScaning = 0;
            PopupCountdown.Instance.Stop();
        }
        catch(Exception ex)
        {
            log.Error("Cancel_Scan", ex);
        }
    }

    private async void Start_Scan(object sender, RoutedEventArgs e)
    {
        try
        {
            if (GlobalScanStatus.IsScaning == 1)
            {
                Growl.Warning("请等待U盘识别完毕！");
                return;
            }

            CountdownTimer.Instance.ResetTime();
            EndAudio?.Invoke(this, EventArgs.Empty);
            startScan.Visibility = Visibility.Collapsed;
            //CancelBtn.Visibility = Visibility.Collapsed;
            scaning.Visibility = Visibility.Visible;
            GlobalScanStatus.IsScaning = 1;
            await Task.Run(() => ListenerScan());
        }
        catch
        {
            GlobalScanStatus.IsScaning = -1;
        }
    }

    private async Task ListenerScan()
    {
        while (GlobalScanStatus.IsScaning == 1)
        {
            GetDiskInfo();
            if (GlobalDrivers.driverList.Count > 0)
            {
                GlobalScanStatus.IsScaning = 0;
                Dispatcher.Invoke(() =>
                {
                    PopupCountdown.Instance.Stop();
                    Task.Delay(1000);
                    EndScanDisk?.Invoke(this, EventArgs.Empty);
                });
            }

            await Task.Delay(1000);
        }
    }

    private void InitializeCountdownTimer()
    {
        PopupCountdown.Instance.ResetTime();
        PopupCountdown.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        PopupCountdown.Instance.Start();
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        startScan.Visibility = Visibility.Collapsed;
        CancelBtn.Visibility = Visibility.Collapsed;
        scaning.Visibility = Visibility.Visible;
        EndTime?.Invoke(this, EventArgs.Empty);
    }

    ~DiskPopup()
    {
        Dispose();
    }
}