using log4net;
using System;
using System.Printing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace PrinterSmart.Services
{
    internal class PausePrintJobService : IDisposable
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PausePrintJobService));
        [DllImport("winspool.drv", SetLastError = true)]
        static extern bool SetJob(IntPtr hPrinter, int JobId, int Level, IntPtr pJob, int Command);

        const int JOB_CONTROL_PAUSE = 1;

        public void PausePrintJob(string printerName, int jobId)
        {
            try
            {
                var hPrinter = PrinterIntptrs.GetOrOpenPrinter(printerName);
                if (hPrinter == IntPtr.Zero)
                {
                    Log.Error($"无法获取打印机 {printerName} 句柄");
                    return;
                }
                Task.Run(() =>
                {
                    using var localPrintServer = new LocalPrintServer();
                    using var queue = localPrintServer.GetPrintQueue(printerName);
                    queue.Refresh();
                    var printSystemJobInfo = queue.GetJob(jobId);
                    if (!printSystemJobInfo.IsPaused)
                    {
                        printSystemJobInfo.Pause();
                        if (printSystemJobInfo.IsPaused)
                        {
                            Log.Info($"{jobId} 暂停成功");
                        }
                        else
                        {
                            Log.Warn($"暂停失败{printerName} {jobId} ");
                        }
                    }
                });
                if (SetJob(hPrinter, jobId, 0, IntPtr.Zero, JOB_CONTROL_PAUSE))
                {
                    Log.Info($"打印任务 {jobId} 已暂停（Native API）");
                }
                else
                {
                    PrinterIntptrs.TryRemove(printerName);
                    hPrinter = PrinterIntptrs.GetOrOpenPrinter(printerName);
                    if (hPrinter != IntPtr.Zero && SetJob(hPrinter, jobId, 0, IntPtr.Zero, JOB_CONTROL_PAUSE))
                    {
                        Log.Info($"重新打开打印机后，打印任务 {jobId} 已成功暂停");
                    }
                    else
                    {

                        Log.Error($"暂停失败，错误代码: {Marshal.GetLastWin32Error()} jobId {jobId} hPrinter {hPrinter}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"暂停打印任务失败: {ex.Message}");
            }
        }



        public void Dispose()
        {
            PrinterIntptrs.Clear();
        }
    }
}
