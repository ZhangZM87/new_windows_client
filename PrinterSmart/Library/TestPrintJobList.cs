using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using log4net;
using Microsoft.Win32.SafeHandles;

namespace PrinterSmart.Library;

internal class TestPrintJobList
{
    private static readonly ILog log = LogManager.GetLogger(typeof(GetPrintJobInfo));

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool OpenPrinter(string pPrinterName, out IntPtr hPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool EnumJobs(IntPtr hPrinter, int FirstJob, int NoJobs, int Level, IntPtr pJob, int cbBuf,
        ref int pcbNeeded, ref int pcReturned);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool SetJob(IntPtr hPrinter, int JobId, int Level, IntPtr pJob, int Command);

    [DllImport("winspool.drv", SetLastError = true)]
    public static extern bool GetJob(IntPtr hPrinter, uint JobId, uint Level, IntPtr pJob, uint cbBuf,
        out uint pcbNeeded);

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

    public static void GetPrintJob(string printerName, uint jobId)
    {
        IntPtr hPrinter;
        // 打开打印机  
        var success = OpenPrinter(printerName, out hPrinter, IntPtr.Zero);
        if (!success)
        {
            var error = Marshal.GetLastWin32Error();
            throw new Win32Exception(error);
        }

        try
        {
            var jobInfo = GetJobInfo2(hPrinter, jobId);
            // 使用jobInfo结构中的信息  
            log.Info("Job ID: " + jobInfo.JobId);
            log.Info("Document: " + jobInfo.pDocument);
            // ... 访问其他字段 ...  
        }
        catch (Win32Exception ex)
        {
            // 处理错误  
            log.Info("Error getting job info: " + ex.Message);
        }
    }

    // 调用GetJob函数并返回JOB_INFO_2结构  
    public static JOB_INFO_2 GetJobInfo2(IntPtr printerHandle, uint jobId)
    {
        uint cbBuf = 1024 * 1024 * 2; // (uint)Marshal.SizeOf(typeof(JOB_INFO_2));
        var pJobInfo = Marshal.AllocHGlobal((int)cbBuf);
        try
        {
            uint pcbNeeded;
            var success = GetJob(printerHandle, jobId, 2, pJobInfo, cbBuf, out pcbNeeded);
            if (!success) throw new Win32Exception(Marshal.GetLastWin32Error());
            // 转换内存指针到JOB_INFO_2结构体  
            var jobInfo = (JOB_INFO_2)Marshal.PtrToStructure(pJobInfo, typeof(JOB_INFO_2));
            if (jobInfo.pDevMode != IntPtr.Zero)
            {
                //将IntPtr转换为DEVMODE结构
                var devMode = (DEVMODE)Marshal.PtrToStructure(jobInfo.pDevMode, typeof(DEVMODE));
                //输出设备名称
                log.Info("dmCopies: " + devMode.dmCopies);
            }

            return jobInfo;
        }
        finally
        {
            // 释放内存  
            Marshal.FreeHGlobal(pJobInfo);
        }
    }

    // 定义JOB_INFO_2结构  
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public struct JOB_INFO_2
    {
        public int JobId;
        public string pPrinterName;
        public string pMachineName;
        public string pUserName;
        public string pDocument;
        public string pNotifyName;
        public string pDatatype;
        public string pPrintProcessor;
        public string pParameters;
        public string pDriverName;
        public IntPtr pDevMode;
        public string pStatus;
        public IntPtr pSecurityDescriptor;
        public int Status;
        public int Priority;
        public int Position;
        public int StartTime;
        public int UntilTime;
        public int TotalPages;
        public int Size;
        public SYSTEMTIME Submitted;
        public int Time;
        public int PagesPrinted;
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

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmDeviceName;

        public short dmSpecVersion;
        public short dmDriverVersion;
        public short dmSize;
        public short dmDriverExtra;

        public int dmFields;

        // ... 其他字段可以根据需要添加  
        public short dmOrientation;
        public short dmPaperSize;
        public short dmPaperLength;
        public short dmPaperWidth;
        public short dmScale;
        public short dmCopies;
        public short dmDefaultSource;

        public short dmPrintQuality;
        // ... 可以继续添加其他字段  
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

// 安全的打印机句柄包装类  
public class SafePrinterHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    public SafePrinterHandle() : base(true)
    {
    }

    protected override bool ReleaseHandle()
    {
        return ClosePrinter(handle);
    }

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern bool ClosePrinter(IntPtr hPrinter);
}