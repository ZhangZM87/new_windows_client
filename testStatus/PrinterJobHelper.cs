using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace testStatus
{
    public static class PrinterJobHelper
    {
        [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool EnumJobs(IntPtr hPrinter, uint FirstJob, uint NoJobs, uint Level, IntPtr pJob,
            uint cbBuf, out uint pcbNeeded, out uint pcReturned);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        public static List<Tuple<int, string, string>> ListPrinterQueueJob(string printerName)
        {
            var list = new List<Tuple<int, string, string>>();
            IntPtr hPrinter;

            // Open the printer
            if (OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
                try
                {
                    uint needed = 0, returned = 0;

                    // First call to EnumJobs to get the buffer size
                    EnumJobs(hPrinter, 0, 0xFFFFFFFF, 1, IntPtr.Zero, 0, out needed, out returned);

                    var pJobInfo = Marshal.AllocHGlobal((int)needed);

                    // Second call to EnumJobs to get the actual job info
                    if (EnumJobs(hPrinter, 0, 0xFFFFFFFF, 1, pJobInfo, needed, out needed, out returned))
                        for (var i = 0; i < returned; i++)
                        {
                            var pJob = new IntPtr(pJobInfo.ToInt64() + i * Marshal.SizeOf(typeof(JOB_INFO_1)));
                            var jobInfo = (JOB_INFO_1)Marshal.PtrToStructure(pJob, typeof(JOB_INFO_1));

                            list.Add(new Tuple<int, string, string>((int)jobInfo.JobId, jobInfo.pDocument,
                                jobInfo.pStatus));
                        }

                    Marshal.FreeHGlobal(pJobInfo);
                }
                finally
                {
                    ClosePrinter(hPrinter);
                }
            else
                Console.WriteLine("Failed to open printer.");

            return list;
        }

        // PInvoke declarations
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct JOB_INFO_1
        {
            public uint JobId;
            public string pPrinterName;
            public string pMachineName;
            public string pUserName;
            public string pDocument;
            public string pDatatype;
            public string pStatus;
            public uint Status;
            public uint Priority;
            public uint Position;
            public uint TotalPages;
            public uint PagesPrinted;
            public SYSTEMTIME Submitted;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEMTIME
        {
            public ushort Year;
            public ushort Month;
            public ushort DayOfWeek;
            public ushort Day;
            public ushort Hour;
            public ushort Minute;
            public ushort Second;
            public ushort Milliseconds;
        }
    }
}