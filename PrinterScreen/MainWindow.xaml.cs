using CustomControlLibrary.Template;
using HandyControl.Controls;
using HandyControl.Tools;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Newtonsoft.Json;
using PrinterScreen.Enums;
using PrinterScreen.Properties;
using PrinterScreen.Util;
using PrinterScreen.ViewModel;
using PrinterUtility.Db;
using PrinterUtility.Http;
using PrinterUtility.Print;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using XamlAnimatedGif;
using PrinterWindowUtil = PrinterScreen.Util.PrinterWindowUtil;
using Window = System.Windows.Window;
namespace PrinterScreen
{
    /// <summary>
    ///     MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow
        : Window,

            IMessageHandler<NewPrintJobMessage>,
            IMessageHandler<PrinterStatusMessage>,
         IMessageHandler<AllJobCompletedMessage>,
            IMessageHandler<NewPrintTaskMessage>

    {
        private static readonly HashSet<string> VideoExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4", ".avi", ".mov", ".mkv", ".flv", ".wmv", ".mpeg", ".webm"
    };
        private MediaPlayer mediaPlayer;
        private DrawingImage drawingImage;
        private IntPtr _queueHandle = IntPtr.Zero;
        private CancellationTokenSource _queueShowTokenSource;
        private int _findQueueAsInt;
        public static bool VerticalScreen = false;
        private HashSet<string> listenerPrinterName = new HashSet<string>();
        public bool FindQueue
        {
            get => Interlocked.CompareExchange(ref _findQueueAsInt, 0, 0) == 1;
            set
            {
                int newValue = value ? 1 : 0;
                Interlocked.Exchange(ref _findQueueAsInt, newValue);
            }
        }        // 广告状态
        public static volatile ScreenStatusEnum StatusEnum;
        private double _lastAspectRatio; // 用于存储上一个宽高比

        //List<BitmapImage> bitmapImages = new List<BitmapImage>();
        private readonly List<Uri> _bitmapImageUris = new List<Uri>();
        private List<Uri> _mediaBitmapUris;
        private readonly DispatcherTimer _errorTimer = new DispatcherTimer(); // 定时器
        private readonly ILog _log = LogManager.GetLogger(typeof(MainWindow));
        private readonly DispatcherTimer _timer = new DispatcherTimer(); // 定时器
        private int _closeCount;
        private int _currentIndex;
        private int _mediaIndex;
        internal static DeviceInfo _deviceInfo;
        private Dialog _dialog;
        private string _qrType;
        private bool _playMedia;

        private readonly Dictionary<ScreenStatusEnum, string> images = new Dictionary<
            ScreenStatusEnum,
            string
        >
        {
#if DEBUG
            { ScreenStatusEnum.Printing, "pack://siteoforigin:,,,/resource/image/Printing.gif" },
            { ScreenStatusEnum.Complete, "pack://siteoforigin:,,,/resource/image/Complete.png" },
            { ScreenStatusEnum.Failed, "pack://siteoforigin:,,,/resource/image/Failed.png" }
#else
            { ScreenStatusEnum.Printing, "pack://siteoforigin:,,,/resource/image/Printing.gif" },
            { ScreenStatusEnum.Complete, "pack://siteoforigin:,,,/resource/image/Complete.png" },
            { ScreenStatusEnum.Failed, "pack://siteoforigin:,,,/resource/image/Failed.png" }
#endif
        };

        private readonly MainViewModel vimModel = new MainViewModel();

        public MainWindow()
        {
            InitializeComponent();
            Initialize();
            Loaded += MainWindow_Loaded;
            KeyUp += MainWindow_KeyUp;
            GetPrice();
            InitAsync();
            // 初始化定时器
            _timer.Interval = TimeSpan.FromSeconds(5); // 设置轮播间隔为5秒
            _timer.Tick += Timer_Tick; // 绑定定时器事件处理程序

            _errorTimer.Interval = TimeSpan.FromSeconds(2);
            _errorTimer.Tick += (s, e) => ErrorNotification();
            _errorTimer.Start();
            this.DataContext = vimModel;
            //Task.Run(() =>
            //{
            //    var jobListener = new JobListener(_timer, Image1);
            //    _ = jobListener.StartListener2();
            //});

            ////test todo 测试打印队列位置

            //this.Handle(new NewPrintTaskMessage() { PrinterName = "Brother DCP-T820DW Printer" });
            //this.Handle(new NewPrintTaskMessage() { PrinterName = "Canon GX4000 series" });
            //Task.Run(async () =>
            //{
            //    await Task.Delay(5000);
            //    this.Handle(new NewPrintTaskMessage() { PrinterName = "Canon GX4000 series" });
            //});
        }


        public static List<string> GetFirstVideoFile(List<string> filePaths)
        {
            return filePaths.Where(file => VideoExtensions.Contains(Path.GetExtension(file))).ToList();
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            NativeWindowMethods.HideTaskbar();
            //MainContentControl.ContentTemplateSelector = null; // 清空选择器以确保重新加载
            //MainContentControl.ContentTemplateSelector = (OrientationTemplateSelector)FindResource("OrientationSelector");

            //// 更新布局
            //MainContentControl.UpdateLayout();
        }

        private void Initialize()
        {
            _qrType = Settings.Default.QrType;

            // 窗口置顶
            WindowState = WindowState.Maximized;
            WindowStyle = WindowStyle.None;

            ////代码在这
            Width = SystemParameters.PrimaryScreenWidth;
            Height = SystemParameters.PrimaryScreenHeight;

        }


        private async Task<bool> IsPrintQueueEmptyAsync()
        {
            return await Task.Run(() =>
            {
                try
                {

                    using LocalPrintServer printServer = new LocalPrintServer();
                    PrintQueueCollection printQueues = printServer.GetPrintQueues(
                        new[] { EnumeratedPrintQueueTypes.Local, EnumeratedPrintQueueTypes.Connections });

                    // 使用 HashSet 来提高 Contains 查询性能
                    var queues = printQueues.Cast<PrintQueue>()
                                            .Where(x => listenerPrinterName.Contains(x.Name))
                                            .ToList();
                    foreach (var queue in queues)
                    {
                        queue.Refresh();

                        // 仅检查有驱动的打印机
                        if (!string.IsNullOrEmpty(queue.QueueDriver.Name) && queue.GetPrintJobInfoCollection().Any())
                        {
                            return false; // 存在打印任务
                        }
                    }
                    return true; // 所有打印机队列都为空
                }
                catch (Exception ex)
                {
                    _log.Error($"检查打印队列失败: {ex.Message}");
                    return false; // 避免异常导致逻辑误判
                }
            });
        }

        private async void InitAsync()
        {
            if (Settings.Default.ListenerJobQueue)
            {
                _ = Task.Run(async () =>
                {

                    while (Settings.Default.ListenerJobQueue)
                    {
                        try
                        {
                            bool isQueueEmpty = await IsPrintQueueEmptyAsync();
                            if (isQueueEmpty)
                            {
                                if (_playMedia)
                                {
                                    PlayMedia();
                                }
                                else
                                {
                                    if (!_timer.IsEnabled)
                                    {
                                        _timer.Start();
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _log.Error($"查询打印队列异常: {ex.Message}");
                        }

                        // 避免高 CPU 占用，适当延迟
                        await Task.Delay(5000);
                    }
                });
            }

            var delayTime = Properties.Settings.Default.PrinterStatusDelayTime;
            while (true)
            {
                await GetDeviceInfo();
                await Task.Delay(delayTime);
            }
        }

        private void MainWindow_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Escape)
                return;
            var id = long.Parse(Settings.Default.DeviceId);
            //XmlConfig xmlConfig = new XmlConfig();
            //xmlConfig.Update("PrinterScreen", "0");
            Application.Current.Shutdown();
        }

        private async Task GetDeviceInfo()
        {
            try
            {
                _deviceInfo = await GetDeviceInfoSync();
                if (_deviceInfo == null)
                {
                    Growl.Warning("未获取到设备信息");
                    return;
                }

                //OnSizeChanged();
                BindingImageData();
                BindingData(_deviceInfo);
            }
            catch (Exception ex)
            {
                _log.Error("GetDeviceInfo", ex);
            }
        }

        private async Task<DeviceInfo> GetDeviceInfoSync()
        {
            var url = $"/{Properties.Settings.Default.API_Route}/windows/getDeviceInfo";
            var deviceId = Settings.Default.DeviceId;
            var postData = new { device_id = deviceId };
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<DeviceInfo>>(url, postData);
                if (result?.code == 200)
                {
                    var deviceInfo = result.data;
                    Settings.Default.DeviceInfo = JsonConvert.SerializeObject(deviceInfo);
                    Settings.Default.Save();
                    return deviceInfo;
                }
            }
            catch (Exception ex)
            {
                _log.Error("GetDeviceInfo", ex);
            }

            return null;
        }

        private async void GetPrice()
        {
            var url = $"/{Properties.Settings.Default.API_Route}/windows/price";
            var deviceId = Settings.Default.DeviceId;
            var postData = new { device_id = deviceId };
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<PriceDTO>>(url, postData);
                if (result?.code != 200)
                    return;
                var price = result.data;
                ProcessPriceData(price);
            }
            catch (Exception ex)
            {
                _log.Error("GetPrice", ex);
            }
        }

        private void ProcessPriceData(PriceDTO price)
        {
            Settings.Default.Price = JsonConvert.SerializeObject(price);
            Settings.Default.Save();
            // 在这里处理价格数据（price），根据你的需求进行相应的操作
        }

        private void BindingData(DeviceInfo deviceInfo)
        {
            if (deviceInfo == null)
                return;

            vimModel.Device.Name = deviceInfo.Name;
            //phone.Text = deviceInfo.Phone;
            vimModel.Device.Phone = deviceInfo.Phone;
            var isRun = deviceInfo.RunStatus == 1;

            vimModel.Device.IsRun = isRun;
            vimModel.Device.LastErrorText = deviceInfo.LastErrorText;
        }

        private void BindingImageData()
        {
            if (_deviceInfo == null)
                return;
            var qr =
                _qrType == "mp" && !string.IsNullOrEmpty(_deviceInfo.Qrcode)
                    ? _deviceInfo.Qrcode
                    : _deviceInfo.Qr;
            if (!string.IsNullOrEmpty(qr))
                // 创建一个新的 BitmapImage，并设置 Source 属性
                DownloadQrAsync(qr);
            ////tode test 
            //_deviceInfo.Carousels.Add("https://114.80.40.89:25551/down/RHER9sUHKTcx.mp4");
            //_deviceInfo.Carousels.Add("https://114.80.40.89:25551/down/RHER9sUHKTcx.mp4");
            //_deviceInfo.Carousels.Add("https://114.80.40.89:25551/down/RHER9sUHKTcx.mp4");

            LoadCarousel(_deviceInfo);

        }

        private async void LoadCarousel(DeviceInfo deviceInfo)
        {
            if (_bitmapImageUris.Count > 0)
                return;
            var carousels = deviceInfo.Carousels;
            List<string> videos = deviceInfo.WindowsVideo;
            if (videos != null && videos.Count > 0)
            {
                _playMedia = true;
                carousels.Clear();
            }
            // 播放视频
            //var videos = GetFirstVideoFile(_deviceInfo.Carousels);
            //_playMedia = videos.Count > 0;

            if (carousels.Count == 0)
                //广告图
                carousels.Add("https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/ad3.png");

            var fileList = new List<string>();
            foreach (var carousel in carousels)
            {
                var filepath = await CarouselsView.DownloadAndSaveImageAsync(carousel);
                fileList.Add(filepath);
            }

            _log.Info($"Image1.Source = bitmapImage status1111111111111;{StatusEnum}");
            if (StatusEnum == ScreenStatusEnum.None && Image1.Source == null)
            {
                var uriSource = new Uri(fileList[0], UriKind.Absolute);
                if (AnimationBehavior.GetSourceUri(Image1) == null)
                    AnimationBehavior.SetSourceUri(Image1, uriSource);
                _log.Info($"Image1.Source = bitmapImage status2222222222222;{StatusEnum}");
            }

            _bitmapImageUris.Clear();
            foreach (var item in fileList)
                _bitmapImageUris.Add(new Uri(item, UriKind.RelativeOrAbsolute));


            if (_playMedia)
            {
                if (mediaPlayer == null)
                {
                    mediaPlayer = new MediaPlayer();
                    mediaPlayer.ScrubbingEnabled = true;
                    mediaPlayer.MediaEnded += (sender, args) =>
                    {
                        mediaPlayer.Pause();
                        if (_mediaBitmapUris.Count > 1)
                        {
                            _mediaIndex++;
                            if (_mediaIndex >= _mediaBitmapUris.Count)
                                _mediaIndex = 0;
                            mediaPlayer.Open(_mediaBitmapUris[_mediaIndex]);
                        }

                        mediaPlayer.Position = TimeSpan.Zero;
                        mediaPlayer.Play();
                    };
                }
                DrawingGroup drawingGroup = new DrawingGroup();
                drawingGroup.Children.Add(new VideoDrawing { Rect = new Rect(0, 0, RightControl.Width, RightControl.Height), Player = mediaPlayer });
                drawingImage = new DrawingImage(drawingGroup);
                _ = Task.Run(async () =>
                {
                    //await Task.Delay(500);


                    foreach (var video in videos)
                    {
                        try
                        {
                            var filePath = CarouselsView.GetFilePath(video);
                            if (!await FlurlClient.ExistAsync(video, filePath))
                            {
                                var down = new DownloaderManager();
                                if (!await down.DownloadFileAsync(video, filePath))
                                {
                                    continue;
                                }
                            }

                            var uri = new Uri(filePath, UriKind.Absolute);
                            if (_mediaBitmapUris == null)
                            {
                                _mediaBitmapUris = new();
                                this.Dispatcher.Invoke(() =>
                                {
                                    Image1.Source = drawingImage;
                                    mediaPlayer.Open(uri);
                                    mediaPlayer.Play();
                                });
                            }
                            _mediaBitmapUris.Add(uri);
                        }
                        catch (Exception ex)
                        {
                            _log.Error(ex);
                        }
                    }
                });
            }
            else
            {
                _timer.Start();
            }
        }

        private void PlayMedia()
        {
            this.Dispatcher.Invoke(() =>
            {
                if (mediaPlayer != null && Image1.Source != drawingImage)
                {
                    Image1.Source = drawingImage;
                    mediaPlayer.Play();
                    return;
                }
            });

        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {

                StatusEnum = ScreenStatusEnum.None;
                _currentIndex++;
                if (_currentIndex >= _bitmapImageUris.Count)
                    _currentIndex = 0;
                // todo delete
                _log.Info($"_currentIndex {_currentIndex} timer.IsEnable {_timer.IsEnabled}");
                if (!_timer.IsEnabled)
                    return;
                if (_bitmapImageUris.Count <= 0)
                    return;


                var uri = _bitmapImageUris[_currentIndex];
                var sourceUri = AnimationBehavior.GetSourceUri(Image1);
                if (sourceUri != null && sourceUri.Equals(uri))
                    return;
                AnimationBehavior.SetSourceUri(Image1, uri);
                _log.Info("Image1.Source = bitmapImage========================;");
            }
            catch (Exception ex)
            {
                _log.Error("ChangeImage", ex);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            _closeCount += 1;
            if (_closeCount <= 5)
                return;
            var settingDialog = new LoginOut();
            settingDialog.ChildWindowCancel += Cancel_Login;
            settingDialog.Quit += QuitApp;
            _dialog = Dialog.Show(settingDialog);
        }

        private void Cancel_Login(object sender, EventArgs e)
        {
            CloseDialog();
        }

        private void Prince_Click(object sender, RoutedEventArgs e)
        {
            var indexWindow = new PriceWindow();
            indexWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            indexWindow.Show();
            //this.Hide();
        }

        private void QuitApp(object sender, EventArgs e)
        {
            var id = long.Parse(Settings.Default.DeviceId);
            //XmlConfig xmlConfig = new XmlConfig();
            //xmlConfig.Update("PrinterScreen", "0");
            Application.Current.Shutdown();
        }

        public async void DownloadQrAsync(string imageUrl)
        {
            var filePath = CarouselsView.GetFilePath(imageUrl);
            _log.Info($"二维码url{imageUrl}");
            if (await FlurlClient.ExistAsync(imageUrl, filePath))
            {
                ShowQr(filePath);
                return;
            }

            try
            {
                _log.Info($"二维码url{imageUrl} 下载文件至{filePath}");
                var downloader = new DownloaderManager();
                await downloader.DownloadFileAsync(imageUrl,filePath);
                ShowQr(filePath);
            }
            catch (Exception ex)
            {
                _log.Error("DownloadQrAsync", ex);
            }
        }

        private void ShowQr(string filepath)
        {
            //DeviceQr.LoadImage(filepath);
            _log.Info($"二维码路径{filepath}");
            vimModel.Device.Qrcode = filepath;
        }

        private void CloseDialog()
        {
            if (_dialog == null)
                return;
            _dialog.Close();
            _dialog = null;
        }

        public void ErrorNotification()
        {
            Task.Run(() =>
            {
                //_log.Info("====ErrorNotification start======");
                try
                {
                    var error = MySqLite.GetLatestError();
                    if (error == null)
                        return;
                    error.ChineseDescription = PrinterErrorRepository
                        .GetPrinterErrorByCode(error.AlertCode)
                        .ChineseDescription;
                    _log.Info(error.ToString());
                    MySqLite.DeleteErrorQueue(error);
                    Application.Current.Dispatcher.Invoke(
                        () => Growl.Error(error.ChineseDescription)
                    );
                    _log.Info($"Error: {error}");
                }
                catch (Exception ex)
                {
                    _log.Error($"Error: {ex}");
                }
                //_log.Info("====ErrorNotification end======");
            });
        }

        private void OnSizeChanged()
        {
            // 获取当前屏幕的工作区域
            var workingArea = SystemParameters.WorkArea;
            // 计算当前的宽高比
            double currentAspectRatio = workingArea.Width / workingArea.Height;

            // 判断方向是否发生变化
            if (Math.Abs(currentAspectRatio - _lastAspectRatio) > 0.01) // 设置一个阈值来避免浮点误差
            {
                // 更新上一个宽高比
                _lastAspectRatio = currentAspectRatio;

                // 触发 ContentTemplateSelector 重新选择模板
                MainContentControl.ContentTemplateSelector = null; // 清空选择器以确保重新加载
                MainContentControl.ContentTemplateSelector =
                    (OrientationTemplateSelector)FindResource("OrientationSelector");

                // 更新布局
                MainContentControl.UpdateLayout();
            }

            // 判断屏幕的宽高比
            if (workingArea.Width > workingArea.Height)
            {
                //
                _log.Info(" MainWindow_OnSizeChanged横屏样式。。。");
                WaterfallPanel.Groups = 2;
                // 从原位置移除最后一个元素
                WaterfallPanel.Children.Remove(RightControl);
                // 将其插入到第一个位置
                WaterfallPanel.Children.Add(RightControl);
            }
            else
            {
                _log.Info(" MainWindow_OnSizeChanged竖屏样式。。。");
                RightControl.Margin = new Thickness(30, 30, 30, 30);
                WaterfallPanel.Groups = 1;
                WaterfallPanel.Orientation = Orientation.Horizontal;
                // 从原位置移除最后一个元素
                WaterfallPanel.Children.Remove(RightControl);

                // 将其插入到第一个位置
                WaterfallPanel.Children.Insert(0, RightControl);
            }
        }

        private void MainWindow_OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            // 获取当前屏幕的工作区域
            var workingArea = SystemParameters.WorkArea;
            // 计算当前的宽高比
            double currentAspectRatio = workingArea.Width / workingArea.Height;

            // 判断方向是否发生变化
            if (Math.Abs(currentAspectRatio - _lastAspectRatio) > 0.01) // 设置一个阈值来避免浮点误差
            {
                // 更新上一个宽高比
                _lastAspectRatio = currentAspectRatio;

                // 触发 ContentTemplateSelector 重新选择模板
                MainContentControl.ContentTemplateSelector = null; // 清空选择器以确保重新加载
                MainContentControl.ContentTemplateSelector =
                    (OrientationTemplateSelector)FindResource("OrientationSelector");

                // 更新布局
                MainContentControl.UpdateLayout();
            }

            // 判断屏幕的宽高比
            if (e.NewSize.Width > e.NewSize.Height)
            {

                RightControl.Margin = new Thickness(0, 0, 30, 0);
                var width = SystemParameters.PrimaryScreenWidth / 2;
                RightControl.Width = width;
                RightControl.Height = SystemParameters.PrimaryScreenHeight;
                _log.Info("横屏样式。。。");
                WaterfallPanel.Groups = 2;
                // 从原位置移除最后一个元素
                WaterfallPanel.Children.Remove(RightControl);
                // 将其插入到第一个位置
                WaterfallPanel.Children.Add(RightControl);
            }
            else
            {
                VerticalScreen = true;
                _log.Info("竖屏样式。。。");
                var width = SystemParameters.PrimaryScreenWidth;
                RightControl.Width = width;
                RightControl.Height = SystemParameters.PrimaryScreenHeight / 2;

                //video.Width = Image1.Width = width;
                WaterfallPanel.Groups = 1;
                WaterfallPanel.Orientation = Orientation.Horizontal;
                // 从原位置移除最后一个元素
                WaterfallPanel.Children.Remove(RightControl);

                // 将其插入到第一个位置
                WaterfallPanel.Children.Insert(0, RightControl);
            }
        }


        private async Task ChangeImage(ScreenStatusEnum status)
        {
            var image = images[status];

            switch (status)
            {
                case ScreenStatusEnum.Printing:
                    _log.Info("打印中.......");
                    if (_timer.IsEnabled)
                    {
                        await Task.Delay(10);
                        _timer.Stop();
                    }

                    if (_playMedia)
                    {
                        this.Dispatcher.Invoke(() =>
                        {
                            mediaPlayer?.Pause();
                        });
                    }
                    ChangeImage(image);
                    break;
                case ScreenStatusEnum.Complete:
                case ScreenStatusEnum.None:
                    _log.Info("打印完成.......");
                    ChangeImage(image);
                    await Task.Delay(1000);
                    if (_playMedia)
                    {
                        PlayMedia();
                    }
                    else
                    {
                        if (!_timer.IsEnabled)
                        {
                            _timer.Start();
                        }
                    }
                    break;
                case ScreenStatusEnum.Failed:
                    _log.Info("打印失败.......");
                    ChangeImage(image);
                    await Task.Delay(5000);
                    if (_playMedia)
                    {
                        PlayMedia();
                    }
                    else
                    {
                        if (!_timer.IsEnabled)
                        {
                            _timer.Start();
                        }
                    }
                    break;
                default:
                    break;
            }
            MainWindow.StatusEnum = status;
        }

        private void ChangeImage(string image)
        {

            Application.Current.Dispatcher.Invoke(() =>
            {
                var uriSource = new Uri(image, UriKind.RelativeOrAbsolute);
                AnimationBehavior.SetSourceUri(Image1, uriSource);
            });
        }

        public void Handle(PrinterStatusMessage message)
        {
            if (message.DeviceName != _deviceInfo?.Name)
            {
                return;
            }
            if (MainWindow.StatusEnum == ScreenStatusEnum.Printing)
            {
                Task.Run(async () =>
                {
                    if (
                        message.IsWeaning
                        //|| message.IsWarmingUp
                        || message.IsInError
                        || message.IsServerUnknown
                        //|| message.IsManualFeedRequired
                        || message.IsCoverOpen
                        || message.IsDoorOpened
                        || message.IsPaperJammed
                        || message.IsOffline
                        //|| message.IsTonerLow
                        || message.IsOutOfPaper
                    )
                    {
                        await ChangeImage(ScreenStatusEnum.Failed);
                    }
                });
            }
        }

        public void Handle(AllJobCompletedMessage message)
        {
            NativeWindowMethods.CloseWindowByHandle(_queueHandle);
            _log.Info($"枚举窗口 mainWindowHandle{_queueHandle} 关闭");
            _log.Info("打印任务全部完成");
            _queueHandle = IntPtr.Zero;
            _queueShowTokenSource?.Cancel();
            // 有多设备合并
            //if (message.DeviceName != _deviceInfo.Name)
            //{
            //    return;
            //}

            if (MainWindow.StatusEnum == ScreenStatusEnum.Printing)
            {
                Task.Run(async () => await ChangeImage(ScreenStatusEnum.Complete));
            }
        }

        public void Handle(NewPrintJobMessage message)
        {
            _log.Info($"新任务 message.DeviceName{message.DeviceName} deviceName {_deviceInfo.Name} MainWindow.StatusEnum {MainWindow.StatusEnum}");
            //if (message.DeviceName != _deviceInfo.Name)
            //{
            //    return;
            //}
            if (MainWindow.StatusEnum == ScreenStatusEnum.None)
            {
                Task.Run(async () => await ChangeImage(ScreenStatusEnum.Printing));
            }
        }

        public void Handle(NewPrintTaskMessage message)
        {
            listenerPrinterName.Add(message.PrinterName);
            if (!Settings.Default.Queue_Show)
            {
                return;
            }
            if (_queueHandle != IntPtr.Zero)
            {
                return;
            }
            if (FindQueue)
            {
                return;
            }
            _queueShowTokenSource = new CancellationTokenSource();
            FindQueue = true;
            Task.Run(async () =>
            {
                var process = PrinterWindowUtil.OpenPrinterQueue(message.PrinterName);
                var mainWindowHandle = IntPtr.Zero;
                while (mainWindowHandle == IntPtr.Zero)
                {
                    // 等待500毫秒 确保队列窗口加载完毕
                    await Task.Delay(500);
                    string pcName = Environment.MachineName;
                    var windowTitle = $"{pcName} 上的 {message.PrinterName}";

                    var queueList = new string[] { windowTitle, message.PrinterName };
                    foreach (var title in queueList)
                    {
                        windowTitle = title;
                        _log.Info($"开始查询窗口 {windowTitle} ");
                        Win32Api.EnumWindows(Callback, IntPtr.Zero);
                        if (mainWindowHandle != IntPtr.Zero)
                        {
                            break;
                        }
                        _log.Info($"未查询到窗口{windowTitle} ");
                    }


                    // 定义一个回调方法，添加可见窗口及其标题
                    bool Callback(IntPtr hWnd, IntPtr lParam)
                    {
                        int length = Win32Api.GetWindowTextLength(hWnd);
                        if (length <= 0) return true; // 返回 true 继续枚举下一个窗口
                        var builder = new StringBuilder(length + 1);
                        Win32Api.GetWindowText(hWnd, builder, builder.Capacity);

                        var enumTitle = builder.ToString();
                        if (!enumTitle.Contains(windowTitle)) return true; // 返回 true 继续枚举下一个窗口

                        // 获取窗口的类名
                        var className = new StringBuilder(256);
                        Win32Api.GetClassName(hWnd, className, className.Capacity);

                        // 检查是否是打印队列窗口的类名
                        string targetClassName = "PrintUI_PrinterQueue"; // 示例类名，实际值可能需要根据你的系统环境调整
                        var findClassName = className.ToString();
                        if (!findClassName.Contains(targetClassName)) return true; // 返回 true 继续枚举下一个窗口
                        mainWindowHandle = hWnd;
                        _log.Info($"找到了打印队列窗口：{enumTitle}，类名：{findClassName}");
                        return false; // 找到了打印队列窗口，停止枚举

                    }
                    if (mainWindowHandle == IntPtr.Zero) continue;
                    break;
                }


                if (mainWindowHandle != IntPtr.Zero)
                {
                    _log.Info($"枚举窗口 mainWindowHandle{mainWindowHandle}");
                    _queueHandle = mainWindowHandle;

                    Dispatcher.BeginInvoke(SetParent);
                }
                FindQueue = false;
            });

        }

        private void SetParent()
        {
            if (_queueHandle == IntPtr.Zero)
            {
                return;
            }
            var hWndNewParent = this.GetHandle();

            IntPtr result = Win32Api.SetParent(_queueHandle, hWndNewParent);

            // 判断是否成功
            if (result != IntPtr.Zero)
            {
                _log.Info($"枚举窗口成功 {_queueHandle} 设置为{hWndNewParent}子窗口");
                ShowQueue(_queueHandle);
            }
            else
            {
                _log.Error($"枚举窗口失败 {_queueHandle} 设置为{hWndNewParent}子窗口");
            }

        }


        private void ShowQueue(IntPtr externalAppHandle)
        {
            if (externalAppHandle == IntPtr.Zero)
            {
                return;
            }
            Dispatcher.BeginInvoke(() =>
            {
                try
                {
                    var cancellationToken = _queueShowTokenSource.Token;
                    // 获取 WPF 窗口内控件的位置和大小
                    var targetControl = this.RightControl; // 替换为您的目标控件
                    var targetControlTopLeft = targetControl.PointToScreen(new Point(0, 0));
                    int targetControlWidth = (int)targetControl.ActualWidth;
                    int targetControlHeight = 300;

                    // 将外部程序窗口移动到控件的位置并设置尺寸
                    int posX = (int)targetControlTopLeft.X;
                    int posY = (int)targetControlTopLeft.Y;

                    // 调整外部窗口的大小和位置以匹配控件
                    //NativeWindowMethods.ShowWindowsPosTop(externalAppHandle, posX, posY, targetControlWidth, targetControlHeight);
                    NativeWindowMethods.DisableWindowClicks(externalAppHandle);
                    NativeWindowMethods.MoveExternalWindow(externalAppHandle, posX - 5, posY, targetControlWidth, targetControlHeight + 30);
                    cancellationToken.ThrowIfCancellationRequested();
                    string message = $"打印队列位置  posX {posX} posY {posY}";
                    _log.Info(message);
                    Debug.WriteLine(message);
                }
                // 取消窗口打开
                catch (OperationCanceledException)
                {
                    NativeWindowMethods.CloseWindowByHandle(_queueHandle);
                    _queueHandle = IntPtr.Zero;
                }
                catch (Exception exception)
                {
                    _log.Error($"ShowQueue {exception}");
                }

            });


        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) // 判断是否是双击
            {
                if (_playMedia)
                {
                    PlayMedia();
                }
                else
                {
                    if (!_timer.IsEnabled)
                    {
                        _timer.Start();
                    }
                }

            }
        }


    }
}
