using log4net;
using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace PrinterSmart.Services
{
    internal class PrinterIntptrs
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterIntptrs));
        public static ConcurrentDictionary<string, IntPtr> PrinterPtrs = new ConcurrentDictionary<string, IntPtr>();
        [DllImport("winspool.drv", SetLastError = true)]
        static extern bool OpenPrinter(string pPrinterName, out IntPtr hPrinter, IntPtr pDefault);
        [DllImport("winspool.drv", SetLastError = true)]
        static extern bool ClosePrinter(IntPtr hPrinter);
        public static IntPtr GetOrOpenPrinter(string printerName)
        {
            return PrinterPtrs.GetOrAdd(printerName, _ =>
            {
                if (OpenPrinter(printerName, out IntPtr hPrinter, IntPtr.Zero))
                {
                    Log.Info($"成功打开打印机 {printerName}");
                    return hPrinter;
                }
                Log.Error($"无法打开打印机 {printerName}，错误代码: {Marshal.GetLastWin32Error()}");
                return IntPtr.Zero;
            });
        }


        public static void TryRemove(string printerName)
        {
            PrinterPtrs.TryRemove(printerName, out _);
        }

        internal static void Clear()
        {
            foreach (var kvp in PrinterPtrs)
            {
                if (kvp.Value != IntPtr.Zero)
                {
                    ClosePrinter(kvp.Value);
                    Log.Info($"已关闭打印机 {kvp.Key} 句柄");
                }
            }
            PrinterPtrs.Clear();
        }
    }
}
