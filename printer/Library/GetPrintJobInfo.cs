using System;
using System.Runtime.InteropServices;
using log4net;

namespace Printer.Library;

internal class GetPrintJobInfo
{
    private const int ERROR_INSUFFICIENT_BUFFER = 122;
    private static readonly ILog log = LogManager.GetLogger(typeof(GetPrintJobInfo));

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool OpenPrinter(string pPrinterName, out IntPtr hPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EnumJobs(IntPtr hPrinter, int FirstJob, int NoJobs, int Level, IntPtr pJob, int cbBuf,
        out int pcbNeeded, out int pcReturned);

    public static int GetPrintJobNumCopies(string szPrinterName, uint JobId)
    {
        IntPtr hPrinter;
        if (OpenPrinter(szPrinterName, out hPrinter, IntPtr.Zero))
        {
            try
            {
                return EnumerateJobs(hPrinter);
            }
            finally
            {
                ClosePrinter(hPrinter);
            }
        }

        var error = Marshal.GetLastWin32Error();
        Console.WriteLine($"Failed to open printer. Error code: {error}");
        return 0;
    }

    private static short EnumerateJobs(IntPtr hPrinter)
    {
        int cbNeeded, cReturned;
        var success = EnumJobs(hPrinter, 0, 1, 2, IntPtr.Zero, 0, out cbNeeded, out cReturned);

        if (!success && Marshal.GetLastWin32Error() == ERROR_INSUFFICIENT_BUFFER)
        {
            var pBuffer = Marshal.AllocHGlobal(cbNeeded);
            try
            {
                success = EnumJobs(hPrinter, 0, 1, 2, pBuffer, cbNeeded, out cbNeeded, out cReturned);

                if (success)
                {
                    var jobInfo = (JOB_INFO_2)Marshal.PtrToStructure(pBuffer, typeof(JOB_INFO_2));
                    log.Info($"JobId: {jobInfo.JobId}");
                    log.Info($"Document: {jobInfo.pDocument}");
                    log.Info($"Status: {jobInfo.pStatus}");
                    log.Info($"TotalPages: {jobInfo.TotalPages}");
                    log.Info($"pDocument: {jobInfo.pDocument}");
                    var devMode = new DEVMODE();
                    // Copy data from unmanaged memory to the managed struct
                    devMode = (DEVMODE)Marshal.PtrToStructure(jobInfo.pDevMode, typeof(DEVMODE));

                    // Now you can access the members of devMode
                    log.Info($"Copies: {devMode.dmCopies}");
                    log.Info($"Orientation: {devMode.dmOrientation}");
                    log.Info($"dmColor: {devMode.dmColor}");
                    log.Info($"dmDuplex: {devMode.dmDuplex}");
                    // Access other members as needed
                    // Extract other job information as needed
                    return devMode.dmCopies;
                }
                else
                {
                    var error = Marshal.GetLastWin32Error();
                    log.Info($"EnumJobs failed. Error code: {error}");
                }
            }
            finally
            {
                Marshal.FreeHGlobal(pBuffer);
            }
        }
        else
        {
            var error = Marshal.GetLastWin32Error();
            log.Info($"EnumJobs failed. Error code: {error}");
        }

        return 0;
    }

    [StructLayout(LayoutKind.Sequential)]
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

    [StructLayout(LayoutKind.Sequential)]
    public struct SYSTEMTIME
    {
        public ushort wYear;
        public ushort wMonth;
        public ushort wDayOfWeek;
        public ushort wDay;
        public ushort wHour;
        public ushort wMinute;
        public ushort wSecond;
        public ushort wMilliseconds;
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
        public short dmOrientation;
        public short dmPaperSize;
        public short dmPaperLength;
        public short dmPaperWidth;
        public short dmScale;
        public short dmCopies;
        public short dmDefaultSource;

        public short dmPrintQuality;

        // Print color settings
        public short dmColor; // Possible values: DMCOLOR_MONOCHROME (1), DMCOLOR_COLOR (2)

        // Print duplex settings
        public short dmDuplex; // Possible values: DMDUP_SIMPLEX (1), DMDUP_VERTICAL (2), DMDUP_HORIZONTAL (3)
    }
}