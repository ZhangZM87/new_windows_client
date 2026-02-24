using Autofac;
using CustomControlLibrary.Factory;
using CustomControlLibrary.Grids;
using CustomControlLibrary.Library;
using CustomControlLibrary.View.Controls;
using CustomControlLibrary.View.Pages;
using HandyControl.Controls;
using HandyControl.Data;
using HandyControl.Tools;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Newtonsoft.Json;
using PrinterCommon.Constant;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterCore.Library;
using PrinterCore.Utils;
using PrinterScan.Dialog;
using PrinterScan.Extend;
using PrinterScan.Library;
using PrinterScan.Models;
using PrinterScan.ViewModel;
using PrinterUtility.Extend;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DeviceInfo = PrinterCommon.Models.Vo.DeviceInfo;
using GlobalScanStatus = PrinterScan.Library.GlobalScanStatus;
using Notification = HandyControl.Controls.Notification;
using Settings = PrinterScan.Properties.Settings;
using Window = System.Windows.Window;
namespace PrinterScan;

/// <summary>
///     MainWindow.xaml 的交互逻辑
/// </summary>
public partial class MainWindow : Window
    , IMessageHandler<NewPrintTaskMessage>
    , IMessageHandler<AllJobCompletedMessage>
{
    private static readonly MediaPlayer MediaPlayer = new();
    private static readonly ILog Log = LogManager.GetLogger(typeof(MainWindow));
    private int _closeCount;

    public static DeviceInfo deviceInfo;


    private HandyControl.Controls.Dialog dialog;

    private const bool IS_TOPMOST = true;

    private List<Product> _productList = new();
    private readonly string _qrType = Settings.Default.QrType;
    private bool _readActive;

    private readonly MainWindowViewModel _viewModel;

    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        Initialize();
        GetDeviceInfo()
            .SafeFireAndForget(
                onError: ex =>
                {
                    Log.Error($"获取设备信息失败：err {ex}");
                }
            );
        _ = GetPrice();
        _ = InitAsync();
        Loaded += MainWindow_Loaded;
        KeyUp += MainWindow_KeyUp;
        Activated += MainWindow_Activated;
        Deactivated += MainWindow_Deactivated;
        _viewModel = viewModel;
        DataContext = viewModel;
        //test todo
        //this.Handle(new NewPrintTaskMessage() { PrinterName = "Canon GX4000 series" });
        //this.Handle(new NewPrintTaskMessage() { PrinterName = "Brother DCP-T820DW Printer" });
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    private void MainWindow_Deactivated(object sender, EventArgs e)
    {
        try
        {
            //// 获取具有焦点的窗口句柄
            //var foregroundWindowHandle = GetForegroundWindow();

            //// 获取当前窗口句柄
            //var currentWindowHandle = new WindowInteropHelper(this).Handle;

            //// 如果当前窗口不是前台窗口，则将其置顶
            //if (foregroundWindowHandle != currentWindowHandle) Topmost = true;
            //ShowQueue(queueHandle);
        }
        catch (Exception ex)
        {
            // 捕获异常并记录日志
            Log.Error($"获取窗口失败，异常信息: {ex}");
        }
    }

    private void MainWindow_Activated(object sender, EventArgs e)
    {
        CountdownTimer.Instance.Stop();
        GlobalFilePages.FilePages.Clear();
        GlobalVariables.GlobalStringList.Clear();
        //ShowQueue(queueHandle);

    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        var screenWidth = SystemParameters.PrimaryScreenWidth;
        var screenHeight = SystemParameters.PrimaryScreenHeight;
        var leftPanelHeight = (int)screenHeight - 60;
        var leftPanelWidth = 560 * leftPanelHeight / 840;
        var rightPanelWidth = (int)(screenWidth - leftPanelWidth - 30);
        var rightPanelHeight = (int)screenHeight;
        leftPanel.Width = leftPanelWidth;
        leftPanel.Height = leftPanelHeight;
        rightPanel.Height = rightPanelHeight;
        rightPanel.Width = rightPanelWidth;
        ShowProduct();
        Topmost = IS_TOPMOST;
    }

    private void Initialize()
    {

#if DEBUG
        this.WindowState = WindowState.Normal;
        //this.WindowStyle = WindowStyle.None;
#else
        WindowState = WindowState.Maximized;
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        //代码在这
        Height = SystemParameters.PrimaryScreenWidth;
        Width = SystemParameters.PrimaryScreenHeight;
        Topmost = true;
#endif

        btnQrRefresh.Click += async (s, e) =>
        {
            await RefreshQrcode();
            deviceInfo = await GetDeviceInfoSync();
            if (deviceInfo == null)
            {
                Growl.Warning(LangHelper.GetLocalizedString("DeviceFetchFailed"), Tokens.MainGrowl);
                return;
            }
            _viewModel.deviceInfo = deviceInfo;
            BingQrImage();
        };
    }

    private async Task InitAsync()
    {
        var delayTime = Properties.Settings.Default.PrinterStatusDelayTime;
        while (true)
        {
            await Task.Delay(delayTime);
            deviceInfo = await GetDeviceInfoSync();
            _viewModel.deviceInfo = deviceInfo;
            if (deviceInfo != null) BindingLeftData(deviceInfo);
            if (deviceQr.Source is null) await BindImageData();
        }

    }

    private void MainWindow_KeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        var id = long.Parse(Settings.Default.DeviceId);
        //XmlConfig xmlConfig = new XmlConfig();
        //xmlConfig.Update("PrinterScan", "0");
        Application.Current.Shutdown();
    }

    private async Task GetDeviceInfo()
    {
        try
        {
            deviceInfo = await GetDeviceInfoSync();
            _viewModel.deviceInfo = deviceInfo;
            if (deviceInfo != null)
            {
                await BindImageData();
                BindingLeftData(deviceInfo);
            }
        }
        catch (Exception ex)
        {
            Log.Error("GetDeviceInfo", ex);
        }
    }

    private async Task<DeviceInfo> GetDeviceInfoSync()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/getDeviceInfo?lang=" + LangHelper.GetServiceLang(Properties.Settings.Default.Lang);
        var deviceId = Settings.Default.DeviceId;
        var postData = new { device_id = deviceId };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<DeviceInfo>>(
                url,
                postData
            );
            if (result.code == 200)
            {
                var resultData = result.data;
                Settings.Default.DeviceInfo = JsonConvert.SerializeObject(
                    resultData
                );
                Settings.Default.Save();
                _readActive = resultData.ReadActive;
                return resultData;
            }
        }
        catch (Exception ex)
        {
            Growl.Warning(GrowlInfoFactory.LeftToRightMessage(LangHelper.GetLocalizedString("NetworkConnectionError"), Tokens.MainGrowl));
            Log.Error("GetDeviceInfoSync", ex);
        }

        return null;
    }

    private async Task RefreshQrcode()
    {
        try
        {
            var url = $"/{Properties.Settings.Default.API_Route}/windows/refreshQrcode";
            var deviceId = Properties.Settings.Default.DeviceId;
            var postData = new { device_id = deviceId };
            var result = await CurlClient.PostAsync<ResultVo<object>>(url, postData);
            if (result?.code == 200)
            {
                Log.Info($"RefreshQrcode 成功 deviceId {deviceId}");
            }
            else
            {
                Growl.Warning(GrowlInfoFactory.LeftToRightMessage(LangHelper.GetLocalizedString("RefreshFailed"), Tokens.MainGrowl));
            }
        }
        catch (Exception ex)
        {
            Log.Error("RefreshQrcode", ex);
        }
    }

    /// <summary>
    ///     价格列表
    /// </summary>
    private async Task GetPrice()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/price";
        var deviceId = Settings.Default.DeviceId;
        var postData = new { device_id = deviceId };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<PriceDTO>>(
                url,
                postData
            );
            if (result?.code == 200)
            {
                var price = result.data;
                ProcessPriceData(price);
            }
        }
        catch (Exception ex)
        {
            Log.Error("GetPrice", ex);
        }
    }

    private void ProcessPriceData(PriceDTO price)
    {
        Settings.Default.Price = JsonConvert.SerializeObject(price);
        Settings.Default.Save();
        // 在这里处理价格数据（price），根据你的需求进行相应的操作
    }

    /// <summary>
    ///     左侧错误信息展示
    /// </summary>
    /// <param name="deviceInfo"></param>
    private void BindingLeftData(DeviceInfo deviceInfo)
    {
        if (deviceInfo == null) return;
        deviceName.Text = deviceInfo.Name;
        phone.Text = deviceInfo.Phone;

        if (deviceInfo.RunStatus == 1)
        {
            if (Properties.Settings.Default.ShowTipsImage && SecondWindow.ActivePageName == "TipsImagePage")
            {
                // Todo 跳转设备异常页面
                var indexWindow = App.Container?.Resolve<TipsImagePage>();
                indexWindow.GoToBack();
            }
            this.Dispatcher.Invoke(() =>
            {
                normalStatus.Visibility = Visibility.Visible;
                errorStatus.Visibility = Visibility.Collapsed;
            });

        }
        else
        {
            this.Dispatcher.Invoke(() =>
            {
                normalStatus.Visibility = Visibility.Collapsed;
                errorStatus.Visibility = Visibility.Visible;
                lastErrorText.Text = deviceInfo.LastErrorText;
            });

            if (Properties.Settings.Default.ShowTipsImage && SecondWindow.ActivePageName != "TipsImagePage")
            {
                // Todo 跳转设备异常页面
                var indexWindow = App.Container?.Resolve<SecondWindow>();
                indexWindow.Window_Nav("TipsImagePage");
                indexWindow.Show();
            }

        }
    }

    /// <summary>
    ///     二维码，轮播图
    /// </summary>
    private async Task BindImageData()
    {
        BingQrImage();
        await LoadCarousel(deviceInfo.Carousels);
    }


    private void BingQrImage()
    {
        var qr =
            _qrType == "mp" && !string.IsNullOrEmpty(deviceInfo.Qrcode)
                ? deviceInfo.Qrcode
                : deviceInfo.Qr;
        if (string.IsNullOrEmpty(qr))
        {
            return;
        }
        // 创建一个新的 BitmapImage，并设置 Source 属性
        var bitmapImage = new BitmapImage();

        bitmapImage.DownloadFailed += (sender, e) =>
        {
            deviceQr.Visibility = Visibility.Collapsed;
            btnQrRefresh.Visibility = Visibility.Visible;
            Growl.Warning(GrowlInfoFactory.LeftToRightMessage(LangHelper.GetLocalizedString("QRCodeDownloadFailed"), Tokens.MainGrowl));
            Log.Error($"二维码路径--------> :: {qr}");
        };

        bitmapImage.DownloadCompleted += (sender, e) =>
        {
            deviceQr.Visibility = Visibility.Visible;
            btnQrRefresh.Visibility = Visibility.Collapsed;
        };

        bitmapImage.BeginInit();
        bitmapImage.UriSource = new Uri(qr, UriKind.Absolute);
        bitmapImage.EndInit();
        deviceQr.Source = bitmapImage;

    }

    /// <summary>
    ///     加载轮播图
    /// </summary>
    /// <param name="carousels"></param>
    private async Task LoadCarousel(List<string> carousels)
    {
        if (carousels.Count == 0) carousels.Add("https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/swiper.png");
        var fileList = new List<string>();
        foreach (var carousel in carousels)
        {
            var filepath = await CarouselsView.DownloadAndSaveImageAsync(carousel);
            fileList.Add(filepath);
        }

        // todo 图片不一致才清楚
        Dispatcher.Invoke(() =>
        {
            fileList.ForEach(BuildGifImage);
        });
        return;
        void BuildGifImage(string image)
        {
            var gifImage = new LoadingGifImageControl(image);
            gifImage.ImageLoaded += (_, _) =>
            {
                Dispatcher.Invoke(async () =>
                {
                    await Task.Delay(1000);
                    _viewModel.CarouselLoading = false;
                    Carousel.Items.Remove(loadingGrid);
                });
            };
            Carousel.Items.Add(gifImage);
        }

    }



    private void Show_Page_Scan(object sender, RoutedEventArgs e)
    {
        if (!DeviceAvailable())
        {
            return;
        }
        if (!IsCanScan()) return;
        MediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceCopyStart")));
        MediaPlayer.Volume = 1f;
        MediaPlayer.Play();
        Classify.Key = "copy_paper";
        Classify.Id = "487268512881135617";
        Open_Scan();
        //CountdownTimer.Instance.Start();
        //OpenCopyPreviewWindow(sender, e);
    }

    private bool DeviceAvailable()
    {
        if (deviceInfo == null)
        {
            Growl.Info(GrowlInfoFactory.LeftToRightMessage(LangHelper.GetLocalizedString("NoAvailableDevice"), Tokens.MainGrowl));
            return false;
        }

        if (deviceInfo.DeviceConfig is not { IsDefend: true }) return true;
        Growl.Info(GrowlInfoFactory.LeftToRightMessage(LangHelper.GetLocalizedString("DeviceUnderMaintenance"), Tokens.MainGrowl));
        return false;

    }

    private void Open_Scan()
    {
        if (!IsCanScan()) return;
        var settingDialog = App.Container.Resolve<ScanPopup>();

        settingDialog.EndAudio += EndCopyStartAudio;
        settingDialog.EndTime += EndPopupTime;

        var scanDialog = HandyControl.Controls.Dialog.Show(settingDialog);

        settingDialog.EndScaning += (s, e) =>
        {
            scanDialog.Close();
            PopupCountdown.Instance.Stop();
            Log.Info("OpenCopyPreviewWindow - CloseDialog");
            if (GlobalVariables.GlobalStringList.Count <= 0)
            {
                Growl.Warning(GrowlInfoFactory.LeftToRightMessage(LangHelper.GetLocalizedString("NoFilesScanned"), Tokens.MainGrowl));
                return;
            };
            var indexWindow = App.Container.Resolve<SecondWindow>();
            indexWindow.Window_Nav("CopyPreviewPage");

            indexWindow.Show();

        };

        settingDialog.ChildWindowCancel += (_, _) =>
        {
            scanDialog.Close();
            PopupCountdown.Instance.Stop();
        };


    }
    private void EndPopupTime(object sender, EventArgs e)
    {
        CloseDialog();
    }

    private void EndCopyStartAudio(object sender, EventArgs e)
    {
        Dispatcher.Invoke(MediaPlayer.Stop);
    }

    private async void Cancel_Scan(object sender, EventArgs e)
    {
        CountdownTimer.Instance.Stop();
        CloseDialog();
    }
    private async void OpenCopyPreviewWindow(object sender, EventArgs e)
    {
        var url = "windows/handleImage";
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "handle", "cutout" },
                { "enhance_mode", "5" },
                { "url", url }
            };
            var filepath = GlobalVariables.GlobalStringList[
                GlobalVariables.GlobalStringList.Count - 1
            ];
            var result = await CurlClient.UploadImage<
                ResultVo<HandleFilePage>
            >(url, filepath, postData);
            if (result?.code != 200) return;
            var filePage = result.data;
            GlobalVariables.Modify(filepath, filePage.Url);
        }
        catch (Exception ex)
        {
            Log.Error("OpenCopyPreviewWindow", ex);
        }
    }

    /// <summary>
    /// 证件复印
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Show_Card_Scan(object sender, RoutedEventArgs e)
    {
        if (!DeviceAvailable())
        {
            return;
        }
        if (!IsCanScan()) return;
        Classify.Key = "scan_document";
        Classify.Id = "487268583341248512";
        var indexWindow = App.Container.Resolve<SecondWindow>();
        indexWindow.Window_Nav("PhotoCopy");
        indexWindow.Topmost = IS_TOPMOST;
        indexWindow.Show();
        //this.Hide();
    }

    private void Show_Guide(object sender, RoutedEventArgs e)
    {
        if (!DeviceAvailable())
        {
            return;
        }
        if (!IsCanScan()) return;
        if (!_readActive)
        {
            var settingDialog = new OpenDialog();
            settingDialog.ChildWindowClosed += Cancel_Scan;
            dialog = HandyControl.Controls.Dialog.Show(settingDialog);
            settingDialog = null;
        }
        else
        {
            Classify.Key = "read_document";
            Classify.Id = "487268583341248512";
            var indexWindow = App.Container?.Resolve<SecondWindow>();
            indexWindow.Window_Nav("PhotoGuidePage");

            indexWindow.Show();
            indexWindow.Topmost = IS_TOPMOST;
        }

    }

    //this.Hide();


    private void Show_UDisk(object sender, RoutedEventArgs e)
    {
        if (!DeviceAvailable())
        {
            return;
        }
        if (!IsCanScan()) return;
        var diskPopup = new DiskPopup();
        diskPopup.EndScanDisk += OpenDiskPage;
        diskPopup.EndAudio += EndCopyStartAudio;
        diskPopup.EndTime += EndPopupTime;
        diskPopup.ChildWindowCancel += Cancel_Scan;
        //settingDialog.GoHome += Cancel_Scan;
        dialog = HandyControl.Controls.Dialog.Show(diskPopup);
        MediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceInsertDisk")));
        MediaPlayer.Volume = 1f;
        MediaPlayer.Play();
    }

    private void OpenDiskPage(object sender, EventArgs e)
    {
        if (!IsCanScan()) return;
        Classify.Key = "uDisk";
        Classify.Id = "487268512881135617";
        CloseDialog();
        var indexWindow = App.Container?.Resolve<SecondWindow>();
        if (indexWindow == null) return;
        indexWindow.Window_Nav("UDiskPage");

        indexWindow.Show();
        indexWindow.Topmost = IS_TOPMOST;
    }

    private void Pickup_Click(object sender, RoutedEventArgs e)
    {
        if (!DeviceAvailable())
        {
            return;
        }
        if (!IsCanScan()) return;
        var pickupDialog = new Pickup();
        pickupDialog.ChildWindowCancel += Cancel_Scan;
        pickupDialog.GoOrderIndex += Show_Order;
        dialog = HandyControl.Controls.Dialog.Show(pickupDialog);
    }

    private void Prince_Click(object sender, RoutedEventArgs e)
    {
        var indexWindow = new PriceWindow();

        indexWindow.Show();
        indexWindow.Topmost = IS_TOPMOST;
        //this.Hide();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        _closeCount += 1;
        if (_closeCount <= 5) return;
        var settingDialog = new LoginOut();
        settingDialog.ChildWindowCancel += Cancel_Login;
        settingDialog.Quit += QuitApp;
        dialog = HandyControl.Controls.Dialog.Show(settingDialog);
    }

    private void Show_Order(object sender, EventArgs e)
    {
        var indexWindow = App.Container?.Resolve<SecondWindow>();
        if (indexWindow == null) return;
        indexWindow.Window_Nav("OrderDetailPage");

        indexWindow.Show();
        indexWindow.Topmost = IS_TOPMOST;

        //this.Hide();
    }

    private bool IsCanScan()
    {
        if (GlobalScanStatus.IsScaning)
        {
            Growl.Warning(GrowlInfoFactory.LeftToRightMessage(LangHelper.GetLocalizedString("PrinterScanning"), Tokens.MainGrowl));
            return false;
        }

        if (deviceInfo == null)
        {
            Growl.Warning(GrowlInfoFactory.LeftToRightMessage(LangHelper.GetLocalizedString("PrinterInfoLost"), Tokens.MainGrowl));
            return false;
        }

        if (deviceInfo.RunStatus == 1) return true;

        Growl.Warning(GrowlInfoFactory.LeftToRightMessage(
            !string.IsNullOrEmpty(deviceInfo.LastErrorText)
                ? deviceInfo.LastErrorText
                : LangHelper.GetLocalizedString("PrinterError"), Tokens.MainGrowl)
        );
        return false;
    }


    private void QuitApp(object sender, EventArgs e)
    {
        CloseDialog();
        var id = long.Parse(Settings.Default.DeviceId);
        //XmlConfig xmlConfig = new XmlConfig();
        //xmlConfig.Update("PrinterScan", "0");
        Application.Current.Shutdown();
    }

    private void Cancel_Login(object sender, EventArgs e)
    {
        CloseDialog();
    }

    private void CloseDialog()
    {
        Dispatcher.Invoke(() => { dialog?.Close(); });
    }

    private void ShowProduct()
    {
        var xmlConfig = new XmlConfig();
        var scanCard = xmlConfig.Read("ScanCard");
        var list = JsonConvert.DeserializeObject<List<Product>>(scanCard);

        var productListCount = list.Count;
        if (productListCount == 0)
        {
            list.Add(
                new Product
                {
                    Code = "Copy"
                }
            );
            list.Add(
                new Product
                {
                    Code = "Scan"
                }
            );
            list.Add(
                new Product
                {
                    Code = "Udisk"

                }
            );
            list.Add(
                new Product
                {
                    Code = "ID"
                }
            );
        }

        foreach (var item in list)
        {
            _productList.Add(ProductHelper.InitCardLang(item.Code));
        }
        // 重新绘制轮播图大小
        // ReSharper disable once PossibleLossOfFraction
        var listCount = productListCount / (double)2;
        if (Math.Floor(listCount) == listCount && listCount == 1) listCount += 1;
        var ceiling = Math.Ceiling(listCount);
        Carousel.Height = rightPanel.Height / (ceiling + 1) - 30;
        itemGrid.Height = rightPanel.Height - Carousel.Height - 60;
        AddBorder_Click2(_productList);
    }

    private void AddBorder_Click2(List<Product> products)
    {
        var itemControls = new List<UserControl>();
        products.ForEach(x =>
        {
            var border = new ItemControl(x);
            Action<object, MouseButtonEventArgs> targetAction = null;
            //var border = itemControl.GetBorder();
            switch (x.Code)
            {
                case "Copy":
                    targetAction = Show_Page_Scan;

                    break;
                case "Scan":
                    targetAction = Show_Card_Scan;
                    //border.MouseLeftButtonUp += Show_Card_Scan;
                    break;
                case "Udisk":
                    targetAction = Show_UDisk;
                    //border.MouseLeftButtonUp += Show_UDisk;
                    break;
                case "ID":
                    targetAction = Show_Guide;
                    //border.MouseLeftButtonUp += Show_Guide;
                    break;
                case "Pickup":
                    targetAction = Pickup_Click;
                    //border.MouseLeftButtonUp += Pickup_Click;
                    break;
            }
            // 如果找到了对应的处理方法，则创建包装器并附加事件
            if (targetAction != null)
            {
                // 调用辅助方法创建包装后的委托，并附加给事件
                border.MouseLeftButtonUp += CreateSingleClickWrapper(targetAction);
            }
            itemControls.Add(border);
        });
        GridUtil.SelfAdaptionByGrid(itemGrid, itemControls);
    }

    // --- 辅助方法：创建防双击的事件处理器包装器 ---
    private MouseButtonEventHandler CreateSingleClickWrapper(Action<object, MouseButtonEventArgs> originalAction, int cooldownMs = 300)
    {
        bool isBusy = false; // 这个标志位会被闭包捕获，每个生成的委托有自己的isBusy状态
        dialog?.Close();
        // 返回一个新的事件处理委托 (使用 async void 是事件处理器的常见模式)
        return async (sender, e) =>
        {
            // 检查是否已经在处理中（防止重入/双击）
            if (isBusy)
            {
                Debug.WriteLine("重复点击 Click ignored (isBusy=true)");
                return;
            }

            // 尝试将 sender 转为可启用/禁用的 UIElement
            if (sender is UIElement control && control.IsEnabled)
            {
                isBusy = true; // 设置忙碌状态
                control.IsEnabled = false; // 禁用控件
                Debug.WriteLine($"Control disabled for action: {originalAction.Method.Name}");

                try
                {
                    // --- 执行原始的事件处理逻辑 ---
                    originalAction(sender, e);
                    // 注意：如果 originalAction 本身是异步方法 (async Task)
                    // 你需要修改 originalAction 的类型为 Func<object, MouseButtonEventArgs, Task>
                    // 并在这里使用 await originalAction(sender, e);
                }
                catch (Exception ex)
                {
                    // 最好记录异常
                    Debug.WriteLine($"Error executing action {originalAction.Method.Name}: {ex.Message}");
                    Log.Error($"Error executing action {originalAction.Method.Name}: {ex.Message}");
                }
                finally
                {
                    // 使用 Task.Delay 提供一个短暂的冷却时间，防止双击的第二次事件触发
                    await Task.Delay(cooldownMs);

                    // 重新启用控件 (最好检查控件是否仍然存在或有效)
                    if (control != null) // 简单的检查
                    {
                        control.IsEnabled = true;
                        Debug.WriteLine($"Control re-enabled for action: {originalAction.Method.Name}");
                    }
                    isBusy = false; // 重置忙碌状态
                }
            }
            else if (sender is UIElement c && !c.IsEnabled)
            {
                Debug.WriteLine("Click ignored (control already disabled)");
            }
            else
            {
                Debug.WriteLine("Click ignored (sender is not UIElement or null)");
            }
        };
    }

    private async void UIElement_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // todo
        if (string.IsNullOrEmpty(deviceInfo?.WindowsShowImage)) return;
        //string imageUrl = "C:\\Users\\MC\\Pictures\\uToolsWallpapers\\wallhaven-o3km89.png";
        var imageUrl = deviceInfo.WindowsShowImage;
        if (sender is not Carousel { PageIndex: 0 })
            return;

        var filepath = await CarouselsView.DownloadAndSaveImageAsync(imageUrl);

        var messagePopupViewModel = new MessagePopupViewModel();
        if (!Uri.TryCreate(filepath, UriKind.Absolute, out var uri))
            //Growl.Warning("配置文件路径不存在");
            Log.Error("window show image 弹出图不存在");
        messagePopupViewModel.FilePath = filepath;
        messagePopupViewModel.Uri = uri;
        var messagePopup = new MessagePopup(messagePopupViewModel);

        Dispatcher.Invoke(() =>
        {
            var moveCenter = Notification.Show(messagePopup, ShowAnimation.Fade);
            moveCenter.MoveCenter();
            if (messagePopup.DataContext is not MessagePopupViewModel view)
                return;
            view.ChildWindowCancelInit(ViewOnChildWindowCancel);
            return;

            void ViewOnChildWindowCancel(object o, EventArgs e)
            {
                moveCenter.Close();
            }
        });
    }



    #region 打印队列展示

    private IntPtr _queueHandle = IntPtr.Zero;
    private CancellationTokenSource _queueShowTokenSource;
    private int _findQueueAsInt;

    public bool FindQueue
    {
        get => Interlocked.CompareExchange(ref _findQueueAsInt, 0, 0) == 1;
        set
        {
            int newValue = value ? 1 : 0;
            Interlocked.Exchange(ref _findQueueAsInt, newValue);
        }
    }


    public void Handle(NewPrintTaskMessage message)
    {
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

                await Task.Delay(500);  // 等待100毫秒
                string pcName = Environment.MachineName;
                var windowTitle = $"{pcName} 上的 {message.PrinterName}";

                var queueList = new string[] { windowTitle, message.PrinterName };
                foreach (var title in queueList)
                {
                    windowTitle = title;
                    Win32Api.EnumWindows(Callback, IntPtr.Zero);
                    if (mainWindowHandle != IntPtr.Zero)
                    {
                        break;
                    }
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
                    Log.Info($"找到了打印队列窗口：{enumTitle}，类名：{findClassName}");
                    return false; // 找到了打印队列窗口，停止枚举

                }


                if (mainWindowHandle == IntPtr.Zero) continue;
                break;
            }


            if (mainWindowHandle != IntPtr.Zero)
            {
                Log.Info($"枚举窗口 mainWindowHandle{mainWindowHandle}");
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
            Log.Info($"枚举窗口成功 {_queueHandle} 设置为{hWndNewParent}子窗口");
            ShowQueue(_queueHandle);
        }
        else
        {
            Log.Error($"枚举窗口失败 {_queueHandle} 设置为{hWndNewParent}子窗口");
        }

    }
    public void Handle(AllJobCompletedMessage message)
    {
        Log.Info("打印任务全部完成");
        _queueShowTokenSource?.Cancel();
        NativeWindowMethods.CloseWindowByHandle(_queueHandle);
        _queueHandle = IntPtr.Zero;
    }
    private void ShowQueue(IntPtr externalAppHandle)
    {


        if (externalAppHandle == IntPtr.Zero)
        {
            return;
        }
        Dispatcher.Invoke(() =>
        {
            try
            {

                var cancellationToken = _queueShowTokenSource.Token;
                // 获取 WPF 窗口内控件的位置和大小
                var targetControl = this.Carousel; // 替换为您的目标控件
                var targetControlTopLeft = targetControl.PointToScreen(new Point(0, 0));
                int targetControlWidth = (int)targetControl.ActualWidth;
                int targetControlHeight = (int)targetControl.ActualHeight;

                // 将外部程序窗口移动到控件的位置并设置尺寸
                int posX = (int)targetControlTopLeft.X;
                int posY = (int)targetControlTopLeft.Y;

                // 调整外部窗口的大小和位置以匹配控件
                //NativeWindowMethods.ShowWindowsPosTop(externalAppHandle, posX, posY, targetControlWidth, targetControlHeight);
                NativeWindowMethods.DisableWindowClicks(externalAppHandle);
                NativeWindowMethods.MoveExternalWindow(externalAppHandle, 740, 30, targetControlWidth, targetControlHeight + 50);
                cancellationToken.ThrowIfCancellationRequested();
                string message = $"打印队列位置  posX {posX} posY {posY} width{targetControlWidth} height{targetControlHeight}";
                Log.Info(message);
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
                Log.Error($"ShowQueue {exception}");
            }

        });


    }


    #endregion



    // public void Handle(CloudPrinterChangeMessage message)
    // {
    //
    //     if (message == null) return;
    //     _ = ResetAsync();
    // }
}