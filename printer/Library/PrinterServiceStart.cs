using log4net;
using System;
using System.Diagnostics;
using System.IO;


namespace Printer.Library;

internal class PrinterServiceStart
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterServiceStart));

    public static void InitTask()
    {
        try
        {

            // 检查是否有名为 "PrinterService" 的进程在运行
            var processes = Process.GetProcessesByName("PrinterService");
            if (processes.Length > 0)
            {
                return;
            }

            // 配置路径和工作目录
            var workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Service");
            var commandPath = Path.Combine(workingDirectory, "PrinterService.exe");

            // 以管理员权限启动进程
            InitProcessByAdmin(commandPath, workingDirectory);
            Log.Info("PrinterService started successfully");
            //InitConfig();
        }
        catch (Exception ex)
        {
            Log.Error("PrinterServiceJob", ex);
        }
    }

    private static void InitProcessByAdmin(string commandPath, string workingDirectory)
    {
        using var proc = new Process();
        proc.StartInfo.FileName = commandPath;
        proc.StartInfo.WorkingDirectory = workingDirectory;
        proc.StartInfo.CreateNoWindow = true;
        proc.StartInfo.UseShellExecute = false; // 不需要标准输出和错误
                                                // 不需要重定向
                                                // proc.StartInfo.RedirectStandardOutput = true;
                                                // proc.StartInfo.RedirectStandardError = true;

        // 启动进程
        proc.Start();
    }
}