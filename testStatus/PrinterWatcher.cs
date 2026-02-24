using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace testStatus
{
    public class PrinterWatcher
    {
        [DllImport("winspool.drv", SetLastError = true)]
        public static extern SafePrinterChangeNotificationHandle FindFirstPrinterChangeNotification(
            string pName,
            uint fdwFlags,
            ref PRINTER_NOTIFY_OPTIONS pOptions);

        [DllImport("winspool.drv", SetLastError = true)]
        public static extern bool FindClosePrinterChangeNotification(SafePrinterChangeNotificationHandle hChange);


        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint WaitForSingleObject(SafePrinterChangeNotificationHandle hObject, uint dwMilliseconds);
    }

    public class SafePrinterChangeNotificationHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        public SafePrinterChangeNotificationHandle() : base(true)
        {
        }

        protected override bool ReleaseHandle()
        {
            return PrinterWatcher.FindClosePrinterChangeNotification(this);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PRINTER_NOTIFY_OPTIONS
    {
        public uint cChanges;
        public uint fdwFilter;
        public IntPtr phChangeNotify;
    }

    public enum WaitResult
    {
        WAIT_OBJECT_0 = 0x00000000,

        WAIT_TIMEOUT = 0x00000102
        //WAIT_FAILED = 0xFFFFFFFF
    }

    [Flags]
    public enum PRINTER_CHANGE
    {
        PRINTER_CHANGE_ADDJOB = 0x00000001,
        PRINTER_CHANGE_DELETEJOB = 0x00000002,
        PRINTER_CHANGE_SERVER = 0x00000004,
        PRINTER_CHANGE_PRINTER = 0x00000008,
        PRINTER_CHANGE_DRIVER = 0x00000010,
        PRINTER_CHANGE_SHARE = 0x00000020,
        PRINTER_CHANGE_PORT = 0x00000040,
        PRINTER_CHANGE_FORM = 0x00000080,
        PRINTER_CHANGE_CONFIG = 0x00000100,
        PRINTER_CHANGE_ALL = 0x0000FFFF,
        PRINTER_CHANGE_NOTIFY_OPTIONS = int.MaxValue
    }

    public class PrinterChangeNotifier
    {
        private readonly SafePrinterChangeNotificationHandle _changeHandle;
        private PRINTER_NOTIFY_OPTIONS _options;

        public PrinterChangeNotifier(uint filterFlags)
        {
            _options = new PRINTER_NOTIFY_OPTIONS();
            _options.fdwFilter = filterFlags;
            _options.cChanges = 0;
            // null 代表监听所有打印机变化，特性打印机需要输入打印机名称
            _changeHandle = PrinterWatcher.FindFirstPrinterChangeNotification(null, 0, ref _options);
            if (_changeHandle.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        public void WaitForPrinterChange()
        {
            // Wait for printer changes
            var result = PrinterWatcher.WaitForSingleObject(_changeHandle, uint.MaxValue);

            if (result == (uint)WaitResult.WAIT_OBJECT_0)
            {
                // Check for printer changes
                if (_options.cChanges > 0)
                {
                    // Update the number of changes
                    _options.cChanges = 0;

                    // Do something with the printer changes
                    Debug.WriteLine($"Printer change detected. Changes: {_options.cChanges}");
                }
                else
                {
                    // Handle the case where no changes were detected but the wait was successful
                    Debug.WriteLine("No printer changes detected.");
                }
            }
            else if (result == (uint)WaitResult.WAIT_TIMEOUT)
            {
                // Handle timeout
                Debug.WriteLine("Timeout occurred.");
            }
            else
            {
                // Handle other errors
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
        }

        public void Close()
        {
            _changeHandle.Close();
        }

        /// <summary>
        ///     监听打印机
        /// </summary>
        public static void Watcher()
        {
            var notifier =
                new PrinterChangeNotifier((uint)(PRINTER_CHANGE.PRINTER_CHANGE_ALL |
                                                 PRINTER_CHANGE.PRINTER_CHANGE_NOTIFY_OPTIONS));

            try
            {
                while (true)
                {
                    notifier.WaitForPrinterChange();
                    Thread.Sleep(1000); // Add a small delay to avoid busy waiting
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"An error occurred: {ex.Message}");
            }
            finally
            {
                notifier.Close();
            }
        }
    }
}