using log4net;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PrinterService.Services
{
    internal class WinPrintJobService
    {
        [DllImport("winspool.drv", SetLastError = true)]
        static extern bool OpenPrinter(string pPrinterName, out IntPtr hPrinter, IntPtr pDefault);

        [DllImport("winspool.drv", SetLastError = true)]
        static extern bool ClosePrinter(IntPtr hPrinter);


        private const int JOB_CONTROL_DELETE = 0x05;


        [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern bool SetJob(IntPtr hPrinter, int JobId, int Level, IntPtr pJob, int Command);

        private static readonly ILog Log = LogManager.GetLogger(typeof(WinPrintJobService));
        internal static bool DeletePrintJobs(string printerName, ICollection<int> jobIds)
        {
            IntPtr hPrinter;
            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                Debug.WriteLine("无法打开打印机，错误码: " + Marshal.GetLastWin32Error());
                Log.Error("无法打开打印机，错误码: " + Marshal.GetLastWin32Error());
                return false;
            }

            foreach (var jobId in jobIds)
            {
                bool result = SetJob(hPrinter, jobId, 0, IntPtr.Zero, JOB_CONTROL_DELETE);
                if (!result)
                {
                    Debug.WriteLine("删除打印任务失败，错误码: " + Marshal.GetLastWin32Error());
                    Log.Error("删除打印任务失败，错误码: " + Marshal.GetLastWin32Error());
                }
            }

            ClosePrinter(hPrinter);
            return true;
        }
    }
}
