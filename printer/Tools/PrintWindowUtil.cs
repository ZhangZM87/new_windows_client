using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using log4net;
using PrinterCore.Utils;

namespace Printer.Tools;

internal class PrintWindowUtil
{
    private const uint WM_CLOSE = 0x0010; // 定义关闭窗口的消息
    private static readonly ILog log = LogManager.GetLogger(typeof(PrintWindowUtil));

    /// <summary>
    ///     枚举所有窗口。
    /// </summary>
    /// <param name="enumProc">枚举窗口过程委托。</param>
    /// <param name="lParam">传递给枚举过程的参数。</param>
    /// <returns>如果成功，则返回 true；否则返回 false。</returns>
    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern int GetWindowTextW(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder lpString,
        int nMaxCount);

    [DllImport("user32.dll")]
    private static extern int GetClassNameW(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder lpString,
        int nMaxCount);


    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("User32.dll", EntryPoint = "FindWindowW")]
    public static extern IntPtr FindWindowW(string className, string windowName);

    [DllImport("User32.dll", EntryPoint = "FindWindow")]
    public static extern IntPtr FindWindow(string className, string windowName);

    /// <summary>
    ///     关闭打印队列窗口
    /// </summary>
    public static void ClosePrintWindow()
    {
        try
        {
            var closed = FindAndClose();
            if (closed) return;
            var processName = "rundll32";
            // 获取指定名称的所有进程
            var processes = Process.GetProcessesByName(processName);
            foreach (var process in processes)
            {
                // 获取窗口句柄
                var windowHandle = process.MainWindowHandle;
                if (windowHandle != IntPtr.Zero)
                {
                    // 发送关闭消息到窗口
                    var result = PostMessage(windowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                    log.Info(result ? $"窗口 {process.MainWindowTitle} 已关闭。" : $"关闭窗口 {process.MainWindowTitle} 失败。");
                }
                else
                {
                    log.Info($"进程 {processName} 没有主窗口。");
                }
            }
        }
        catch (Exception ex)
        {
            log.Error($"关闭打印窗口失败：{ex.Message}");
        }
    }

    /// <summary>
    ///     关闭打印队列窗口
    /// </summary>
    /// <returns></returns>
    private static bool FindAndClose()
    {
        var deviceNames = LocalPrintUtil.LocalPrints();
        var result = false;
        // win11打印队列窗口
        var win11Ptr = FindWindow(null, "打印队列");
        if (win11Ptr != IntPtr.Zero) result = PostMessage(win11Ptr, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        foreach (var intPtr in deviceNames.Select(deviceName => FindWindow(null, deviceName))
                     .Where(intPtr => intPtr != IntPtr.Zero))
            result = PostMessage(intPtr, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        return result;
    }

    /// <summary>
    ///     枚举窗口的回调函数。
    /// </summary>
    /// <param name="hWnd">窗口句柄。</param>
    /// <param name="lParam">参数，此示例中未使用。</param>
    /// <returns>如果继续枚举，则返回 true；否则返回 false。</returns>
    private static bool EnumWindow(IntPtr hWnd, IntPtr lParam)
    {
        var sb = new StringBuilder();
        //get window name
        GetWindowTextW(hWnd, sb, sb.Capacity);
        return true; // 继续枚举
    }

    /// <summary>
    ///     枚举窗口过程委托。
    /// </summary>
    private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);
}