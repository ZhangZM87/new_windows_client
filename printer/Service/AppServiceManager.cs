using System.Collections.Generic;
using System.Diagnostics;
using System;
using System.Linq;
using log4net;

namespace Printer.Service
{
    internal class AppServiceManager
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(AppServiceManager));
        public static void StopRunApp()
        {
            var processList = new List<Process>();
            processList.AddRange(Process.GetProcessesByName("PrinterClient"));
            processList.AddRange(Process.GetProcessesByName("PrinterClient.exe"));
            processList.AddRange(Process.GetProcessesByName("PrinterService"));
            processList.AddRange(Process.GetProcessesByName("PrinterService.exe"));
            processList.AddRange(Process.GetProcessesByName("PrinterSmart"));
            processList.AddRange(Process.GetProcessesByName("PrinterSmart.exe"));
            processList.AddRange(Process.GetProcessesByName("PrinterScan"));
            processList.AddRange(Process.GetProcessesByName("PrinterScan.exe"));
            processList.AddRange(Process.GetProcessesByName("PrinterScreen"));
            processList.AddRange(Process.GetProcessesByName("PrinterScreen.exe"));
            processList.AddRange(Process.GetProcessesByName("PrinterTwain"));
            processList.AddRange(Process.GetProcessesByName("PrinterTwain.exe"));
            processList.AddRange(Process.GetProcessesByName("PrinterFeeder"));
            processList.AddRange(Process.GetProcessesByName("PrinterFeeder.exe"));
            processList.AddRange(Process.GetProcessesByName("rundll32"));
            processList.AddRange(Process.GetProcessesByName("aria2c"));


            foreach (var process in processList.Where(process => !process.HasExited))
                try
                {
                    // 终止进程
                    process.Kill();
                    process.WaitForExit();
                    Log.Info($" 终止进程 {process.Id} ==> {process.ProcessName}开始");
                }
                catch (Exception ex)
                {
                    var errMessage = $" 终止进程 {process.Id} ==> {process.ProcessName}失败";
                    // 可能会抛出异常，例如权限不足
                    Log.Error(errMessage);
                }
        }
    }
}
