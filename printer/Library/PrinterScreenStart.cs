using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using log4net;
using Printer.Properties;

namespace Printer.Library;

internal class PrinterScreenStart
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
            KillProcess();
            var workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins");
            var executablePath = Path.Combine(workingDirectory, "PrinterScreen.exe");
            var api = Settings.Default.API_URL;
            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                WorkingDirectory = workingDirectory, // 设置工作目录
                UseShellExecute = true,
                CreateNoWindow = true
                //Verb = "runas",
            };
            // 使用 Process.Start 启动可执行文件
            Process.Start(startInfo);

        }
        catch (Exception ex)
        {
            log.Error("PrinterScreen", ex);
        }
    }

    public static void KillProcess()
    {
        try
        {
            var processes = Process.GetProcessesByName("PrinterScreen");
            if (processes.Length > 0)
                foreach (var process in processes)
                {
                    process.Kill();
                    process.WaitForExit();
                }
        }
        catch (Exception ex)
        {
            log.Error("KillProcess PrinterScreen", ex);
        }
    }
}