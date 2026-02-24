using HandyControl.Controls;
using log4net;
using Microsoft.Win32;
using Printer.Library;
using PrinterUtility.Http;
using System;
using System.Windows;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class QrDialog
{
    private readonly string _imageUrl;
    private static readonly ILog Log = LogManager.GetLogger(typeof(QrDialog));

    public QrDialog(string imageUrl)
    {
        _imageUrl = imageUrl;
        InitializeComponent();
    }

    public event EventHandler ChildWindowCancel;

    private async void Download_Click(object sender, RoutedEventArgs e)
    {
        // 下载图片
        try
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "图像文件|*.jpg;*.jpeg;*.png;*.gif;*.bmp"
            };
            if (saveFileDialog.ShowDialog() != true) return;
            var fileName = saveFileDialog.FileName;
            var downLoader = new DownloaderManager();
            await downLoader.DownloadFileAsync(_imageUrl, fileName);
            Growl.Success(LangHelper.GetLocalizedString("ImageSaved"));
        }
        catch (Exception ex)
        {
            Growl.Warning(LangHelper.GetLocalizedString("ImageSavingFailure"));
            Log.Error("Download_Click", ex);
        }
    }

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void QrDialog_OnLoaded(object sender, RoutedEventArgs e)
    {
        ImageControl.ImagePath =  _imageUrl;
    }
}