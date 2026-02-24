using System;
using System.Runtime.InteropServices;

namespace testStatus
{
    public class PrinterStatusChecker
    {
        [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, ref PRINTER_DEFAULTS pDefault);

        [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool GetPrinter(IntPtr hPrinter, uint level, IntPtr pPrinter, uint cbBuf,
            ref uint pcbNeeded);

        [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        public static bool IsPrinterOffline(string printerName)
        {
            var hPrinter = IntPtr.Zero;
            var defaults = new PRINTER_DEFAULTS();
            defaults.pDatatype = IntPtr.Zero;
            defaults.pDevMode = IntPtr.Zero;
            defaults.DesiredAccess = 0;

            if (!OpenPrinter(printerName, out hPrinter, ref defaults))
            {
                Console.WriteLine("Failed to open printer.");
                return false;
            }

            uint needed = 0;
            GetPrinter(hPrinter, 2, IntPtr.Zero, 0, ref needed);

            var pAddr = Marshal.AllocHGlobal((int)needed);

            if (!GetPrinter(hPrinter, 2, pAddr, needed, ref needed))
            {
                Console.WriteLine("Failed to get printer info.");
                Marshal.FreeHGlobal(pAddr);
                ClosePrinter(hPrinter);
                return false;
            }

            var pinfo = (PRINTER_INFO_2)Marshal.PtrToStructure(pAddr, typeof(PRINTER_INFO_2));
            Marshal.FreeHGlobal(pAddr);
            ClosePrinter(hPrinter);

            // Check if the printer is offline
            return (pinfo.Status & 0x00000080) != 0; // PRINTER_STATUS_OFFLINE
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct PRINTER_DEFAULTS
        {
            public IntPtr pDatatype;
            public IntPtr pDevMode;
            public int DesiredAccess;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct PRINTER_INFO_2
        {
            [MarshalAs(UnmanagedType.LPTStr)] public string pServerName;
            [MarshalAs(UnmanagedType.LPTStr)] public string pPrinterName;
            [MarshalAs(UnmanagedType.LPTStr)] public string pShareName;
            [MarshalAs(UnmanagedType.LPTStr)] public string pPortName;
            [MarshalAs(UnmanagedType.LPTStr)] public string pDriverName;
            [MarshalAs(UnmanagedType.LPTStr)] public string pComment;
            [MarshalAs(UnmanagedType.LPTStr)] public string pLocation;
            public IntPtr pDevMode;
            [MarshalAs(UnmanagedType.LPTStr)] public string pSepFile;
            [MarshalAs(UnmanagedType.LPTStr)] public string pPrintProcessor;
            [MarshalAs(UnmanagedType.LPTStr)] public string pDatatype;
            [MarshalAs(UnmanagedType.LPTStr)] public string pParameters;
            public IntPtr pSecurityDescriptor;
            public uint Attributes;
            public uint Priority;
            public uint DefaultPriority;
            public uint StartTime;
            public uint UntilTime;
            public uint Status;
            public uint cJobs;
            public uint AveragePPM;
        }
    }
}