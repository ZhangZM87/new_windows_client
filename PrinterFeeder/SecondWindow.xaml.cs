using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Enums;
using CustomControlLibrary.Events;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using CustomControlLibrary.Model.Vo;
using CustomControlLibrary.View.Pages;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Constant;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterFedder.View.Pages;
using PrinterFeeder.Constant;
using PrinterFeeder.Dialog;
using PrinterFeeder.Library;
using PrinterFeeder.Service;
using PrinterFeeder.ViewModel;
using PrinterFeeder.Views;
using PrinterUtility.Http;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CampusPassPage = PrinterFeeder.Views.CampusPassPage;
using GlobalScanStatus = PrinterCommon.Statics.GlobalScanStatus;
using Window = System.Windows.Window;

namespace PrinterFeeder;

/// <summary>
///     CopyPreviewWindow.xaml 的交互逻辑
/// </summary>
public partial class SecondWindow : Window
{
    private readonly ILog _log = LogManager.GetLogger(typeof(SecondWindow));

    private readonly MediaPlayer _mediaPlayer = new();
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    private readonly CampusPassService _campusPassService = App.Container.Resolve<CampusPassService>();
    public static string _activePageName;
    private readonly bool _switchFreePrint;
    private readonly MainWindowViewModel _mainWindowViewModel = App.Container.Resolve<MainWindowViewModel>();
    public SecondWindow()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        Loaded += MainWindow_Loaded;
        Deactivated += MainWindow_Deactivated;
        WindowState = WindowState.Maximized;
        //代码在这
        Height = SystemParameters.MaximizedPrimaryScreenHeight;
        Width = SystemParameters.MaximizedPrimaryScreenWidth;
        //OrderIndex orderIndex = new OrderIndex();
        //orderIndex.GoOrderIndex += GoOrder
        RegisterHandler();
        _switchFreePrint = _mainWindowViewModel.SwitchFreePrint;
    }
    //禁用触摸到底部窗口抖动
    protected override void OnManipulationBoundaryFeedback(ManipulationBoundaryFeedbackEventArgs e)
    {
        // 方法里面不需要写任何代码，就能解决这个问题
    }



    private void RegisterHandler()
    {
        messenger.Register<MyEventArgs>(this, GoOrder);
        messenger.Register<GoBackMessage>(this, GoBack);
        messenger.Register<UnableToPrintMessage>(
this,
(s, e) =>
{
    Growl.Warning(e.Message);
}
);
        messenger.Register<GoPrintMessage>(
this,
(s, e) =>
{
    GoPrint(s, e);
}
);
        messenger.Register<GoHomeMessage>(this, async (s, arg) =>
        {
            await ClearCache();
            Application.Current.Dispatcher.Invoke(() =>
            {
                Close();
            });
        });
    }


    private async void GoPrint(object s, GoPrintMessage e)
    {
        GlobalFilePages.FilePages = new List<FilePage>();
        //GlobalFilePages.FilePages.Add(new FilePage());
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadImage";
        var deviceId = Properties.Settings.Default.DeviceId;
        try
        {
            var postData = new Dictionary<string, string>
                {
                    { "device_id", deviceId }
                };
            var result = await CurlClient.UploadAsync<ResultVo<FilePage>>(
                url,
                e.MerImage,
                postData
            );
            if (result?.code == 200)
            {
                var filePage = result.data;
                GlobalFilePages.FilePages.Add(filePage);
                GoOrder(this, e);
            }
            else
            {
                Growl.Warning(LangHelper.GetLocalizedString("FileProcessingFailed"));
            }
        }
        catch (Exception ex)
        {
            _log.Error("GoPrint", ex);
            Growl.Warning($"{LangHelper.GetLocalizedString("OrderRequestError")}:{ex.Message}");
        }
    }
    private void GoBack(object recipient, GoBackMessage message)
    {
        this.Dispatcher.Invoke(() =>
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        });
    }

    private void MainWindow_Deactivated(object sender, EventArgs e)
    {
        //try
        //{
        //    // 获取具有焦点的窗口句柄
        //    IntPtr foregroundWindowHandle = GetForegroundWindow();
        //    // 获取窗口所属进程 ID
        //    GetWindowThreadProcessId(foregroundWindowHandle, out uint processId);
        //    // 根据进程 ID 获取进程实例
        //    Process process = Process.GetProcessById((int)processId);
        //    // 获取进程的名称
        //    string processName = process.ProcessName;
        //    if (processName != "PrinterFeeder")
        //    {
        //        this.Topmost = true;
        //    }
        //}
        //catch { }
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        double screenWidth = (int)SystemParameters.MaximizedPrimaryScreenWidth;
        double screenHeight = (int)SystemParameters.MaximizedPrimaryScreenHeight;
        var topPanelHeight = (int)(125 * screenHeight / 900);
        var frameGridHeight = (int)screenHeight - topPanelHeight;
        topPanel.Width = screenWidth;
        topPanel.Height = topPanelHeight;
        frameGrid.Width = screenWidth;
        frameGrid.Height = frameGridHeight;
        MainFrame.Width = screenWidth;
        MainFrame.Height = frameGridHeight;
    }

    private void InitializeCountdownTimer()
    {
        CountdownTimer.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        CountdownTimer.Instance.Start();
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        GoHome(sender, EventArgs.Empty);
    }

    private void OpenPhotoPage(object sender, PhotoCopyItemEvent e)
    {
        List<PhotoItemVo> items = new List<PhotoItemVo>();

        switch (e.Key)
        {
            case "IdCard":
                {
                    NavigateTitle.Text = LangHelper.GetLocalizedString("IDCopy");
                    var item = new PhotoItemVo() { BackroundImage = LangHelper.GetLocalizedString("IDCardPortrait"), Title = LangHelper.GetLocalizedString("portrait"), OnClickProperty = HukouyBookHousehold, Width = 89, Heigth = 56 };
                    var item1 = new PhotoItemVo() { BackroundImage = LangHelper.GetLocalizedString("IdCardBackGround"), Title = LangHelper.GetLocalizedString("EmblemSide"), OnClickProperty = HukouyBookHousehold, Width = 89, Heigth = 56 };
                    items.Add(item);
                    items.Add(item1);
                }
                break;
            case "HukouBook":
                {
                    NavigateTitle.Text = LangHelper.GetLocalizedString("ResidenceBooklet");
                    var item = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/HukouBook.png", Title = LangHelper.GetLocalizedString("HomePage"), OnClickProperty = HukouyBookHousehold, Width = 143, Heigth = 105 };
                    var item1 = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/HukouBook.png", Title = LangHelper.GetLocalizedString("PersonalPage"), OnClickProperty = HukouyBookHousehold, Width = 143, Heigth = 105 };
                    items.Add(item);
                    items.Add(item1);
                }

                break;
            case "StudentID":
                {
                    NavigateTitle.Text = LangHelper.GetLocalizedString("StudentID");
                    var item = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/StudentID.png", Title = LangHelper.GetLocalizedString("StudentID"), OnClickProperty = HukouyBookHousehold, Width = 109, Heigth = 76 };
                    items.Add(item);
                }

                break;
            case "GraduationCertificate":
                {
                    NavigateTitle.Text = LangHelper.GetLocalizedString("GraduationCertificate");
                    var item = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/GraduationCertificate.png", Title = LangHelper.GetLocalizedString("GraduationCertificate"), OnClickProperty = HukouyBookHousehold, Width = 171, Heigth = 243 };
                    items.Add(item);
                }

                break;
            case "CETCertificate":
                {
                    NavigateTitle.Text = LangHelper.GetLocalizedString("Cet-4Certificat");
                    var item = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/CETCertificate.png", Title = LangHelper.GetLocalizedString("Cet-4Certificat"), OnClickProperty = HukouyBookHousehold, Width = 236, Heigth = 161 };
                    items.Add(item);
                }

                break;
            case "IDAndHukou":
                {
                    var residenceBooklet = LangHelper.GetLocalizedString("ResidenceBooklet");
                    var id = LangHelper.GetLocalizedString("ID");
                    NavigateTitle.Text = $"{id}+{residenceBooklet}";
                    var item = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/IdCard.png", Title = id, OnClickProperty = HukouyBookHousehold, Width = 89, Heigth = 56 };
                    var item1 = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/HukouBook.png", Title = residenceBooklet, OnClickProperty = HukouyBookHousehold, Width = 149, Heigth = 110 };
                    items.Add(item);
                    items.Add(item1);
                }

                break;
            case "IDAndSocialSecurityCard":
                {
                    var id = LangHelper.GetLocalizedString("ID");
                    var socialSecurityCard = LangHelper.GetLocalizedString("SocialSecurityCard");
                    NavigateTitle.Text = $"{id}+{socialSecurityCard}";
                    var item = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/IdCard.png", Title = id, OnClickProperty = HukouyBookHousehold, Width = 89, Heigth = 56 };
                    var item1 = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/GraduationCertificate.png", Title = socialSecurityCard, OnClickProperty = HukouyBookHousehold, Width = 89, Heigth = 56 };
                    items.Add(item);
                    items.Add(item1);
                }

                break;
            case "ThreeHukouBooks":
                {
                    NavigateTitle.Text = LangHelper.GetLocalizedString("ThreehouseholdBooks");
                    var residenceBooklet = LangHelper.GetLocalizedString("ResidenceBooklet");
                    var item = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/HukouBook.png", Title = residenceBooklet, OnClickProperty = HukouyBookHousehold, Width = 149, Heigth = 110 };
                    var item1 = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/HukouBook.png", Title = residenceBooklet, OnClickProperty = HukouyBookHousehold, Width = 149, Heigth = 110 };
                    var item2 = new PhotoItemVo() { BackroundImage = "pack://siteoforigin:,,,/Resource/image/HukouBook.png", Title = residenceBooklet, OnClickProperty = HukouyBookHousehold, Width = 149, Heigth = 110 };
                    items.Add(item);
                    items.Add(item1);
                    items.Add(item2);
                }

                break;
            default:
                break;

        }
        var photoItemPage = App.Container.Resolve<PhotoItemPage>();
        photoItemPage.InitItems(items);
        MainFrame.Navigate(photoItemPage);

    }
    private void HukouyBookHousehold(object sender, PhotoItemEvent e)
    {
        try
        {

            //mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/FrontScan.MP3"));
            //mediaPlayer.Volume = 1f;
            //mediaPlayer.Play();
            var settingDialog = new PhotoPopup(e.Title);

            HandyControl.Controls.Dialog.Show(settingDialog, Tokens.ScanToken);
            settingDialog.ChildWindowCancel += (_, _) =>
            {
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    HandyControl.Controls.Dialog.Close(Tokens.ScanToken);

                });
            };
            settingDialog.EndScaning += (s, arg) =>
            {

                End_Scaning(e.Item);
            };
        }
        catch (Exception ex)
        {
            _log.Error("ContinueScan", ex);
        }
    }

    private void End_Scaning(PhotoItemVo item)
    {
        var list = GlobalVariables.GlobalStringList;
        if (list.Count <= 0) return;
        var filepath = list[0];

        _ = HandleCard(filepath, item);
    }

    private async Task HandleCard(string filepath, PhotoItemVo item)
    {
        await Task.Run(async () =>
        {
            messenger.Send<SingleScanEndMessage>(new SingleScanEndMessage() { Item = item });
            var url = "windows/handleImage";
            try
            {
                var postData = new Dictionary<string, string>
                {
                    { "handle", "card" },
                    { "w", item.Width.ToString() },
                    { "h", item.Heigth.ToString() },
                    { "enhance_mode", "1" },
                    { "crop_image", "1" },
                    { "crop_scene", "1" },
                    { "round_image", "1" },
                    { "round", "1" },
                    { "correct_direction", "0" },
                    { "url", url }
                };
                var result = await CurlClient.UploadScanImage<
                    ResultVo<HandleFilePage>
                >(url, filepath, postData);
                if (result?.code == 200)
                {
                    var filePage = result.data;
                    var downloadPath = Library.DrawingImage.GetFilePath();
                    var imgUrl =
                        filePage.handle != null && !string.IsNullOrEmpty(filePage.handle.round)
                            ? filePage.handle.round
                            : filePage.Url;
                    var downloader = new DownloaderManager();
                    var res = await downloader.DownloadFileAsync(imgUrl, downloadPath);

                    if (res)
                    {

                        var newFile = Library.DrawingImage.GetFilePath();
                        ImageUtil.RotateImage(downloadPath, newFile);
                        _log.Info($"扫描王文件 uri{url} 文件{downloadPath}");

                        _log.Info($"反转文件{newFile}");
                        GlobalVariables.GlobalStringList.Clear();

                        var mregePath = Library.DrawingImage.GetFilePath();

                        messenger.Send<ProcessingCompletedMessage>(new ProcessingCompletedMessage
                        { Item = item, MerageImagePath = mregePath, ProcessingCompletedImageFile = newFile });
                    }
                    else
                    {
                        this.Dispatcher.Invoke(() =>
                        {
                            item.ImageLoadState = ImageLoadState.Default;
                        });
                        Growl.Error(LangHelper.GetLocalizedString("ImageDownloadFailed"));
                    }
                }
                else
                {
                    this.Dispatcher.Invoke(() =>
                    {
                        item.ImageLoadState = ImageLoadState.Default;
                    });
                    Growl.Error(LangHelper.GetLocalizedString("ImageProcessingFailed"));
                }
            }
            catch (Exception ex)
            {
                this.Dispatcher.Invoke(() =>
                {
                    item.ImageLoadState = ImageLoadState.Default;
                });
                Growl.Error($"{LangHelper.GetLocalizedString("ImageProcessingError")}:{ex.Message}");
            }
        });


    }

    public void Window_Nav(string pageName)
    {
        _log.Info($"Window_Nav pageName{pageName}");
        switch (pageName)
        {
            case "ShootPage":
                {
                    var shootPage = App.Container?.Resolve<ShootPage>();
                    MainFrame.Navigate(shootPage);
                }
                break;
            case "TipsImagePage":
                {
                    var tipsImage = App.Container?.Resolve<TipsImagePage>();
                    tipsImage.ShowImage(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o39.ico");
                    tipsImage.GoBack += ReturnToMainWindow;
                    MainFrame.Navigate(tipsImage);
                }
                break;
            case "PhotoCopy":
                {
                    //OpenPhotoUploadPage(this, EventArgs.Empty);
                    //break;
                    NavigateTitle.Text = LangHelper.GetLocalizedString("PhotoCopy");
                    var copyList = new PhotoCopyList();
                    copyList.Register(
                        new System.Collections.Generic.List<CustomControlLibrary.ViewModel.PhotoCopyItemViewModel>()
                        {
                            //new PhotoCopyItemViewModel() {Key = "IdCard", Title = LangHelper.GetLocalizedString("IDCard") ,ImageSource="pack://siteoforigin:,,,/Resource/image/IdCard.png", OnClickProperty= OpenPhotoUploadPage},
                            new PhotoCopyItemViewModel() {Key = "IdCard", Title = LangHelper.GetLocalizedString("IDCard") ,ImageSource="pack://siteoforigin:,,,/Resource/image/IdCard.png", OnClickProperty= OpenPhotoPage},
                            new PhotoCopyItemViewModel() {Key = "HukouBook", Title = LangHelper.GetLocalizedString("ResidenceBooklet") ,ImageSource= "pack://siteoforigin:,,,/Resource/image/HukouBook.png",OnClickProperty= OpenPhotoPage },
                            new PhotoCopyItemViewModel() {Key="StudentID", Title = LangHelper.GetLocalizedString("StudentID") ,ImageSource = "pack://siteoforigin:,,,/Resource/image/StudentID.png" ,OnClickProperty= OpenPhotoPage},
                            new PhotoCopyItemViewModel() {Key="GraduationCertificate" ,Title = LangHelper.GetLocalizedString("GraduationCertificate") , ImageSource = "pack://siteoforigin:,,,/Resource/image/GraduationCertificate.png", OnClickProperty = OpenPhotoPage},
                            new PhotoCopyItemViewModel() {Key = "CETCertificate", Title = LangHelper.GetLocalizedString("Cet_4Certificate") , ImageSource = "pack://siteoforigin:,,,/Resource/image/CETCertificate.png", OnClickProperty = OpenPhotoPage},
                            new PhotoCopyItemViewModel() {Key = "IDAndHukou", Title = $"{LangHelper.GetLocalizedString("ID")}+{LangHelper.GetLocalizedString("ResidenceBooklet")}" ,ImageSource = "pack://siteoforigin:,,,/Resource/image/IDAndHukou.png",OnClickProperty= OpenPhotoPage },
                            new PhotoCopyItemViewModel() {Key="IDAndSocialSecurityCard", Title =$"{LangHelper.GetLocalizedString("ID")}+{LangHelper.GetLocalizedString("SocialSecurityCard")}" , ImageSource = "pack://siteoforigin:,,,/Resource/image/IDAndSocialSecurityCard.png", OnClickProperty = OpenPhotoPage},
                            new PhotoCopyItemViewModel() {Key = "ThreeHukouBooks", Title = LangHelper.GetLocalizedString("ThreehouseholdBooks") ,ImageSource = "pack://siteoforigin:,,,/Resource/image/ThreeHukouBooks.png",OnClickProperty= OpenPhotoPage}
                        }
                    );
                    MainFrame.Navigate(copyList);
                    break;
                }
            case "CampusPassPage":
                {
                    NavigateTitle.Text = "校园通";
                    var campus = App.Container.Resolve<CampusPassPage>();

                    campus.SelectedItemChanged += Campus_SelectedItemChanged;
                    campus.GoPrint(Campus_GoPrintEvent);

                    MainFrame.Navigate(campus);

                    Task.Run(async () =>
                    {
                        var category = await _campusPassService.Category();
                        campus.InitData(category);
                    });

                    break;
                }
            case "CopyPreviewPage":
                {
                    NavigateTitle.Text = "阅览";
                    var type = GlobalScanStatus.type;
                    var copyPreview = App.Container.ResolveNamed<CopyPreviewPage>(type);
                    MainFrame.Navigate(copyPreview);
                    break;
                }
            case "PhotoUploadPage":
                {
                    NavigateTitle.Text = "证件照";
                    var photoUploadPage = new PhotoUploadPage();
                    //photoUploadPage.GoOrderIndex += GoOrder;
                    //photoUploadPage.GoHome += GoHome;
                    WeakEventManager<PhotoUploadPage, EventArgs>.AddHandler(
                        photoUploadPage,
                        "GoOrderIndex",
                        GoOrder
                    );
                    MainFrame.Navigate(photoUploadPage);
                    break;
                }

            case "PhotoGuidePage":
                {
                    NavigateTitle.Text = "身份证";
                    var photoGuidePage = new PhotoGuidePage();
                    WeakEventManager<PhotoGuidePage, EventArgs>.AddHandler(
                        photoGuidePage,
                        "GoReadPage",
                        GoReadPage
                    );

                    MainFrame.Navigate(photoGuidePage);
                    photoGuidePage = null;
                    break;
                }

            case "PhotoReadPage":
                {
                    NavigateTitle.Text = "身份证";
                    var photoReadPage = new PhotoReadPage();
                    WeakEventManager<PhotoReadPage, EventArgs>.AddHandler(
                        photoReadPage,
                        "GoReadResultPage",
                        GoReadResultPage
                    );
                    photoReadPage.Init();

                    MainFrame.Navigate(photoReadPage);

                    photoReadPage = null;
                    break;
                }
            case "PhotoPreviewPage":
                {
                    NavigateTitle.Text = "身份证预览";
                    var photoPreviewPage = new PhotoPreviewPage();
                    WeakEventManager<PhotoPreviewPage, EventArgs>.AddHandler(
                        photoPreviewPage,
                        "GoOrderIndex",
                        GoOrder
                    );
                    MainFrame.Navigate(photoPreviewPage);
                    break;
                }
            case "UDiskPage":
                {
                    NavigateTitle.Text = "U盘";
                    var uDiskPage = new UDiskPage();
                    //photoUploadPage.GoOrderIndex += GoOrder;
                    //photoUploadPage.GoHome += GoHome;
                    WeakEventManager<UDiskPage, EventArgs>.AddHandler(
                        uDiskPage,
                        "GoOrderIndex",
                        GoOrder
                    );
                    MainFrame.Navigate(uDiskPage);
                    uDiskPage = null;
                    break;
                }
            case "OrderIndex":
                {
                    NavigateTitle.Text = "订单";
                    var orderIndex = new OrderIndex();
                    //orderIndexWeakRef = new WeakReference<OrderIndex>(orderIndex);
                    //orderIndex.GoOrderIndex += GoPay;
                    //orderIndex.GoHome += GoHome;
                    WeakEventManager<OrderIndex, EventArgs>.AddHandler(
                        orderIndex,
                        "GoOrderIndex",
                        GoPay
                    );
                    //_mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/SelectParams.MP3"));
                    //_mediaPlayer.Volume = 1f;
                    //_mediaPlayer.Play();
                    //_mediaPlayer.Close();
                    // 身份证复印多次播放语音
                    //_ = VoiceUtil.Play(VoiceUris.SELECT_PARAMS);
                    MainFrame.Navigate(orderIndex);
                    break;
                }
            case "PayMoneyPage":
                {
                    NavigateTitle.Text = "支付";
                    var payMoneyPage = new NewPayMoneyPage();
                    //var payMoneyPage1 = new PayMoneyPage();
                    //payMoneyPage.GoOrderIndex += GoDetail;
                    //payMoneyPage.GoHome += GoHome;
                    WeakEventManager<NewPayMoneyPage, EventArgs>.AddHandler(
                        payMoneyPage,
                        "GoOrderIndex",
                        GoDetail
                    );

                    MainFrame.Navigate(payMoneyPage);
                    break;
                }
            case "OrderDetailPage":
                {
                    BackIcon.Visibility = Visibility.Collapsed;
                    Line.Visibility = Visibility.Collapsed;
                    NavigateTitle.Text = "订单详情";
                    var orderDetailPage = new OrderDetailPage();
                    _ = VoiceUtil.Play(VoiceUris.PRINTING);
                    MainFrame.Navigate(orderDetailPage);
                    break;
                }
        }

        //while (MainFrame.CanGoBack)
        //{
        //    MainFrame.RemoveBackEntry();
        //}
        _activePageName = pageName;
    }

    private void TipsImage_GoBack(object sender, EventArgs e)
    {
        throw new NotImplementedException();
    }

    private async void Campus_GoPrintEvent(object sender, CustomControlLibrary.ViewModel.CoverEntryViewModel e)
    {
        try
        {
            if (await _campusPassService.InitPrint(e))
            {
                GoOrder(this, new MyEventArgs("订单"));
            }
        }
        catch (Exception ex)
        {
            Growl.Error($"请求打印失败 {ex.Message}");
            _log.Error("Campus_GoPrintEvent", ex);
        }


    }

    private async void Campus_SelectedItemChanged(object sender, CampusPassVo e)
    {
        try
        {
            if (e.Items.Count > 0)
            {
                return;
            }
            await _campusPassService.GetItems(e);
        }
        finally
        {
            if (sender is CampusPassPage page)
            {
                page.SelectedItem(e);
            }
        }
    }

    private void GoOrder(object sender, EventArgs e)
    {
        if (e is MyEventArgs myEventArgs)
        {
            var order = myEventArgs.Order;
            // 这里可以使用传递的订单字符串
            NavigateTitle.Text = order;
        }

        Window_Nav("OrderIndex");
    }

    private void GoPay(object sender, EventArgs e)
    {
        if (e is MyEventArgs myEventArgs)
        {
            var order = myEventArgs.Order;
            // 这里可以使用传递的订单字符串
            NavigateTitle.Text = order;
        }

        Window_Nav(_switchFreePrint ? "OrderDetailPage" : "PayMoneyPage");
    }

    private void GoDetail(object sender, EventArgs e)
    {
        if (e is MyEventArgs myEventArgs)
        {
            var order = myEventArgs.Order;
            // 这里可以使用传递的订单字符串
            NavigateTitle.Text = order;
        }

        Window_Nav("OrderDetailPage");
    }

    private void GoReadPage(object sender, EventArgs e)
    {
        Window_Nav("PhotoReadPage");
    }

    private void GoReadResultPage(object sender, EventArgs e)
    {
        Window_Nav("PhotoPreviewPage");
    }

    private void ReturnToMainWindow(object sender, RoutedEventArgs e)
    {
        switch (_activePageName)
        {
            case "TipsImagePage":
                _activePageName = string.Empty;
                break;
            case "PhotoUploadPage":
                // 检查是否到达了应用程序的第一级页面
                //await ClearCache();
                Close();
                return;
            case "OrderIndex" when Classify.Key == "copy_paper":
                {
                    NavigateTitle.Text = "阅览";
                    _activePageName = "CopyPreviewPage";
                    break;
                }
            case "OrderIndex" when Classify.Key == "read_document":
                {
                    NavigateTitle.Text = "阅览";
                    _activePageName = "CopyPreviewPage";
                    break;
                }
            case "OrderIndex" when Classify.Key == "scan_document":
                {
                    //photoUploadPage.GoHome += GoHome;
                    NavigateTitle.Text = "证件照";
                    _activePageName = "PhotoGuidePage";
                    break;
                }
            case "PayMoneyPage":
                {
                    //orderIndex.GoHome += GoHome;
                    NavigateTitle.Text = "订单";
                    _activePageName = "OrderIndex";
                    break;
                }
            case "OrderDetailPage":
                {
                    //payMoneyPage.GoHome += GoHome;
                    NavigateTitle.Text = "支付";
                    _activePageName = "PayMoneyPage";
                    break;
                }
            case "UDiskPage":
                {
                    NavigateTitle.Text = "U盘";
                    _activePageName = "UDiskPage";
                    break;
                }

            case "PhotoReadPage":
                {
                    NavigateTitle.Text = "身份证";
                    _activePageName = "PhotoGuidePage";
                    break;
                }
            case "CopyPreviewPage":
                {
                    var copyPreview = App.Container?.ResolveNamed<CopyPreviewPage>("scan");
                    copyPreview.Reset();
                    copyPreview = App.Container?.ResolveNamed<CopyPreviewPage>("feeder");
                    copyPreview.Reset();
                    break;
                }
            case "PhotoPreviewPage":
                {
                    if (MainFrame.CanGoBack)
                        MainFrame.GoBack();
                    NavigateTitle.Text = "身份证";
                    _activePageName = "PhotoGuidePage";
                    break;
                }
        }

        if (MainFrame.CanGoBack)
            MainFrame.GoBack();
        else
            Close();
    }

    private void GoGuidePage(object sender, EventArgs e)
    {
        Window_Nav("PhotoGuidePage");
    }

    private void GoHome(object sender, EventArgs e)
    {
        //await ClearCache();
        //Close();
        messenger?.Send(new GoHomeMessage(this));
    }

    private async void Window_Unloaded(object sender, RoutedEventArgs e)
    {
        _mediaPlayer.Stop();
        _mediaPlayer.Close();
        await ClearCache();
    }

    private async Task ClearCache()
    {
        // 清理 UI 相关的部分放到主线程上执行
        await Application.Current.Dispatcher.InvokeAsync(() =>
        {
            // 清空导航历史，确保是在 UI 线程操作
            while (MainFrame.CanGoBack)
                MainFrame.RemoveBackEntry();
        });

        // 异步清理非 UI 相关部分，在后台线程处理
        await Task.Run(() =>
        {
            // 清空全局变量
            GlobalVariables.GlobalStringList.Clear();
            GlobalFilePages.FilePages.Clear();

            // 停止倒计时（假设不需要访问 UI 线程）
            CountdownTimer.Instance.Stop();

            // 手动触发垃圾回收（谨慎使用，放到后台线程）
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        });
        messenger.UnregisterAll(this);
        //while (MainFrame.CanGoBack)
        //{
        //    MainFrame.RemoveBackEntry();
        //}
        //GlobalVariables.GlobalStringList.Clear();
        //GlobalFilePages.FilePages.Clear();
        //CountdownTimer.Instance.Stop();
        //this.DataContext = null;
        ////// 手动触发垃圾回收
        ////GC.Collect();
        ////GC.WaitForPendingFinalizers();
        ////GC.Collect();
    }
}
