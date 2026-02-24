using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using log4net;
using Printer.Properties;

namespace Printer.Library;

internal class PrinterSmartStart
{
    private const int SW_RESTORE = 9;
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterSmartStart));

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    public static void InitTask()
    {
        try
        {
            var processes = Process.GetProcessesByName("PrinterSmart");
            if (processes.Length > 0)
            {
                foreach (var process in processes)
                {
                    // 如果找到匹配的进程，尝试将其激活
                    var mainWindowHandle = process.MainWindowHandle;
                    if (mainWindowHandle != IntPtr.Zero)
                    {
                        // 尝试将窗口还原和激活
                        ShowWindow(mainWindowHandle, SW_RESTORE);
                        SetForegroundWindow(mainWindowHandle);
                        return;
                    }
                }

                return;
            }

            var workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins/smart");
            var executablePath = Path.Combine(workingDirectory, "PrinterSmart.exe");
            var api = Settings.Default.API_URL;
            var sn = Settings.Default.DeviceSn;
            // 使用 ProcessStartInfo 配置启动过程
            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                WorkingDirectory = workingDirectory, // 设置工作目录
                Arguments = $"{sn} {api}", // 传递参数
                UseShellExecute = true,
                CreateNoWindow = true
                //Verb = "runas",
            };
            // 使用 Process.Start 启动可执行文件
            Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            log.Error("PrinterSmartJob", ex);
        }
    }

    public static void KillProcess()
    {
        try
        {
            var processes = Process.GetProcessesByName("PrinterSmart");
            if (processes.Length > 0)
                foreach (var process in processes)
                {
                    process.Kill();
                    process.WaitForExit();
                }
        }
        catch (Exception ex)
        {
            log.Error("KillProcess", ex);
        }
    }
}