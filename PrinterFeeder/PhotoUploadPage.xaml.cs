using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Message;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Constant;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterFeeder.Dialog;
using PrinterFeeder.Library;
using PrinterFeeder.Properties;
using PrinterUtility.Http;
using PrinterUtility.Util;
//using Qiniu.IO;
using DrawingImage = PrinterFeeder.Library.DrawingImage;
using GlobalScanStatus = PrinterFeeder.Library.GlobalScanStatus;

namespace PrinterFeeder;

/// <summary>
///     PhotoUploadWindow.xaml 的交互逻辑
/// </summary>
public partial class PhotoUploadPage : Page
{
    private readonly HandyControl.Controls.Dialog _dialog;
    private readonly ILog log = LogManager.GetLogger(typeof(MainWindow));
    private readonly MediaPlayer mediaPlayer = new();
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    private readonly PhotoUploadPageViewModel viewModel = new();

    //public List<string> fileList = new List<string>();
    public string[] FileList = new string[2];
    private int listIndex;

    //public event EventHandler GoHome;
    private string mergeImage;

    public PhotoUploadPage()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        GlobalVariables.GlobalStringList.Clear();
        DataContext = viewModel;
    }

    public event EventHandler GoOrderIndex;

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        EndAudio();
        DataContext = null;
    }

    private void InitializeCountdownTimer()
    {
        //CountdownTimer.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        CountdownTimer.Instance.ResetTime();
        PopupCountdown.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        _dialog?.Close();
        GlobalScanStatus.IsScaning = -1;
    }

    private void FrondCardClick(object sender, RoutedEventArgs e)
    {
        try
        {
            mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/FrontScan.MP3"));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
            var settingDialog = new PhotoPopup("人像面");

            settingDialog.CloseMedia += Close_Media;
            HandyControl.Controls.Dialog.Show(settingDialog, Tokens.ScanToken);

            settingDialog.ChildWindowCancel += (_, _) =>
            {
                Dispatcher.BeginInvoke(() =>
                {
                    HandyControl.Controls.Dialog.Close(Tokens.ScanToken);

                    EndAudio();
                });
            };
            //settingDialog.EndScaning += (_, _) =>
            //{
            //    this.Dispatcher.BeginInvoke(() =>
            //    {
            //        HandyControl.Controls.Dialog.Close(Tokens.ScanToken);
            //    });
            //};

            settingDialog.EndScaning += End_Scaning;
            listIndex = 0;
        }
        catch (Exception ex)
        {
            log.Error("ContinueScan", ex);
        }
    }

    private void EndPopupTime(object sender, EventArgs e)
    {
        _dialog?.Close();
        GlobalScanStatus.IsScaning = -1;
    }

    private void BackCardClick(object sender, RoutedEventArgs e)
    {
        try
        {
            mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/BackScan.MP3"));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
            var settingDialog = new PhotoPopup("国徽面");
            settingDialog.CloseMedia += Close_Media;
            HandyControl.Controls.Dialog.Show(settingDialog, Tokens.ScanToken);

            //settingDialog.EndScaning += (_, _) =>
            //{
            //    this.Dispatcher.Invoke(() =>
            //    {
            //        HandyControl.Controls.Dialog.Close(Tokens.ScanToken);
            //    });
            //};
            settingDialog.ChildWindowCancel += (_, _) =>
            {
                Dispatcher.Invoke(() =>
                {
                    HandyControl.Controls.Dialog.Close(Tokens.ScanToken);
                    EndAudio();
                });
            };
            settingDialog.EndScaning += End_Scaning;

            listIndex = 1;
        }
        catch (Exception ex)
        {
            log.Error("ContinueScan", ex);
        }
    }

    private void EndAudio()
    {
        mediaPlayer.Stop();
        mediaPlayer.Close();
    }

    private void Cancel_Scan(object sender, EventArgs e)
    {
        _dialog.Close();
        EndAudio();
    }

    private void Close_Media(object sender, EventArgs e)
    {
        EndAudio();
    }

    private async void GoPrint(object sender, EventArgs e)
    {
        if (sender is not Button button) return;

        try
        {
            button.IsEnabled = false;
            if (previewCard.Source == null || string.IsNullOrEmpty(mergeImage))
            {
                Growl.Warning("请上传身份证正反面！");
                return;
            }

            GlobalFilePages.FilePages = new List<FilePage>();
            var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadImage";
            var deviceId = Settings.Default.DeviceId;
            try
            {
                var postData = new Dictionary<string, string>
                {
                    { "device_id", deviceId }
                };
                var result = await CurlClient.UploadAsync<ResultVo<FilePage>>(
                    url,
                    mergeImage,
                    postData
                );
                if (result?.code == 200)
                {
                    var filePage = result.data;
                    GlobalFilePages.FilePages.Add(filePage);
                }
                else
                {
                    Growl.Warning($"文件处理失败");
                }
            }
            catch (Exception ex)
            {
                log.Error("GetDeviceInfo", ex);
                Growl.Warning($"请求订单异常{ex.Message}");
            }

            mediaPlayer.Stop();
            GoOrderIndex?.Invoke(this, new MyEventArgs("订单"));
        }
        finally
        {
            button.IsEnabled = true;
        }
    }

    private void End_Scaning(object sender, EventArgs e)
    {
        var list = GlobalVariables.GlobalStringList;
        if (list.Count <= 0)
            return;
        var filepath = list[0];
        _ = HandleCard(filepath);
    }

    private async Task HandleCard(string filepath)
    {
        mergeImage = filepath;
        if (DataContext is PhotoUploadPageViewModel model)
        {
            var index = listIndex;
            switch (index)
            {
                case 0:
                    model.FrontIsLoading = true;
                    break;
                case 1:
                    model.ReverseIsLoading = true;
                    break;
            }

            var url = "windows/handleImage";
            try
            {
                var postData = new Dictionary<string, string>
                {
                    { "handle", "card" },
                    { "w", "89" },
                    { "h", "56" },
                    { "enhance_mode", "1" },
                    { "crop_image", "1" },
                    { "crop_scene", "1" },
                    { "round_image", "1" },
                    { "round", "1" },
                    { "correct_direction", "0" },
                    { "url", url }
                };

                //var postData = new Dictionary<string, string>
                //{
                //    { "enhance_mode", "5" },
                //    { "crop_image", "1" },
                //    { "round_image", "1" },
                //    { "correct_direction", "1" },
                //};
                var result = await CurlClient.UploadScanImage<
                    ResultVo<HandleFilePage>
                >(url, filepath, postData);
                //var result = await CurlClient.UploadImage<
                //    ResultVo<List<CropEnhanceResultVo>>

                //>(url, filepath, postData);
                if (result?.code == 200
                    //&& result.data.Count > 0
                    )
                {
                    var filePage = result.data;
                    var downloadPath = DrawingImage.GetFilePath();

                    var imgUrl =
                        filePage.handle != null && !string.IsNullOrEmpty(filePage.handle.round)
                            ? filePage.handle.round
                            : filePage.Url;
                    //var imgUrl = result.data.First().Url;
                    var download = new DownloaderManager();
                    var res = await download.DownloadFileAsync(imgUrl, downloadPath);
                    if (res)
                    {
                        var newFile = DrawingImage.GetFilePath();
                        ImageUtil.RotateImage(downloadPath, newFile);
                        // 使用listIndex 保证先加载一张图片
                        FileList[index] = newFile;
                        GlobalVariables.GlobalStringList.Clear();
                        var bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.UriSource = new Uri(newFile, UriKind.Absolute);
                        bitmapImage.EndInit();
                        if (index == 0)
                        {
                            frondCard.Source = bitmapImage;
                            model.FrontIsLoading = false;
                        }
                        else
                        {
                            backCard.Source = bitmapImage;
                            model.ReverseIsLoading = false;
                        }

                        MergeImages(newFile);
                    }
                    else
                    {
                        Growl.Warning("图片处理失败，请重新扫描");
                    }
                }
                else
                {
                    Growl.Warning("图片处理失败，请重新扫描");
                }
            }
            catch (Exception ex)
            {
                Growl.Warning($"图片处理失败，请重新扫描{ex.Message}");
                log.Error("HandleCard", ex);
            }
            finally
            {
                if (index == 0)
                    model.FrontIsLoading = false;
                else
                    model.ReverseIsLoading = false;
            }
        }
    }

    private void MergeImages(string filepath)
    {
        try
        {
            if (FileList.All(file => !string.IsNullOrEmpty(file)))
            {
                filepath = DrawingImage.CreateA4Composition(FileList, 90f, 57f);
                mergeImage = filepath;
            }

            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.UriSource = new Uri(filepath, UriKind.Absolute);
            bitmapImage.EndInit();
            previewCard.Source = bitmapImage;
        }
        catch (Exception ex)
        {
            log.Error("MergeImages", ex);
        }
    }

    private void CloseDialog()
    {
        _dialog?.Close();
    }
}