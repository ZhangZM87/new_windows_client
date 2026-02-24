using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterSmart.Config;
using PrinterSmart.Dialog;
using PrinterSmart.Library;
using PrinterSmart.Models;
using PrinterSmart.Models.Vo;
using PrinterSmart.Properties;
using PrinterSmart.Services;
using PrinterSmart.ViewModel;
using PrinterUtility.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DeviceInfo = PrinterSmart.Models.DeviceInfo;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Window = System.Windows.Window;

namespace PrinterSmart;

/// <summary>
///     MainWindow.xaml 的交互逻辑
/// </summary>
public partial class IndexWindow : Window
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(IndexWindow));


    private readonly IndexWindowViewModel viewModel = new();
    private HandyControl.Controls.Dialog dialog;

    public static string qrCode = string.Empty;
    private bool isError;

    public IndexWindow()
    {
        InitializeComponent();
        InitAsync();
        Activated += MainWindow_Activated;
        Closing += MainWindow_Closing;
        DataContext = viewModel;
    }

    private async void InitAsync()
    {
        GetDownLoadedPrinterFiles();
        await GetDeviceInfo();

        await GetPrinterFilesAsync();
        var delayTime = Properties.Settings.Default.GetFileDelayTime;
        while (true)
            try
            {
                await Task.Delay(delayTime);
                await Task.Run(GetPrinterFilesAsync);
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
    }

    private async Task GetDeviceInfo()
    {
        DeviceInfo deviceInfo;
        var info = Settings.Default.DeviceInfo;
        if (string.IsNullOrEmpty(info))
            deviceInfo = await DeviceInfo.GetDeviceInfo();
        else
            deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(info);
        var deviceInfoDeviceQrcode = deviceInfo.device_qrcode;
        if (!string.IsNullOrEmpty(deviceInfoDeviceQrcode))
        {
            Log.Info($"deviceInfo.device_qrcode:{deviceInfoDeviceQrcode}");
            qrCode = await DownloadQrAsync(deviceInfoDeviceQrcode);
        }

        if (!string.IsNullOrEmpty(deviceInfo.app_name))
        {
            appName.Text = deviceInfo.app_name;
            Title = deviceInfo.app_name;
        }
    }

    private void MainWindow_Closing(object sender, CancelEventArgs e)
    {
        e.Cancel = true;
        Hide();
        WindowManager.OpenQrWindow();
    }

    private void MainWindow_Activated(object sender, EventArgs e)
    {
        //GetDeviceInfo();
        //this.Topmost = true;
    }

    public void GetDownLoadedPrinterFiles()
    {
        try
        {
            var fileData = PrinterFileService.GetAllPrinterFiles();
            //PrintJobListView.Items.Clear();
            foreach (var printerFileVo in fileData.Select(file => AutoMapperConfig.Mapper?.Map<PrinterFileVo>(file)))
                viewModel.AddItem(printerFileVo);
        }
        catch (Exception ex)
        {
            Log.Error("GetPrinterFiles", ex);
        }
    }

    public async Task GetPrinterFilesAsync()
    {
        if (GlobalSurcharge.jobWindow)
        {
            GlobalSurcharge.jobWindow = false;
            Dispatcher.Invoke(WindowManager.OpenSecondWindow);
        }

        var url = "/api/windows/getWaitPages";
        var postData = new { sn = Settings.Default.DeviceSn }; // 替换为实际的POST数据对象
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<List<PrinterFile>>>(url, postData);
            if (result?.data != null)
            {
                var fileData = result.data;

                foreach (var file in fileData.Where(file => PrinterFileService.InsertPrinterFile(file) > 0))
                {
                    var printerFileVo = AutoMapperConfig.Mapper?.Map<PrinterFileVo>(file);

                    Dispatcher.Invoke(() =>
                    {
                        viewModel.AddItem(printerFileVo);
                        WindowManager.OpenIndexWindow();
                    });
                }
            }
        }
        catch (Exception ex)
        {
            if (isError == false)
            {
                isError = true;
                Log.Error("GetPrinterFilesAsync", ex);
            }
        }
    }

    public void OpenDocument_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = button.Tag.ToString();
        var printerFile = PrinterFileService.GetPrinterFileById(int.Parse(id));
        if (string.IsNullOrEmpty(printerFile.LocalPath) || !File.Exists(printerFile.LocalPath)) return;
        var openItem = new OpenItem(int.Parse(id));
        WeakEventManager<OpenItem, EventArgs>
            .AddHandler(openItem, "ChildWindowCancel", CancelDialog);
        dialog = HandyControl.Controls.Dialog.Show(openItem);
    }

    public void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = button.Tag.ToString();
        var printerFile = PrinterFileService.GetPrinterFileById(int.Parse(id));
        if (!string.IsNullOrEmpty(printerFile.LocalPath) && File.Exists(printerFile.LocalPath))
            Process.Start(Path.GetDirectoryName(printerFile.LocalPath) ?? string.Empty);
    }

    public void DeleteDocument_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = button.Tag.ToString();
        var childDialog = new DeletePopup(int.Parse(id));
        WeakEventManager<DeletePopup, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        WeakEventManager<DeletePopup, EventArgs>
            .AddHandler(childDialog, "DeleteFileFail", DeleteFileFail);
        childDialog.DeleteFileSuccess += DeleteFileSuccess;
        dialog = HandyControl.Controls.Dialog.Show(childDialog);
    }

    private void DeleteFileSuccess(object sender, int id)
    {
        viewModel.RemoveItem(id);
        CancelDialog(sender, EventArgs.Empty);
    }


    private void DeleteFileFail(object sender, EventArgs e)
    {
        CancelDialog(sender, e);
        var childDialog = new FailDelete();
        WeakEventManager<FailDelete, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        dialog = HandyControl.Controls.Dialog.Show(childDialog);
    }

    public void Delete_Click(object sender, RoutedEventArgs e)
    {
        var childDialog = new DeleteAllPopup();
        WeakEventManager<DeleteAllPopup, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        WeakEventManager<DeleteAllPopup, EventArgs>
            .AddHandler(childDialog, "DeleteFileFail", DeleteFileFail);
        childDialog.DeleteFileSuccess += DeleteFileSuccess;

        dialog = HandyControl.Controls.Dialog.Show(childDialog);
    }

    public void Close_Click(object sender, RoutedEventArgs e)
    {
        WindowManager.CloseIndexWindow();
    }

    private void CancelDialog(object sender, EventArgs e)
    {
        if (sender is OpenItem openItem) openItem.ChildWindowCancel -= CancelDialog;
        dialog?.Close();
        dialog = null;
        //GetPrinterFiles();
    }

    private void Open_Click(object sender, EventArgs e)
    {
        WindowManager.OpenSecondWindow();
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }

    private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        var scrollViewer = (ScrollViewer)sender;
        var offset = scrollViewer.VerticalOffset - e.Delta;
        // 防止滚动位置超出边界
        if (offset < 0)
            offset = 0;
        else if (offset > scrollViewer.ScrollableHeight) offset = scrollViewer.ScrollableHeight;
        scrollViewer.ScrollToVerticalOffset(offset);
        e.Handled = true;
    }

    public async Task<string> DownloadQrAsync(string imageUrl)
    {
        var filePath = GetFilePath(imageUrl);
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            DownloaderManager downloader = new DownloaderManager();
            if (await downloader.DownloadFileAsync(imageUrl, filePath))
            {
                // 保存原始图片
                if (File.Exists(filePath))
                {
                    qrCode = filePath;
                    var show = ShowQr();
                    if (!show)
                    {
                        Growl.Warning("二维码加载失败！");
                    };
                    return filePath;
                }
                else
                {
                    Growl.Warning("二维码下载失败！");
                }
            }

        }
        catch (Exception ex)
        {
            Log.Error("DownloadQrAsync", ex);
        }
        return "";
    }

    public bool ShowQr()
    {
        try
        {
            Dispatcher.Invoke(() => { deviceQr.ImagePath = qrCode; });
        }
        catch (Exception ex)
        {
            Log.Error($"二维码加载失败 ex{ex}");
            return false;
        }

        return true;
    }

    public static string GetFilePath(string fileUrl)
    {
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory), "Downloads");
        var todayFolder = Path.Combine(rootFolder, "Static");
        if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
        var filename = Path.GetFileName(fileUrl);
        return Path.Combine(todayFolder, filename);
    }
}