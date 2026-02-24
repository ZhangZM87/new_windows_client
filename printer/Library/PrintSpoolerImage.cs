using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace Printer.Library;

internal class PrintSpoolerImage
{
    // 定义 OpenPrinter 函数
    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool StartDocPrinter(IntPtr hPrinter, int level, ref DOCINFO pDocInfo);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

    public static void StartPrint(string printerName, string filepath)
    {
        try
        {
            // 使用 GDI+ 加载图像
            using (var image = Image.FromFile(filepath))
            {
                // 打印图像
                PrintImage(printerName, image);
            }

            MessageBox.Show("打印任务已提交。");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"打印失败：{ex.Message}");
        }
    }

    private static void PrintImage(string printerName, Image image)
    {
        MessageBox.Show(printerName);
        IntPtr hPrinter;
        if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero)) throw new Win32Exception(Marshal.GetLastWin32Error());
        try
        {
            var di = new DOCINFO();
            di.pDocName = "Image Document";
            di.pDataType = "RAW"; // 使用原始数据类型

            if (!StartDocPrinter(hPrinter, 1, ref di)) throw new Win32Exception(Marshal.GetLastWin32Error());

            if (!StartPagePrinter(hPrinter)) throw new Win32Exception(Marshal.GetLastWin32Error());

            // 将图像转换为字节数组
            byte[] imageData;
            using (var ms = new MemoryStream())
            {
                image.Save(ms, ImageFormat.Bmp);
                imageData = ms.ToArray();
            }

            // 写入打印数据
            var pBytes = Marshal.AllocHGlobal(imageData.Length);
            Marshal.Copy(imageData, 0, pBytes, imageData.Length);

            int dwWritten;
            if (!WritePrinter(hPrinter, pBytes, imageData.Length, out dwWritten))
                throw new Win32Exception(Marshal.GetLastWin32Error());

            if (!EndPagePrinter(hPrinter)) throw new Win32Exception(Marshal.GetLastWin32Error());

            if (!EndDocPrinter(hPrinter)) throw new Win32Exception(Marshal.GetLastWin32Error());
        }
        finally
        {
            ClosePrinter(hPrinter);
        }
    }

    // 声明打印文档信息结构
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct DOCINFO
    {
        [MarshalAs(UnmanagedType.LPWStr)] public string pDocName;
        [MarshalAs(UnmanagedType.LPWStr)] public string pOutputFile;
        [MarshalAs(UnmanagedType.LPWStr)] public string pDataType;
    }
}