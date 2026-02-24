using System.Linq;
using System.Management;
using System.Printing;

namespace PrinterCore.Core.Helper
{
    public static class RicohStatusHelper
    {
        private static readonly string[] RicohModelKeywords = new[]
               {
            "2504", "3000", "3500", "4500", "6000"
        };

        public static bool IsRicohSupported(string printerName)
        {
            // 尝试通过 PrintQueue 判断
            if (CheckViaPrintQueue(printerName))
                return true;

            // 降级到 WMI 判断
            return CheckViaWmi(printerName);
        }

        private static bool CheckViaPrintQueue(string printerName)
        {
            try
            {
                using var printServer = new LocalPrintServer();
                using var printQueue = printServer.GetPrintQueue(printerName);

                string driverName = printQueue.QueueDriver?.Name ?? "";
                string description = printQueue.Description ?? "";

                return RicohModelKeywords.Any(model =>
                    driverName.Contains(model) ||
                    description.Contains(model));
            }
            catch
            {
                return false;
            }
        }

        private static bool CheckViaWmi(string printerName)
        {
            try
            {
                var query = $"SELECT DriverName, PortName FROM Win32_Printer WHERE Name = '{printerName.Replace("'", "''")}'";
                using var searcher = new ManagementObjectSearcher(query);
                foreach (ManagementObject printer in searcher.Get().Cast<ManagementObject>())
                {
                    string driverName = printer["DriverName"]?.ToString() ?? "";

                    return RicohModelKeywords.Any(driverName.Contains);
                }
            }
            catch
            {
                return false;
            }

            return false;
        }
    }
}
