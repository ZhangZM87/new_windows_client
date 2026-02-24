using System;
using System.Diagnostics;
using System.IO;
using log4net;
using Printer.Properties;

namespace Printer.Library;

internal class PrinterUpdateStart
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterUpdateStart));

    public static void InitTask()
    {
        try
        {
            var processes = Process.GetProcessesByName("更新");
            if (processes.Length > 0)
            {
                foreach (var process in processes)
                {
                    // 如果找到匹配的进程，尝试将其激活
                }

                return;
            }

            var workingDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var executablePath = Path.Combine(workingDirectory, "更新.exe");
            var api = Settings.Default.API_URL;
            var sn = Settings.Default.DeviceSn;
            // 使用 ProcessStartInfo 配置启动过程
            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                WorkingDirectory = workingDirectory, // 设置工作目录
                UseShellExecute = false,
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