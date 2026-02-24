using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Handlers;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using PrinterCommon.Models.Vo;
using PrinterSmart.Enum;
using PrinterSmart.Message;
using PrinterSmart.Models;
using PrinterSmart.Properties;
using PrinterSmart.Services;
using PrinterUtility.Util;

namespace PrinterSmart;

/// <summary>
///     PrinterFileControl.xaml 的交互逻辑
/// </summary>
public partial class PrinterFileControl : UserControl
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterFileControl));
    private static double _progressVal;

    public static readonly DependencyProperty IdProperty =
        DependencyProperty.Register(nameof(Id), typeof(int), typeof(PrinterFileControl), new PropertyMetadata(0));

    private readonly IMessenger message = App.Container?.Resolve<IMessenger>();

    public PrinterFileControl()
    {
        InitializeComponent();
        _ = Task.Run(StartDownload);
    }

    public int Id
    {
        get => (int)GetValue(IdProperty);
        set => SetValue(IdProperty, value);
    }

    public async void StartDownload()
    {
        var isDownload = true;
        var i = 0;
        _progressVal = 0;
        while (isDownload && i < 3)
        {
            // 在后台线程中获取 TextBlock 的值
            var fileId = string.Empty;
            PageFileId.Dispatcher.Invoke(() => fileId = PageFileId.Text);
            if (int.Parse(fileId) <= 0) continue;
            isDownload = false;
            var printerFile = PrinterFileService.GetPrinterFileById(int.Parse(fileId));
            if (string.IsNullOrEmpty(printerFile.LocalPath) || !File.Exists(printerFile.LocalPath))
            {
                var res = await DownloadFile(printerFile);
                if (res) continue;
                i++;
                isDownload = true;
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    ProgressBar.Value = 100;
                    PercentageText.Text = "100%";
                    message?.Send(new FileDownLoadStatusMessage(Id, FileReceivingStatus.ReceivingDownLoadSuccess));
                });
            }
        }
    }

    private async Task<bool> DownloadFile(PrinterFile printerFile)
    {
        try
        {
            var ext = Path.GetExtension(printerFile.FileUrl);
            var filepath = PrinterFileService.GetFilePath(printerFile.FileName, ext);
            //bool downloadResult = await CurlClient.DownloadFile(printerFile.FileUrl, filepath, progressHandler);
            if (File.Exists(filepath)) return false;

          
            var downloader = new FileDownloader();
            downloader.DownloadProgressEvent += OnProgress;
            downloader.DownFileSpeedEvent += Downloader_SpeedEvent;
            downloader.DownLoadCompleteEvent += Downloader_OnCompletes;
            try
            {
                // 文件分片下载
                await downloader.DownloadFileAsync(printerFile.FileUrl, filepath);
                printerFile.LocalPath = filepath;

                _ = Task.Run(async () =>
                {
                    var res = PrinterFileService.UpdatePrinterFile(printerFile);
                    if (res > 0) await UpdaterFilesAsync(printerFile.Id);
                });
                return true;
            }
            catch (Exception e)
            {
                if (File.Exists(filepath)) File.Delete(filepath);
                // 单线程下载方法，
                var downloadResult = await CurlClient.DownloadFile(printerFile.FileUrl, filepath, UpdateProgressBar);
                if (downloadResult)
                {
                    printerFile.LocalPath = filepath;
                    _ = Task.Run(async () =>
                    {
                        var res = PrinterFileService.UpdatePrinterFile(printerFile);
                        if (res > 0) await UpdaterFilesAsync(printerFile.Id);
                    });
                    return true;
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error("DownloadFile", ex);
        }

        return false;
    }

    private void Downloader_OnCompletes(string arg1,string arg2)
    {
        Dispatcher.InvokeAsync(() =>
        {
            message?.Send(new FileDownLoadStatusMessage(Id, FileReceivingStatus.ReceivingDownLoadSuccess));
            SpeedBorder.Visibility = Visibility.Collapsed;
        });
    }

    private void Downloader_SpeedEvent(string speed)
    {
        Dispatcher.Invoke(() => { Speed.Text = speed; });
    }

    private void OnProgress(int obj)
    {
        Dispatcher.InvokeAsync(() =>
        {
            ProgressBar.Value = obj;
            PercentageText.Text = obj + "%";
        });
    }

    private void UpdateProgressBar(object sender, HttpProgressEventArgs e)
    {
        for (var i = _progressVal; i <= e.ProgressPercentage; i++)
        {
            Dispatcher.Invoke(() =>
            {
                ProgressBar.Value = e.ProgressPercentage;
                PercentageText.Text = e.ProgressPercentage + "%";
            });
            Thread.Sleep(50);
        }

        _progressVal = e.ProgressPercentage;
    }

    public async Task UpdaterFilesAsync(int id)
    {
        var url = "/api/windows/updateWaitPages";
        var postData = new { sn = Settings.Default.DeviceSn, id }; // 替换为实际的POST数据对象
        try
        {
            var fileData = new List<PrinterFile>();
            _ = await CurlClient.PostAsync<ResultVo<List<PrinterFile>>>(url, postData);
        }
        catch (Exception ex)
        {
            Log.Error("GetPrinterFiles", ex);
        }
    }
}