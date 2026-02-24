using Autofac;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Message;
using CustomControlLibrary.Service;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterUtility.Http;
using Scaner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PrinterFeeder.ViewModel;

internal class ShootPageViewModel : ViewModelBase
{
    public ObservableCollection<PreviewImageModuleViewModel> PreviewImageModuleViewModels { get; set; } = new ObservableCollection<PreviewImageModuleViewModel>();
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    public ICommand RemoveItemCommand { get; }
    public ICommand PayCommand { get; }
    private static readonly ILog Log = LogManager.GetLogger(typeof(ShootPageViewModel));
    private readonly IDialogService _dialogService;
    private readonly IDialogService _previewImageService;
    public ShootPageViewModel(IDialogService dialogService, IDialogService previewImageService)
    {
        RemoveItemCommand = new AsyncRelayCommand<PreviewImageModuleViewModel>(RemoveItem);
        PayCommand = new AsyncRelayCommand(Pay);
        _dialogService = dialogService;
        _previewImageService = previewImageService;
    }

    private async Task Pay()
    {
        var files = PreviewImageModuleViewModels.Select(x => x.TagPath).ToList();
        if (files.Count <= 0)
        {
            Growl.Warning("打印文件为空");
        }
        var fileName = DrawingImagePath.GetPdfFileName();
        PrinterUtility.Util.PdfUtil.ImagesToPdf(files, fileName);

        var filePage = await UploadFile(fileName);
        if (filePage != null)
        {
            GlobalFilePages.Add(filePage);
            messenger.Send(new MyEventArgs("订单"));
        }
        else
        {
            Growl.Warning("文件上传失败请重试");
        }
    }


    private async Task<FilePage> UploadFile(string filePath)
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadFile";
        var deviceId = Properties.Settings.Default.DeviceId;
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
            Log.Error("UploadFile", ex);
        }

        return null;
    }


    private async Task<string> HandleImage(string filepath)
    {
        var url = "windows/handleImage";
        try
        {
            var postData = new Dictionary<string, string>
                {
                    //{ "handle", "card" },
                { "enhance_mode", "5" },
                { "crop_image", "1" },
                { "round_image", "1" },
                { "correct_direction", "1" },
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
                var downloadPath = Library.DrawingImage.GetFilePath();

                var imgUrl =
                    filePage.handle != null && !string.IsNullOrEmpty(filePage.handle.round)
                        ? filePage.handle.round
                        : filePage.Url;
                //var imgUrl = result.data.First().Url;
                var download = new DownloaderManager();
                var res = await download.DownloadFileAsync(imgUrl, downloadPath);
                if (res)
                {
                    return downloadPath;
                }
                else
                {
                    Growl.Warning("图片处理失败，请重新拍摄");
                }
            }
            else
            {
                Growl.Warning("图片处理失败，请重新拍摄");
            }
        }
        catch (Exception ex)
        {
            Growl.Warning($"图片处理失败，请重新拍摄：{ex.Message}");
            Log.Error("HandleImage", ex);
        }
        return "";
    }

    private async Task RemoveItem(PreviewImageModuleViewModel item)
    {
        if (_dialogService.ShowConfirmation("删除图片"))
        {
            PreviewImageModuleViewModels.Remove(item);
        }
    }

    internal async void AddItem(string filepath)
    {
        if (_previewImageService.ShowConfirmation(filepath))
        {
            var item = new PreviewImageModuleViewModel(filepath);
            PreviewImageModuleViewModels.Add(item);
            var itemPath = await HandleImage(filepath);

            if (!string.IsNullOrEmpty(itemPath))
            {
                item.TagPath = itemPath;
            }
            item.Loading = false;
        }
    }
}
