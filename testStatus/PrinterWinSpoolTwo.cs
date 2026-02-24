using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using static testStatus.PrinterWinSpool;

namespace testStatus
{
    internal class PrinterWinSpoolTwo
    {
        public const int PRINTER_CHANGE_ADD_JOB = 0x00000100; // 监视打印作业添加事件
        public const int JOB_NOTIFY_FIELD_JOB_ID = 0x0A; // 作业标识符
        public const int JOB_NOTIFY_FIELD_PRINTER_NAME = 0x01; //监视打印作业的打印机名称变化
        public const int WAIT_OBJECT_0 = 0x00000000;
        public const uint INFINITE = 0xFFFFFFFF;

        public const int PRINTER_CHANGE_JOB = 0x00000200; // 监视打印作业变化
        public const int PRINTER_NOTIFY_OPTIONS_REFRESH = 1;
        public const int PRINTER_NOTIFY_TYPE = 0;
        public const int JOB_NOTIFY_TYPE = 1;
        public const int PRINTER_NOTIFY_FIELD_PRINTER_NAME = 0;
        public const int PRINTER_NOTIFY_FIELD_SHARE_NAME = 1;
        public const int JOB_NOTIFY_FIELD_SUBMITTED = 16;
        public const int JOB_NOTIFY_FIELD_MACHINE_NAME = 17;
        public const int JOB_NOTIFY_FIELD_USER_NAME = 18;
        public const int JOB_NOTIFY_FIELD_DOCUMENT = 1;

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr FindFirstPrinterChangeNotification(
            IntPtr hPrinter,
            int fdwFlags,
            int fdwOptions,
            IntPtr pPrinterNotifyOptions);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool FindNextPrinterChangeNotification(
            IntPtr hChange,
            out int pdwChange,
            IntPtr lpPrinterNotifyOptions,
            out IntPtr lppPrinterNotifyInfo);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

        [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool FindClosePrinterChangeNotification(IntPtr hChange);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        public static void PausePrinter()
        {
            // 打开特定打印机获取其句柄
            IntPtr hPrinter;
            var result = OpenPrinter("Canon GX4000 series55555555", out hPrinter, IntPtr.Zero);
            if (!result)
            {
                Console.WriteLine("Failed to open printer");
                return;
            }

            // 创建 PRINTER_NOTIFY_OPTIONS_TYPE 结构体
            var type = new PRINTER_NOTIFY_OPTIONS_TYPE();
            type.Type = JOB_NOTIFY_FIELD_PRINTER_NAME; // 监视打印作业的打印机名称变化
            type.Count = 1;
            type.pFields = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * 1);
            Marshal.WriteInt32(type.pFields, 0, JOB_NOTIFY_FIELD_PRINTER_NAME);
            // 创建 PRINTER_NOTIFY_OPTIONS 结构体
            var options = new PRINTER_NOTIFY_OPTIONS();
            options.Version = 2;
            options.Flags = 0;
            options.Count = 1;
            options.pTypes = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(PRINTER_NOTIFY_OPTIONS_TYPE)));
            Marshal.StructureToPtr(type, options.pTypes, false);
            // 调用 FindFirstPrinterChangeNotification 函数
            var hChange = FindFirstPrinterChangeNotification(hPrinter, PRINTER_CHANGE_ADD_JOB, 0,
                Marshal.AllocHGlobal(Marshal.SizeOf(options)));

            if (hChange == IntPtr.Zero || hChange == new IntPtr(-1))
            {
                Console.WriteLine("FindFirstPrinterChangeNotification failed");
                ClosePrinter(hPrinter);
                return;
            }

            WaitForSingleObject(hChange, INFINITE);
            int pdwChange;
            IntPtr pPrinterNotifyInfo;
            var fcnreturn = FindNextPrinterChangeNotification(hChange, out pdwChange,
                Marshal.AllocHGlobal(Marshal.SizeOf(options)), out pPrinterNotifyInfo);
            if (fcnreturn && pdwChange == PRINTER_CHANGE_ADD_JOB)
                //PRINTER_NOTIFY_INFO pinfo = (PRINTER_NOTIFY_INFO)Marshal.PtrToStructure(pPrinterNotifyInfo, typeof(PRINTER_NOTIFY_INFO));
                //Pause(hPrinter);
                Console.WriteLine("Pause hPrinter");
            FindClosePrinterChangeNotification(hChange);
            // 释放分配的内存
            Marshal.FreeHGlobal(options.pTypes);
            ClosePrinter(hPrinter);
        }

        // 暂停打印队列
        public static void Pause(IntPtr hPrinter)
        {
            var defaults = new PRINTER_DEFAULTS();
            defaults.DesiredAccess = PRINTER_ALL_ACCESS;

            if (!SetPrinter(hPrinter, 0, IntPtr.Zero, PRINTER_CONTROL_PAUSE))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct PRINTER_NOTIFY_OPTIONS_TYPE
        {
            public int Type;
            public int Reserved0;
            public int Reserved1;
            public int Reserved2;
            public int Count;
            public IntPtr pFields;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct PRINTER_NOTIFY_OPTIONS
        {
            public int Version;
            public int Flags;
            public int Count;
            public IntPtr pTypes;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct PRINTER_NOTIFY_INFO
        {
            public int Version;
            public int Flags;
            public int Count;
            public PRINTER_NOTIFY_INFO_DATA[] aData;
        }

        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
        public struct PRINTER_NOTIFY_INFO_DATA
        {
            [FieldOffset(0)] public int Type;
            [FieldOffset(4)] public int Field;
            [FieldOffset(8)] public int Reserved;
            [FieldOffset(12)] public int Id;
            [FieldOffset(16)] public PRINTER_NOTIFY_INFO_DATA_UNION NotifyData;
        }

        [StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
        public struct PRINTER_NOTIFY_INFO_DATA_UNION
        {
            [FieldOffset(0)] public int adwData0;
            [FieldOffset(4)] public int adwData1;
        }
    }
}