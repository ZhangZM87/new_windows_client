using System;
using System.Runtime.InteropServices;
using System.Text;
using PrinterCore.Model.WinModel;

namespace PrinterCore.Library;

public static class Win32Api
{
    [DllImport("winspool.drv", SetLastError = true)]
    public static extern bool OpenPrinter(string pPrinterName, out IntPtr hPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool GetPrinter(IntPtr hPrinter, int level, IntPtr pPrinter, int cbBuf, out int pcbNeeded);

    [DllImport("winspool.drv", CharSet = CharSet.Ansi, SetLastError = true)]
    public static extern bool UpdatePrinter(
        IntPtr hPrinter,
        IntPtr pPrinter,
        int level,
        IntPtr pDevMode,
        int cbDevMode
    );


    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool SetPrinter(IntPtr hPrinter, int level, IntPtr pPrinter, int cbBuf);


    [DllImport("winspool.drv", SetLastError = true)]
    public static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true)]
    public static extern bool EnumJobs(IntPtr hPrinter, int FirstJob, int NoJobs, int Level, IntPtr pJob, int cbBuf,
        out int pcbNeeded, out int pcReturned);

    [DllImport("winspool.drv", SetLastError = true)]
    public static extern bool GetJob(IntPtr hPrinter, uint JobId, uint Level, IntPtr pJob, uint cbBuf,
        out uint pcbNeeded);

    [DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, EntryPoint = "DocumentPropertiesA",
        ExactSpelling = true, SetLastError = true)]
    public static extern int DocumentProperties(IntPtr hwnd, IntPtr hPrinter,
        [MarshalAs(UnmanagedType.LPStr)] string pDeviceName, IntPtr pDevModeOutput, IntPtr pDevModeInput, int fMode);

    /// <summary>
    ///     获取打印机支持纸张规格
    /// </summary>
    /// <param name="hPrinter"></param>
    /// <param name="szDeviceName"></param>
    /// <param name="szCapabilityName"></param>
    /// <param name="nDefault"></param>
    /// <param name="nValue"></param>
    /// <returns></returns>
    [DllImport("winspool.Drv", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern int DeviceCapabilities(IntPtr hPrinter, string szDeviceName, string szCapabilityName,
        int nDefault, out int nValue);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SystemTimeToFileTime(ref SYSTEMTIME lpSystemTime, out long lpFileTime);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool FileTimeToLocalFileTime(ref long lpFileTime, out long lpLocalFileTime);



    [DllImport("User32.dll", EntryPoint = "FindWindow")]
    public static extern IntPtr FindWindow(string className, string windowName);

    // 定义一个委托，用于枚举窗口
    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    // 导入 EnumWindows 函数
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern int GetWindowTextLength(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);


    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);


    // 引入 Win32 API
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

}