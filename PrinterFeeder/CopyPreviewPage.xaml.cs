using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using CustomControlLibrary.View;
using CustomControlLibrary.View.Dialogs;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Constant;
using PrinterCommon.Models;
using PrinterCommon.Models.Dto;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterFeeder.Constant;
using PrinterFeeder.Dialog;
using PrinterFeeder.Library;
using PrinterFeeder.Properties;
using Scaner;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CountdownTimer = PrinterFeeder.Library.CountdownTimer;
using GlobalScanStatus = PrinterCommon.Statics.GlobalScanStatus;

namespace PrinterFeeder;

/// <summary>
///     CopyPreviewPage.xaml 的交互逻辑
/// </summary>
public partial class CopyPreviewPage : Page
{
    private readonly Dictionary<string, PreviewImageModule> _gridList = new();
    private DownLoadQrChanged downLoadQrChanged = new DownLoadQrChanged();
    private readonly ILog _log = LogManager.GetLogger(typeof(CopyPreviewPage));
    private readonly string _type;
    private readonly Dictionary<string, BitmapImage> images = new();
    private bool _isUploading = false;
    private readonly MediaPlayer mediaPlayer = new();

    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    private HandyControl.Controls.Dialog _dialog;

    private Point _scrollStartPoint;
    private Point _scrollStartOffset;

    public CopyPreviewPage(string type = "scan")
    {
        InitializeComponent();
        InitializeCountdownTimer();
        _type = type;

        RegisterHandle();
    }

    private void RegisterHandle()
    {
        messenger?.Register<ScanNewFileMessage>(this, (s, arg) =>
        {
            if (arg.Type != _type) return;
            if (arg.FileNames.Count == 0) return;
            AddImage(arg.FileNames);
            GlobalVariables.GlobalStringList.Clear();
        });
        messenger?.Register<GoHomeMessage>(this, (s, arg) => { Reset(); });
    }

    private void InitializeCountdownTimer()
    {
        CountdownTimer.Instance.ResetTime();
        CountdownTimer.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
    }

    public void Reset()
    {
        wrapPanel.Children.Clear();
        _gridList.Clear();
        downLoadQrChanged.FileChanged = true;
        ShowPreviewImage(string.Empty);
        images.Clear();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        scanText.Content = _type == "scan" ? "继续扫描" : "继续输稿";
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        _dialog?.Close();
        messenger?.Send(new GoHomeMessage(this));
    }


    private async void AddImage(List<string> filePaths)
    {
        Dispatcher.Invoke(() =>
        {
            mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/FinishScan.MP3"));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
        });

        foreach (var filepath in filePaths)
        {
            if (_gridList.ContainsKey(filepath))
                return;
            Dispatcher.Invoke(() =>
            {
                var imageItem = CreatePreviewImageModule(filepath);
                wrapPanel.Children.Add(imageItem);
                wrapPanel.UpdateLayout(); // 强制刷新布局
                _gridList.Add(filepath, imageItem);
                downLoadQrChanged.FileChanged = true;
                _ = imageItem.InitImage();
            });
        }
        ShowPreviewImage(filePaths.First());
    }

    private PreviewImageModule CreatePreviewImageModule(string filepath)
    {
        var imageItem = new PreviewImageModule(filepath);
        imageItem.PreviewEvent += Preview_Click;
        imageItem.CloseEvent += Delete_Click;
        return imageItem;
    }

    private async void GoPrint(object sender, EventArgs e)
    {
        if (_isUploading)
        {
            Growl.Info("文件上传中，请稍候...");
            return;
        }
        _isUploading = true;
        try
        {
            if (_gridList.Count == 0)
            {
                Growl.Warning("请先扫描文件！");
                return;
            }

            GlobalFilePages.FilePages.Clear();
            GlobalFilePages.FilePages = new List<FilePage>();

            var fileName = DrawingImagePath.GetPdfFileName();
            PrinterUtility.Util.PdfUtil.ImagesToPdf(_gridList.Keys, fileName);

            var filePage = await UploadFile(fileName);
            if (filePage != null)
            {
                mediaPlayer.Stop();
                mediaPlayer.Close();
                GlobalFilePages.Add(filePage);
                messenger?.Send(new MyEventArgs("订单"));
            }
            else
            {
                Growl.Error(LangHelper.GetLocalizedString("FileUploadFailed"));
            }
        }
        catch (Exception ex)
        {
            Growl.Error(LangHelper.GetLocalizedString("FileUploadFailed"));
            _log.Error("GoPrint", ex);
        }
        finally
        {
            _isUploading = false;
        }
    }

    private void Delete_Click(object sender, MouseButtonEventArgs e)
    {
        // 获取 Image 控件
        if (!(sender is Image clickedImage)) return;
        var tagValue = (string)clickedImage.Tag;
        if (tagValue == null) return;
        var delDialog = new DeletePopup(tagValue);
        // 使用弱事件订阅
        WeakEventManager<DeletePopup, EventArgs>
            .AddHandler(delDialog, "CloseClick", CloseDialog);
        WeakEventManager<DeletePopup, DelEventArgs>
            .AddHandler(delDialog, "ConfirmClick", DeleteGrid);
        _dialog = HandyControl.Controls.Dialog.Show(delDialog);
    }

    private async Task<FilePage> UploadImage(string filepath)
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadImage";
        var deviceId = Settings.Default.DeviceId;
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "device_id", deviceId }
            };
            var result = await CurlClient.UploadAsync<ResultVo<FilePage>>(url, filepath, postData);
            if (result.code == 200)
            {
                var filePage = result.data;
                return filePage;
            }
        }
        catch (Exception ex)
        {
            _log.Error("GetDeviceInfo", ex);
        }

        return null;
    }

    private async Task<FilePage> CreateImage(string filepath)
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/createImage";
        var deviceId = Settings.Default.DeviceId;
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "url", filepath },
                { "suffix", "jpeg" },
                { "classify_id", Classify.Id },
                { "device_id", deviceId }
            };
            var result = await CurlClient.PostAsync<ResultVo<FilePage>>(url, postData);
            if (result.code == 200)
            {
                var filePage = result.data;
                return filePage;
            }
        }
        catch (Exception ex)
        {
            _log.Error("CreateImage", ex);
        }

        return null;
    }

    private void ContinueScan(object sender, RoutedEventArgs e)
    {
        try
        {
            if (GlobalScanStatus.IsScaning)
            {
                Growl.Warning("请等待打印机准备完毕");
                return;
            }

            var popupCountdown = new PopupCountdown();
            popupCountdown.ResetTime();
            PopupCountdown.Instance.Start();

            //_ = VoiceUtil.Play(VoiceUris.COPY_START);
            mediaPlayer.Open(new Uri(VoiceUris.COPY_START));
            mediaPlayer.Play();
            if (_type == "scan")
            {
                var settingDialog = new ScanPopup(App.Container.Resolve<IScan>(), _type);

                settingDialog.EndScaning += (_, _) => { settingDialog?.Close(); };
                settingDialog.ChildWindowCancel += (_, _) =>
                {
                    EndCopyStartAudio(sender, e);
                    settingDialog?.Close();
                };

                settingDialog.EndScaning += EndScan;
                settingDialog.EndAudio += EndCopyStartAudio;
                settingDialog.EndTime += EndPopupTime;
                settingDialog.EndTime += (_, _) => { settingDialog?.Close(); };
                settingDialog.Topmost = true;
                settingDialog.Show();
            }
            else
            {
                var settingDialog = App.Container.Resolve<FeederPopup>();
                settingDialog.ChildWindowCancel += CloseDialog;
                settingDialog.EndScaning += EndScan;
                settingDialog.EndScaning += (s, e) => { settingDialog?.Close(); };
                settingDialog.EndAudio += EndCopyStartAudio;
                settingDialog.EndTime += EndPopupTime;
                settingDialog.Topmost = true;
                settingDialog.Show();
                //dialog = HandyControl.Controls.Dialog.Show(settingDialog);
                //settingDialog = null;
            }
        }
        catch (Exception ex)
        {
            _log.Error("ContinueScan", ex);
        }
    }

    private void EndPopupTime(object sender, EventArgs e)
    {
        CloseDialog();
    }

    private void EndCopyStartAudio(object sender, EventArgs e)
    {
        mediaPlayer.Stop();
    }

    private void CloseWindow(object sender, EventArgs e)
    {
        CloseDialog();
        messenger?.Send(new GoHomeMessage(this));
        //GoHome?.Invoke(this, EventArgs.Empty);
    }

    private void CloseDialog(object sender, EventArgs e)
    {
        EndCopyStartAudio(sender, e);
        CloseDialog();
    }

    private void DeleteGrid(object sender, DelEventArgs e)
    {
        if (_gridList.TryGetValue(e.Val, out var item))
        {
            wrapPanel.Children.Remove(item);
            _gridList.Remove(e.Val);
            images.Remove(e.Val);
            downLoadQrChanged.FileChanged = true;
        }

        ShowPreviewImage(_gridList.Count == 0 ? string.Empty : _gridList.First().Key);
        CloseDialog();
    }

    private void EndScan(object sender, EventArgs e)
    {
        PopupCountdown.Instance.Stop();
        CloseDialog();
    }

    /// <summary>
    ///     扫描王处理
    /// </summary>
    /// <param name="filepath"></param>
    /// <returns></returns>
    private async Task HandleCard(string filepath)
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
            var result = await CurlClient.UploadImage<ResultVo<HandleFilePage>>(url, filepath, postData);
            if (result.code == 200)
            {
                var filePage = result.data;
                GlobalVariables.Modify(filepath, filePage.Url);
            }
        }
        catch (Exception ex)
        {
            _log.Error("HandleCard", ex);
        }
    }

    private void Preview_Click(object sender, MouseButtonEventArgs e)
    {
        // 获取 Image 控件
        if (sender is not ContentControl clickedImage) return;
        var filepath = (string)clickedImage.Tag;
        if (filepath != null) ShowPreviewImage(filepath);
    }

    private void ShowPreviewImage(string filepath)
    {
        Dispatcher.Invoke(() =>
        {
            if (images.TryGetValue(filepath, out var image))
            {
                previewCard.Source = image;
            }
            else
            {
                var bitmapImage = new BitmapImage();
                if (string.IsNullOrEmpty(filepath)) filepath = "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/emptyFile.png";
                bitmapImage.BeginInit();
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad; // 必须设置，否则不能释放流
                //bitmapImage.DecodePixelWidth = 450;
                //bitmapImage.DecodePixelHeight = 580;
                bitmapImage.UriSource = new Uri(filepath, UriKind.Absolute);
                bitmapImage.EndInit();
                previewCard.Source = bitmapImage;
                if (!images.ContainsKey(filepath)) images.Add(filepath, bitmapImage);
            }
        });
    }

    private void CloseDialog()
    {
        _dialog?.Close();
    }

    private void UIElement_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // 记录鼠标按下时的初始位置
        _scrollStartPoint = e.GetPosition(this);
        _scrollStartOffset.X = scrollViewer.HorizontalOffset;
        _scrollStartOffset.Y = scrollViewer.VerticalOffset;
        scrollViewer.CaptureMouse();
    }

    private void UIElement_OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!scrollViewer.IsMouseCaptured) return;
        // 计算鼠标移动的距离
        Point currentPoint = e.GetPosition(this);
        double dX = currentPoint.X - _scrollStartPoint.X;
        double dY = currentPoint.Y - _scrollStartPoint.Y;

        // 设置滚动位置
        scrollViewer.ScrollToHorizontalOffset(_scrollStartOffset.X - dX);
        scrollViewer.ScrollToVerticalOffset(_scrollStartOffset.Y - dY);
    }

    private void UIElement_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        // 释放鼠标捕获
        scrollViewer.ReleaseMouseCapture();

    }

    private void TestImage(object sender, RoutedEventArgs e)
    {
        AddImage([@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico"]);
    }

    private void TestAlImages(object sender, RoutedEventArgs e)
    {
        var images = new List<string>();
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        images.Add(@"C:\Users\MC\Pictures\uToolsWallpapers\wallhaven-o3km89.ico");
        AddImage(images);
    }

    private async void Button_Click(object sender, RoutedEventArgs e)
    {
        // 1. 安全地获取按钮对象
        if (!(sender is Button button))
        {
            return;
        }

        // 检查按钮当前是否已被禁用，防止在异步操作开始前被快速连续点击
        if (!button.IsEnabled)
        {
            return;
        }

        try
        {
            // 2. 在开始执行异步操作前禁用按钮，防止重复点击
            button.IsEnabled = false;
            // 3. 将耗时的操作放到 Task.Run 中运行，不阻塞主 UI 线程
            await Task.Run(() =>
            {
                // 查找 U 盘的逻辑可以在后台线程中进行，虽然通常很快
                var usbDrive = DriveInfo.GetDrives()
                    .FirstOrDefault(d => d.DriveType == DriveType.Removable && d.IsReady) ?? throw new InvalidOperationException(LangHelper.GetLocalizedString("NotDetectedUDisk"));
                if (_gridList.Count == 0)
                {
                    // 抛出异常，让外层的 catch 块捕获并在 UI 线程处理 Growl
                    throw new InvalidOperationException("Images:" + LangHelper.GetLocalizedString("NoPicturesSave"));
                }
                //if (downLoadQrChanged.FileChanged || string.IsNullOrEmpty(downLoadQrChanged.MergePdf))
                //{
                var file = SaveImageToPdf(usbDrive);
                downLoadQrChanged.FileChanged = false;
                //}
                Growl.Success(LangHelper.GetLocalizedString("SuccessfullySavedPdfByUDisk", formatArgs: file));
            });
           
        }
        catch (InvalidOperationException ex)
        {
            // 捕获 Task.Run 中抛出的特定业务逻辑异常（如未找到 U 盘或图片）
            Growl.Warning(ex.Message); // 显示警告消息
            _log.Error(ex);
        }
        catch (Exception ex)
        {
            // 6. 捕获其他类型的异常，并在主 UI 线程显示错误消息
            Growl.Error(ex.Message);
            _log.Error(ex); // 记录详细错误日志
        }
        finally
        {
            // 7. 无论成功还是失败，都在操作完成后重新启用按钮
            button.IsEnabled = true;
        }

    }

    private string SaveImageToPdf(DriveInfo driveInfo = null)
    {

        var filePath = Library.DrawingImage.GetFileDir();
        // 准备输出路径，这部分也可以在后台线程完成
        downLoadQrChanged.MergePdf = Path.Combine(filePath, $"{Guid.NewGuid()}.pdf");
        var imagesToProcess = new List<BitmapImage>();
        foreach (var item in _gridList)
        {
            if (images.TryGetValue(item.Key, out var image))
            {
                imagesToProcess.Add(image);
            }
            else
            {
                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.UriSource = new Uri(item.Key, UriKind.Absolute);
                bitmapImage.EndInit();
                images.Add(item.Key, bitmapImage);
                imagesToProcess.Add(bitmapImage);
            }
        }
        if (images == null || images.Count == 0)
            throw new InvalidOperationException(LangHelper.GetLocalizedString("NoPicturesSave"));
        // 4. 执行真正的耗时操作：图片转 PDF 并保存
        PrinterUtility.Util.PdfUtil.ImagesToPdf(_gridList.Keys, downLoadQrChanged.MergePdf);
        if (driveInfo != null)
        {
            // 准备输出路径，这部分也可以在后台线程完成
            var usbFile = Path.Combine(driveInfo.RootDirectory.FullName, $"{Guid.NewGuid()}.pdf");
            File.Copy(downLoadQrChanged.MergePdf, usbFile);
            return usbFile;
        }

        return downLoadQrChanged.MergePdf;
    }

    private async void Button_Click_1(object sender, RoutedEventArgs e)
    {
        // 1. 安全地获取按钮对象
        if (!(sender is Button button))
        {
            return;
        }

        // 检查按钮当前是否已被禁用，防止在异步操作开始前被快速连续点击
        if (!button.IsEnabled)
        {
            return;
        }

        try
        {
            // 2. 在开始执行异步操作前禁用按钮，防止重复点击
            button.IsEnabled = false;
            // 3. 将耗时的操作放到 Task.Run 中运行，不阻塞主 UI 线程
            await Task.Run(async () =>
             {
                 if (downLoadQrChanged.FileChanged || string.IsNullOrEmpty(downLoadQrChanged.MergePdf))
                 {
                     downLoadQrChanged.MergePdf = SaveImageToPdf();
                 }
                 if (downLoadQrChanged.FileChanged || string.IsNullOrEmpty(downLoadQrChanged.FileUrl))
                 {
                     var result = await UploadFile(downLoadQrChanged.MergePdf);
                     downLoadQrChanged.FileUrl = result.Url;
                 }
                 downLoadQrChanged.FileChanged = false;
                 var obj = await DownLoadQr(downLoadQrChanged.FileUrl);
                 if (obj == null)
                 {
                     throw new Exception(LangHelper.GetLocalizedString("RequestException"));
                 }
                 this.Dispatcher.Invoke(() =>
                 {
                     var saveDialog = new QrSaveDialog();
                     saveDialog.SetImage(obj.Image);
                     var dialog = HandyControl.Controls.Dialog.Show(saveDialog, Tokens.ScanToken);
                     saveDialog.ChildWindowCancel += (_, _) =>
                     {
                         this.Dispatcher.Invoke(() =>
                         {
                             dialog.Close();
                             HandyControl.Controls.Dialog.Close(Tokens.ScanToken);
                         });
                     };
                 });
             });
        }
        catch (InvalidOperationException ex)
        {
            // 捕获 Task.Run 中抛出的特定业务逻辑异常（如未找到 U 盘或图片）
            Growl.Warning(ex.Message); // 显示警告消息
            _log.Error(ex);
        }
        catch (Exception ex)
        {
            // 6. 捕获其他类型的异常，并在主 UI 线程显示错误消息
            Growl.Error(ex.Message);
            _log.Error(ex); // 记录详细错误日志
        }
        finally
        {
            // 7. 无论成功还是失败，都在操作完成后重新启用按钮
            button.IsEnabled = true;
        }
    }


    private async Task<FilePage> UploadFile(string filePath)
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadFile";
        var deviceId = Settings.Default.DeviceId;
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "device_id", deviceId }
            };
            var result = await CurlClient.UploadFileAsync<ResultVo<FilePage>>(url, filePath, postData);
            postData = null;
            if (result.code == 200)
            {
                var filePage = result.data;
                return filePage;
            }
        }
        catch (Exception ex)
        {
            _log.Error("GetDeviceInfo", ex);
        }

        return null;
    }

    private async Task<DownLoadQrVo> DownLoadQr(string fileUrl)
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/downLoadQr";

        try
        {
            var postData = new Dictionary<string, string>
            {
                { "url", fileUrl }
            };
            var result = await CurlClient.PostAsync<ResultVo<DownLoadQrVo>>(url, postData);
            if (result.code == 200)
            {
                var vo = result.data;
                return vo;
            }
        }
        catch (Exception ex)
        {
            _log.Error("GetDeviceInfo", ex);
        }

        return null;
    }
}