using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using log4net;
using PrinterSmart.Models;

namespace PrinterSmart.Library;

internal class GetPrintJobList
{
    private static readonly ILog log = LogManager.GetLogger(typeof(GetPrintJobList));

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern IntPtr OpenPrinter(string pPrinterName, ref IntPtr phPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern IntPtr OpenPrinter2(string pPrinterName, ref IntPtr phPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool EnumJobs(IntPtr hPrinter, int FirstJob, int NoJobs, int Level, IntPtr pJob, int cbBuf,
        ref int pcbNeeded, ref int pcReturned);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool SetJob(IntPtr hPrinter, int JobId, int Level, IntPtr pJob, int Command);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SystemTimeToFileTime(ref SYSTEMTIME lpSystemTime, out long lpFileTime);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool FileTimeToLocalFileTime(ref long lpFileTime, out long lpLocalFileTime);

    public static DateTime ConvertUtcSystemTimeToLocalTime(SYSTEMTIME utcSystemTime)
    {
        if (SystemTimeToFileTime(ref utcSystemTime, out var utcFileTime))
            if (FileTimeToLocalFileTime(ref utcFileTime, out var localFileTime))
                return DateTime.FromFileTimeUtc(localFileTime);
        return new DateTime();
    }

    public static void GetPrintJob(string printerName)
    {
        var hPrinter = IntPtr.Zero;
        if (OpenPrinter(printerName, ref hPrinter, IntPtr.Zero) != IntPtr.Zero)
            try
            {
                var pcbNeeded = 0;
                var pcReturned = 0;
                EnumJobs(hPrinter, 0, -1, 1, IntPtr.Zero, 0, ref pcbNeeded, ref pcReturned);
                //log.Info($"pcbNeeded:{pcbNeeded}");
                if (pcbNeeded > 0)
                {
                    var pBuffer = Marshal.AllocHGlobal(pcbNeeded);
                    if (EnumJobs(hPrinter, 0, -1, 1, pBuffer, pcbNeeded, ref pcbNeeded, ref pcReturned))
                    {
                        var jobs = new JOB_INFO_1[pcReturned];
                        var pCurrent = pBuffer;
                        for (var i = 0; i < pcReturned; i++)
                        {
                            jobs[i] = (JOB_INFO_1)Marshal.PtrToStructure(pCurrent, typeof(JOB_INFO_1));
                            pCurrent += Marshal.SizeOf(typeof(JOB_INFO_1));
                            var localTime = ConvertUtcSystemTimeToLocalTime(jobs[i].Submitted);
                            var name = jobs[i].pDocument;
                            var submitted = localTime.ToString("yyyy-MM-dd HH:mm:ss");

                            var stopwatch = new Stopwatch();
                            stopwatch.Start(); //  开始监视代码运行时间
                            var notExist = WaitQueue.Insert(name, submitted) > 0;
                            stopwatch.Stop(); //  停止监视
                            var timespan = stopwatch.Elapsed; //  获取当前实例测量得出的总时间
                            var milliseconds = timespan.TotalMilliseconds;
                            Console.WriteLine(
                                $"打开窗口代码执行时间：{milliseconds}(毫秒),jobs[i].JobId{jobs[i].JobId},jobs[i].Status:{jobs[i].Status},notExist{notExist}");
                            if (jobs[i].Status != 1 && notExist)
                            {
                                log.Info(
                                    $"hPrinter:{hPrinter},jobs[i].jobId:{jobs[i].JobId},0,IntPtr.Zero{IntPtr.Zero},1");
                                if (SetJob(hPrinter, jobs[i].JobId, 0, IntPtr.Zero, 1)) // 3 表示暂停任务
                                {
                                    log.Info($"Print job {jobs[i].JobId} paused successfully.");
                                    log.Info(
                                        $"Job ID: {jobs[i].JobId}, Document: {jobs[i].pDocument}, Status: {jobs[i].pStatus},{jobs[i].Status}");
                                }
                                else
                                {
                                    var errorCode = Marshal.GetLastWin32Error();
                                    log.Error($"Failed to pause print job {jobs[i].JobId}. Error code: {errorCode}");
                                }
                            }
                            //log.Info($"Job ID: {jobs[i].JobId}, Document: {jobs[i].pDocument}, Status: {jobs[i].pStatus},{jobs[i].Status}");
                        }
                    }

                    Marshal.FreeHGlobal(pBuffer);
                }
            }
            catch (Exception ex)
            {
                log.Error("GetPrintJob", ex);
            }
            finally
            {
                ClosePrinter(hPrinter);
            }
        else
            log.Info("Failed to open printer");
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct JOB_INFO_1
    {
        public int JobId;
        public string pPrinterName;
        public string pMachineName;
        public string pUserName;
        public string pDocument;
        public string pDatatype;
        public string pStatus;
        public int Status;
        public int Priority;
        public int Position;
        public int TotalPages;
        public int PagesPrinted;
        public SYSTEMTIME Submitted;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct SYSTEMTIME
    {
        public short wYear;
        public short wMonth;
        public short wDayOfWeek;
        public short wDay;
        public short wHour;
        public short wMinute;
        public short wSecond;
        public short wMilliseconds;
    }
}