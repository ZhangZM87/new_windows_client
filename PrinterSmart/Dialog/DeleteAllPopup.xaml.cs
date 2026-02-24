using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using log4net;
using PrinterCommon.Models.Vo;
using PrinterSmart.Models;
using PrinterSmart.Services;

namespace PrinterSmart.Dialog;

/// <summary>
///     DeletePopup.xaml 的交互逻辑
/// </summary>
public partial class DeleteAllPopup : IDisposable
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(MainWindow));

    public DeleteAllPopup()
    {
        InitializeComponent();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler DeleteFileFail;
    public event EventHandler<int> DeleteFileSuccess;

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        var fileData = PrinterFileService.GetAllPrinterFiles();
        foreach (var file in fileData) DeleteFile(file);
    }

    private void DeleteFile(PrinterFile printerFile)
    {
        if (!string.IsNullOrEmpty(printerFile.LocalPath) && File.Exists(printerFile.LocalPath))
            try
            {
                File.Delete(printerFile.LocalPath);
            }
            catch (Exception)
            {
                DeleteFileFail?.Invoke(this, EventArgs.Empty);
            }

        try
        {
            printerFile.Deleted = 1;
            PrinterFileService.UpdatePrinterFile(printerFile);
            DeletePage(printerFile.Id);
            DeleteFileSuccess?.Invoke(this, printerFile.Id);
        }
        catch (Exception)
        {
            // ignored
        }
    }

    private async void DeletePage(int id)
    {
        var url = "/api/windows/delWaitPages";
        var postData = new { id }; // 替换为实际的POST数据对象
        try
        {
            _ = await CurlClient.PostAsync<ResultVo<List<PrinterFile>>>(url, postData);
        }
        catch (Exception ex)
        {
            Log.Error("DeletePage", ex);
        }
    }
}