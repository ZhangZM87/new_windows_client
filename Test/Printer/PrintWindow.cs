using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Test.PrinterTest;

internal class PrintWindow
{
    private const uint WM_CLOSE = 0x0010; // 定义关闭窗口的消息

    /// <summary>
    ///     枚举所有窗口。
    /// </summary>
    /// <param name="enumProc">枚举窗口过程委托。</param>
    /// <param name="lParam">传递给枚举过程的参数。</param>
    /// <returns>如果成功，则返回 true；否则返回 false。</returns>
    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

    [DllImport("User32.dll", EntryPoint = "FindWindowW")]
    public static extern IntPtr FindWindowW(string className, string windowName);

    [DllImport("User32.dll", EntryPoint = "FindWindow")]
    public static extern IntPtr FindWindow(string className, string windowName);


    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern int GetWindowTextW(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder lpString,
        int nMaxCount);

    [DllImport("user32.dll")]
    private static extern int GetClassNameW(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder lpString,
        int nMaxCount);

    public static void ClosePrintWindow()
    {
        try
        {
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
                }
            }

            // 枚举所有窗口
            EnumWindows(EnumWindow, IntPtr.Zero);
        }
        catch (Exception ex)
        {
        }
    }

    public static void FindAndClose()
    {
        var win11Ptr = FindWindowW("Windows.UI.Core.CoreWindow", "ms-resource:AppxManifest_DisplayName");
        var win11Ptr1 = FindWindowW(null, "Brother DCP-T820DW Printer123");
        var hwnd = FindWindow(null, "打印队列");
        if (hwnd != IntPtr.Zero) PostMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);

        if (win11Ptr != IntPtr.Zero) PostMessage(win11Ptr, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
    }

    public static void EnumWindows()
    {
        EnumWindows(EnumWindow, IntPtr.Zero);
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
        var szWindowName = sb.ToString();
        if (szWindowName.Contains("Brother DCP-T820DW Printer123") || szWindowName.Contains("打印队列"))
        {
            //get window class
            GetClassNameW(hWnd, sb, sb.Capacity);
            var szClassName = sb.ToString();
            Debug.WriteLine("Window handle=" + hWnd.ToString().PadRight(20) + " szClassName=" +
                            szClassName.PadRight(20) + " szWindowName=" + szWindowName);
            // 发送关闭消息到窗口
            var result = PostMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        }

        return true; // 继续枚举
    }

    /// <summary>
    ///     枚举窗口过程委托。
    /// </summary>
    private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);
}