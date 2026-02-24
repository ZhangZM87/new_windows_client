using System;
using System.Runtime.InteropServices;
using System.Text;
using log4net;

namespace PrinterFeeder.Library;

internal class WindowManage
{
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_SHOWWINDOW = 0x0040;
    private const uint WM_CLOSE = 0x0010;
    private const uint BM_CLICK = 0x00F5;
    private static readonly ILog log = LogManager.GetLogger(typeof(WindowManage));

    // 定义 SetWindowPos 参数
    private static readonly IntPtr HWND_TOPMOST = new(-1);

    // 导入 EnumWindows 函数
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    // 导入 GetWindowText 函数
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    // 导入 GetWindowTextLength 函数
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern int GetWindowTextLength(IntPtr hWnd);

    // 导入 SendMessage 函数
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    // 导入 FindWindowEx 函数
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern IntPtr FindWindowEx(IntPtr hWndParent, IntPtr hWndChildAfter, string lpszClass,
        string lpszWindow);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy,
        uint uFlags);

    public static bool exist(string targetWindowName)
    {
        var found = false;
        try
        {
            EnumWindows((hWnd, lParam) =>
            {
                var length = GetWindowTextLength(hWnd);
                if (length > 0)
                {
                    var sb = new StringBuilder(length + 1);
                    GetWindowText(hWnd, sb, sb.Capacity);
                    var windowTitle = sb.ToString();
                    if (windowTitle.Contains(targetWindowName))
                    {
                        found = true;
                        //SetWindowPos(hWnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOSIZE | SWP_NOMOVE | SWP_SHOWWINDOW);
                        return false;
                    }
                }

                return true;
            }, IntPtr.Zero);
        }
        catch (Exception ex)
        {
            log.Error("exist", ex);
        }

        return found;
    }

    public static void Close(string targetWindowName)
    {
        try
        {
            // 调用 EnumWindows 并传入回调函数
            EnumWindows((hWnd, lParam) =>
            {
                var length = GetWindowTextLength(hWnd);
                if (length > 0)
                {
                    var sb = new StringBuilder(length + 1);
                    GetWindowText(hWnd, sb, sb.Capacity);
                    var windowTitle = sb.ToString();
                    if (windowTitle.Contains(targetWindowName))
                    {
                        log.Info($" 找到窗口: {windowTitle}，正在关闭...");
                        PostMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                        var hButton = FindWindowEx(hWnd, IntPtr.Zero, null, "确定");
                        if (hButton != IntPtr.Zero)
                        {
                            PostMessage(hButton, BM_CLICK, IntPtr.Zero, IntPtr.Zero);
                            return false; // 成功关闭窗口
                        }
                    }
                }

                return true; // 继续枚举下一个窗口
            }, IntPtr.Zero);
        }
        catch (Exception ex)
        {
            log.Error("Close", ex);
        }
    }

    // 定义 EnumWindows 回调函数委托
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
}