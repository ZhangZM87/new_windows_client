using log4net;
using System;
using System.Diagnostics;
using System.IO;

namespace Printer.Library;

internal class PrinterClientStart
{
    private const string Username = "printerUser";
    private const string Password = "Printer123456";
    private const string ServiceName = "PrinterService";
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterClientStart));

    public static void InitTask()
    {
        try
        {
            Log.Info("333333333333");

            // 检查是否已存在 PrinterClient 进程
            var processes = Process.GetProcessesByName("PrinterClient");
            if (processes.Length > 0)
            {
                GlobalSurcharge.IsAutoStart = false;
                return;
            }

            Log.Info("444444444");

            // 配置工作目录和命令路径
            var workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins");
            var commandPath = Path.Combine(workingDirectory, "PrinterClient.exe");

            // 启动进程
            InitProcessByAdmin(commandPath, workingDirectory);
            Log.Info("55555555555");
        }
        catch (Exception ex)
        {
            Log.Error("PrinterClientJob", ex);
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