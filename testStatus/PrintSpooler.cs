using System;
using System.Runtime.InteropServices;

namespace testStatus
{
    internal class PrintSpooler
    {
        // 定义 GetPrinter 函数
        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool GetPrinter(IntPtr hPrinter, uint dwLevel, IntPtr pPrinter, uint cbBuf,
            out uint pcbNeeded);

        // 定义 OpenPrinter 函数
        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

        // 定义 ClosePrinter 函数
        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Auto)]
        public static extern int EnumJobs(IntPtr hPrinter, int FirstJob, int NoJobs, int Level, IntPtr pInfo, int cdBuf,
            out int pcbNeeded, out int pcReturned);

        public static int PrinterStatus(string printerName)
        {
            IntPtr hPrinter;
            var intRet = -1;
            var printerInfo = new PRINTER_INFO_2();
            uint pcbNeeded;
            // 打开打印机
            if (OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                // 获取打印机信息
                var bolRet = GetPrinter(hPrinter, 2, IntPtr.Zero, 0, out pcbNeeded);
                if (pcbNeeded > 0)
                {
                    var pPrinterInfo = Marshal.AllocHGlobal((int)pcbNeeded);
                    if (GetPrinter(hPrinter, 2, pPrinterInfo, pcbNeeded, out pcbNeeded))
                    {
                        printerInfo = (PRINTER_INFO_2)Marshal.PtrToStructure(pPrinterInfo, typeof(PRINTER_INFO_2));
                        intRet = Convert.ToInt32(printerInfo.Status);
                    }

                    Marshal.FreeHGlobal(pPrinterInfo);
                }

                // 关闭打印机
                ClosePrinter(hPrinter);
            }

            return intRet;
        }

        /// <summary>
        ///     检查打印机是否可用(方式1)
        /// </summary>
        /// <param name="intStatusCodeValue"></param>
        /// <returns></returns>
        public static bool CheckIsEnable(string printerName, int intStatusCodeValue)
        {
            var isEnable = false;
            if (GetTaskNumber(printerName) == 0) return true;
            if (intStatusCodeValue == 0x0008000 || intStatusCodeValue == 0x00000400 ||
                intStatusCodeValue == 0x00004000) return true;
            return isEnable;
        }


        /// <summary>
        ///     获取打印机的状态信息(方式1)
        /// </summary>
        /// <returns></returns>
        public static CloudPrinter GetPrinterStatusMessage(int intStatusCodeValue)
        {
            var strRet = string.Empty;
            var coudPrinter = new CloudPrinter();
            switch (intStatusCodeValue)
            {
                case 0:
                    strRet = "准备就绪（Ready）";
                    coudPrinter.PrinterStatus = 1;
                    break;
                case 0x00000200:
                    coudPrinter.PrinterStatus = 1;
                    strRet = "忙(Busy）";
                    break;
                case 0x00400000:
                    coudPrinter.IsDoorOpened = 1;
                    strRet = "被打开（Printer Door Open）";
                    break;
                case 0x00000002:
                    coudPrinter.IsInError = 1;
                    strRet = "错误(Printer Error）";
                    break;
                case 0x0008000:
                    coudPrinter.PrinterStatus = 1;
                    strRet = "初始化(Initializing）";
                    break;
                case 0x00000100:
                    coudPrinter.IsIoActive = 1;
                    strRet = "正在输入,输出（I/O Active）";
                    break;
                case 0x00000020:
                    coudPrinter.IsOutOfPaper = 1;
                    strRet = "手工送纸（Manual Feed）";
                    break;
                case 0x00040000:
                    coudPrinter.IsTonerLow = 1;
                    strRet = "无墨粉（No Toner）";
                    break;
                case 0x00001000:
                    coudPrinter.IsInError = 1;
                    strRet = "不可用（Not Available）";
                    break;
                case 0x00000080:
                    coudPrinter.IsOffline = 1;
                    strRet = "脱机（Off Line）";
                    break;
                case 0x00200000:
                    coudPrinter.IsInError = 1;
                    strRet = "内存溢出（Out of Memory）";
                    break;
                case 0x00000800:
                    coudPrinter.IsOutOfPaper = 1;
                    strRet = "输出口已满（Output Bin Full）";
                    break;
                case 0x00080000:
                    coudPrinter.IsInError = 1;
                    strRet = "当前页无法打印（Page Punt）";
                    break;
                case 0x00000008:
                    coudPrinter.IsPaperJammed = 1;
                    strRet = "塞纸（Paper Jam）";
                    break;
                case 0x00000010:
                    coudPrinter.IsOutOfPaper = 1;
                    strRet = "打印纸用完（Paper Out）";
                    break;
                case 0x00000040:
                    coudPrinter.IsInError = 1;
                    strRet = "纸张问题（Page Problem）";
                    break;
                case 0x00000001:
                    strRet = "暂停（Paused）";
                    break;
                case 0x00000004:
                    strRet = "正在删除（Pending Deletion）";
                    break;
                case 0x00000400:
                    strRet = "正在打印（Printing）";
                    break;
                case 0x00004000:
                    strRet = "正在处理（Processing）";
                    break;
                case 0x00020000:
                    coudPrinter.IsTonerLow = 1;
                    strRet = "墨粉不足（Toner Low）";
                    break;
                case 0x00100000:
                    coudPrinter.IsWarmingUp = 1;
                    strRet = "需要用户干预（User Intervention）";
                    break;
                case 0x20000000:
                    strRet = "等待（Waiting）";
                    break;
                case 0x00010000:
                    strRet = "热机中（Warming Up）";
                    break;
                default:
                    coudPrinter.IsServerUnknown = 1;
                    strRet = "未知状态（Unknown Status）";
                    break;
            }

            coudPrinter.ErrorMsg = strRet;
            return coudPrinter;
        }

        /// <summary>
        ///     获取打印机正在打印的任务数(方式1)
        /// </summary>
        /// <returns></returns>
        public static int GetTaskNumber(string printerName)
        {
            IntPtr handle;
            var FirstJob = 0;
            var NumJobs = 127;
            int pcbNeeded;
            var pcReturned = -1;
            OpenPrinter(printerName, out handle, IntPtr.Zero);
            // get num bytes required, here we assume the maxt job for the printer quest is 128 (0..127)
            EnumJobs(handle, FirstJob, NumJobs, 1, IntPtr.Zero, 0, out pcbNeeded, out pcReturned);

            // allocate unmanaged memory
            var pData = Marshal.AllocHGlobal(pcbNeeded);

            // get structs
            EnumJobs(handle, FirstJob, NumJobs, 1, pData, pcbNeeded, out pcbNeeded, out pcReturned);

            return pcReturned;
        }

        // 定义 PRINT_STATUS 结构体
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