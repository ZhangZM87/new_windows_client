using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace testStatus
{
    internal class PrinterWinManager
    {
        // 引入Windows API函数
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        public static void test()
        {
            while (true)
            {
                // 获取当前前台窗口的句柄
                var hWnd = GetForegroundWindow();

                if (hWnd != IntPtr.Zero)
                {
                    // 获取窗口标题长度
                    var length = GetWindowTextLength(hWnd);
                    var sb = new StringBuilder(length + 1);

                    // 获取窗口标题
                    GetWindowText(hWnd, sb, sb.Capacity);
                    var windowTitle = sb.ToString();

                    // 获取窗口所属的进程ID
                    GetWindowThreadProcessId(hWnd, out var processId);

                    // 根据进程ID获取进程信息
                    var process = Process.GetProcessById((int)processId);

                    Console.WriteLine($"当前前台窗口句柄: {hWnd}");
                    Console.WriteLine($"当前前台窗口标题: {windowTitle}");
                    Console.WriteLine($"窗口所属进程ID: {processId}");
                    Console.WriteLine($"窗口所属进程名称: {process.ProcessName}");
                }
                else
                {
                    Console.WriteLine("无法获取当前前台窗口句柄。");
                }

                Thread.Sleep(1000);
            }
        }
    }
}