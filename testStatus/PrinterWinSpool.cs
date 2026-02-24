using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace testStatus
{
    internal class PrinterWinSpool
    {
        // 定义打印队列属性常量
        public const int PRINTER_ACCESS_ADMINISTER = 0x4;
        public const int PRINTER_ACCESS_USE = 0x8;
        public const int PRINTER_ALL_ACCESS = 0x3F8;

        // 定义SetPrinter命令
        public const int PRINTER_CONTROL_PAUSE = 1;
        public const int PRINTER_CONTROL_RESUME = 2;

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        // 定义winspool.drv库中的SetPrinter函数
        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool SetPrinter(IntPtr hPrinter, int level, IntPtr pPrinter, int command);

        public static void PausePrinter()
        {
            // 获取默认打印队列句柄
            IntPtr hPrinter;
            if (!OpenPrinter(null, out hPrinter, IntPtr.Zero))
            {
                Console.WriteLine("无法打开打印队列。");
                return;
            }

            try
            {
                // 暂停打印队列
                Pause(hPrinter);
                Console.WriteLine("打印队列已暂停。");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                // 关闭打印队列句柄
                ClosePrinter(hPrinter);
            }
        }

        // 暂停打印队列
        public static void Pause(IntPtr hPrinter)
        {
            var defaults = new PRINTER_DEFAULTS();
            defaults.DesiredAccess = PRINTER_ALL_ACCESS;

            if (!SetPrinter(hPrinter, 0, IntPtr.Zero, PRINTER_CONTROL_PAUSE))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        // 定义打印队列属性结构
        [StructLayout(LayoutKind.Sequential)]
        public struct PRINTER_DEFAULTS
        {
            public IntPtr pDatatype;
            public IntPtr pDevMode;
            public int DesiredAccess;
        }
    }
}