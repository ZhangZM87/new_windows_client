using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Constant;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterScan.Dialog;
using PrinterScan.Library;
using PrinterScan.Properties;
using PrinterUtility.Http;
using PrinterUtility.Util;
using DrawingImage = PrinterScan.Library.DrawingImage;
using GlobalScanStatus = PrinterScan.Library.GlobalScanStatus;

namespace PrinterScan;

/// <summary>
///     PhotoUploadWindow.xaml 的交互逻辑
/// </summary>
public partial class PhotoUploadPage : Page
{
    private readonly HandyControl.Controls.Dialog _dialog;
    private readonly ILog log = LogManager.GetLogger(typeof(PhotoUploadPage));
    private readonly MediaPlayer mediaPlayer = new();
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
        DataContext = viewModel;
        GlobalVariables.GlobalStringList.Clear();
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
        GlobalScanStatus.IsScaning = false;
    }

    private void FrondCardClick(object sender, RoutedEventArgs e)
    {
        try
        {
            mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceFrontScan")));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
            var settingDialog = new PhotoPopup(LangHelper.GetLocalizedString("portrait"));
            settingDialog.CloseMedia += Close_Media;
            HandyControl.Controls.Dialog.Show(settingDialog, Tokens.ScanToken);
            settingDialog.ChildWindowCancel += (_, _) =>
            {
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    HandyControl.Controls.Dialog.Close(Tokens.ScanToken);
                    EndAudio();
                });
            };
            //settingDialog.EndScaning += (_, _) =>
            //{
            //    Application.Current.Dispatcher.BeginInvoke(() =>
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
        GlobalScanStatus.IsScaning = false;
    }

    private void BackCardClick(object sender, RoutedEventArgs e)
    {
        try
        {
            mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceBackScan")));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
            var settingDialog = new PhotoPopup(LangHelper.GetLocalizedString("EmblemSide"));
            settingDialog.CloseMedia += Close_Media;
            HandyControl.Controls.Dialog.Show(settingDialog, Tokens.ScanToken);
            settingDialog.ChildWindowCancel += (_, _) =>
            {
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    HandyControl.Controls.Dialog.Close(Tokens.ScanToken);
                    EndAudio();
                });
            };
            //settingDialog.EndScaning += (_, _) =>
            //{
            //    Application.Current.Dispatcher.BeginInvoke(() =>
            //    {
            //        HandyControl.Controls.Dialog.Close(Tokens.ScanToken);
            //    });
            //};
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
        mediaPlayer?.Stop();
        mediaPlayer?.Close();
    }

    private void Close_Media(object sender, EventArgs e)
    {
        EndAudio();
    }

    private async void GoPrint(object sender, EventArgs e)
    {
        if (sender is not Button button)
            return;
        try
        {
            button.IsEnabled = false;
            if (previewCard.Source == null || string.IsNullOrEmpty(mergeImage))
            {
                Growl.Warning(LangHelper.GetLocalizedString("UploadIDCard"));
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
                if (result.code == 200)
                {
                    var filePage = result.data;
                    GlobalFilePages.FilePages.Add(filePage);
                }
            }
            catch (Exception ex)
            {
                //Growl.Warning("");
                log.Error("GetDeviceInfo", ex);
            }

            mediaPlayer?.Stop();
            GoOrderIndex?.Invoke(this, new MyEventArgs(LangHelper.GetLocalizedString("order")));
        }
        finally
        {
            button.IsEnabled = true;
        }
    }

    private void End_Scaning(object sender, EventArgs e)
    {
        var list = GlobalVariables.GlobalStringList;
        if (list.Count <= 0) return;
        var filepath = list[0];
        _ = HandleCard(filepath);
    }

    private async Task HandleCard(string filepath)
    {
        mergeImage = filepath;
        log.Info($"扫描文件{filepath}");
        Debug.WriteLine($"扫描文件{filepath}");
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
                var result = await CurlClient.UploadScanImage<
                    ResultVo<HandleFilePage>
                        >(url, filepath, postData);
                if (result?.code == 200)
                {
                    var filePage = result.data;
                    var downloadPath = DrawingImage.GetFilePath();
                    var imgUrl =
                        filePage.handle != null && !string.IsNullOrEmpty(filePage.handle.round)
                            ? filePage.handle.round
                            : filePage.Url;
                    var downloader = new DownloaderManager();
                    var res = await downloader.DownloadFileAsync(imgUrl, downloadPath);
                    if (res)
                    {
                        var newFile = DrawingImage.GetFilePath();
                        ImageUtil.RotateImage(downloadPath, newFile);
                        log.Info($"扫描王文件 uri{url} 文件{downloadPath}");
                        Debug.WriteLine($"扫描王文件 uri{url} 文件{downloadPath}");
                        log.Info($"反转文件{newFile}");
                        Debug.WriteLine($"反转文件{newFile}");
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
                        Growl.Warning(LangHelper.GetLocalizedString("ImageDownloadFailed"));
                    }
                }
                else
                {
                    Growl.Warning(LangHelper.GetLocalizedString("ImageProcessingFailed"));
                }
            }
            catch (Exception ex)
            {
                Growl.Warning($"{LangHelper.GetLocalizedString("ImageProcessingFailed")}{ex.Message}");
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
            log.Info($"准备合并文件{filepath}");
            Debug.WriteLine($"准备合并文件{filepath}");
            if (FileList.All(file => !string.IsNullOrEmpty(file)))
            {
                filepath = DrawingImage.CreateA4Composition(FileList, 90f, 57f);
                log.Info($"合并文件{filepath}");
                Debug.WriteLine($"合并文件{filepath}");
                mergeImage = filepath;
            }

            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.UriSource = new Uri(filepath, UriKind.Absolute);
            bitmapImage.EndInit();
            previewCard.Source = bitmapImage;
            bitmapImage = null;
        }
        catch (Exception ex)
        {
            log.Error("MergeImages", ex);
        }
    }
}