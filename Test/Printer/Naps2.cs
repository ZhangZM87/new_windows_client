using System;
using System.Management;

namespace Test.PrinterTest;

public class Naps2
{
    private static string GetPrinterIPAddress(string printerName)
    {
        string ipAddress = null;

        using (var printerSearcher = new ManagementObjectSearcher(
                   $"ASSOCIATORS OF {{Win32_Printer.DeviceID='{printerName}'}} WHERE AssocClass=Win32_PrinterToShare"))
        {
            foreach (ManagementObject printerShare in printerSearcher.Get())
                using (var shareSearcher = new ManagementObjectSearcher(
                           $"ASSOCIATORS OF {{Win32_Share.Name='{printerShare["Name"]}',Win32_Share.SystemName='{printerShare["SystemName"]}'}} WHERE AssocClass=Win32_ShareToPrinterPort"))
                {
                    foreach (ManagementObject printerPort in shareSearcher.Get())
                        using (var portSearcher =
                               new ManagementObjectSearcher(
                                   $"SELECT * FROM Win32_PrinterPort WHERE DeviceID='{printerPort["Name"]}'"))
                        {
                            foreach (ManagementObject port in portSearcher.Get())
                            {
                                ipAddress = (string)port["PortName"];
                                break;
                            }
                        }
                }
        }

        return ipAddress;
    }

    public static void Ip()
    {
        try
        {
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Printer");

            foreach (ManagementObject queryObj in searcher.Get())
            {
                var printerName = (string)queryObj["Name"];
                var ipAddress = GetPrinterIPAddress(printerName);

                Console.WriteLine($"Printer Name: {printerName}");
                Console.WriteLine($"IP Address: {ipAddress}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}