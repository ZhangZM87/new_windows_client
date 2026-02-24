using System;
using System.Diagnostics;
using System.IO;
using log4net;

namespace Printer.Library;

/// <summary>
/// 获取所有扫描仪驱动
/// </summary>
internal class PrinterTwainStart
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterClientStart));

    public static void InitTask()
    {
        try
        {
            var processes = Process.GetProcessesByName("PrinterTwain");
            if (processes.Length > 0)
                //KillProcess(processes);
                return;
            var process = Process.GetProcessesByName("PrinterTwain.exe");
            if (process.Length > 0)
                //KillProcess(processes);
                return;
            var workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins");
            var commandPath = Path.Combine(workingDirectory, "PrinterTwain.exe");
            var startInfo = new ProcessStartInfo
            {
                FileName = commandPath,
                WorkingDirectory = workingDirectory, // 设置工作目录
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using (var p = new Process())
            {
                p.StartInfo = startInfo;
                // 启动进程
                p.Start();
                // 读取标准输出和标准错误
                var output = p.StandardOutput.ReadToEnd();
                var error = p.StandardError.ReadToEnd();
                // 等待进程退出
                p.WaitForExit();
                // 获取退出代码
                var exitCode = p.ExitCode;
                // 输出结果
                log.Info("Standard Output:{output}");
                log.Info("Standard Error:{error}");
                log.Info("Exit Code: " + exitCode);
            }
            //string workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins");
            //string executablePath = Path.Combine(GetUserDirectory(), "PrinterTwain.bat");
            //string batFileContent = "@echo off\r\n";
            //batFileContent += "cd \"" + workingDirectory + "\"\r\n";
            //batFileContent += "start \"\" \"..\\plugins\\PrinterTwain.exe\"";
            //File.WriteAllText(executablePath, batFileContent);
            //log.Info($"batFileContent:{batFileContent}");
            //ProcessStartInfo startInfo = new ProcessStartInfo
            //{
            //    FileName = executablePath,
            //    WorkingDirectory = workingDirectory, // 设置工作目录
            //    UseShellExecute = false,
            //    CreateNoWindow = true,
            //};
            //Process.Start(startInfo);
        }
        catch (Exception ex)
        {
            log.Error("PrinterTwainStart", ex);
        }
    }

    private static void InitProcessByAdmin(string commandPath, string workingDirectory)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = commandPath,
            WorkingDirectory = workingDirectory, // 设置工作目录
            UseShellExecute = false,
            CreateNoWindow = true
        };
        Process.Start(startInfo);
    }

    private static void KillProcess()
    {
        var processes = Process.GetProcessesByName("PrinterTwain");
        if (processes.Length > 0)
        {
            foreach (var process in processes)
            {
                process.Kill();
                process.WaitForExit();
            }

            return;
        }

        processes = Process.GetProcessesByName("PrinterTwain.exe");
        if (processes.Length > 0)
            foreach (var process in processes)
            {
                process.Kill();
                process.WaitForExit();
            }
    }

    private static string GetUserDirectory()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var userDirectory = Path.Combine(localAppData, @"Printer", @"Script");
        if (!Directory.Exists(userDirectory)) Directory.CreateDirectory(userDirectory);
        return userDirectory;
    }
}