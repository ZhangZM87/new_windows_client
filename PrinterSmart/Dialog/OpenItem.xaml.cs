using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using PrinterSmart.Services;

namespace PrinterSmart.Dialog;

/// <summary>
///     DeletePopup.xaml 的交互逻辑
/// </summary>
public partial class OpenItem : IDisposable
{
    private readonly int fileId;

    public OpenItem(int id)
    {
        InitializeComponent();
        fileId = id;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        var printerFile = PrinterFileService.GetPrinterFileById(fileId);
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
        if (!string.IsNullOrEmpty(printerFile.LocalPath) && File.Exists(printerFile.LocalPath))
        {
            //Process.Start(printerFile.LocalPath);
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo(printerFile.LocalPath);
            process.Start();
        }

        Dispose();
    }
}