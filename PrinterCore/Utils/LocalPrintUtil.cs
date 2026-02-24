
using log4net;
using PrinterCommon.Enum;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Printing;


namespace PrinterCore.Utils;

public class LocalPrintUtil
{

    private static readonly ILog Log = LogManager.GetLogger(typeof(LocalPrintUtil));
    /// <summary>
    ///     获取所有本地打印机名称
    /// </summary>
    /// <returns></returns>
    public static List<string> LocalPrints()
    {
        return PrinterSettings.InstalledPrinters.Cast<string>().ToList();
    }

    /// <summary>
    /// 获取本地打印机的驱动类型
    /// </summary>
    public static PrinterDriver GetPrinterDriver(string printerName)
    {
        try
        {
            using var printServer = new PrintServer();
            var printQueue = printServer.GetPrintQueues()
                .FirstOrDefault(q => q.Name.Equals(printerName, StringComparison.OrdinalIgnoreCase));

            if (printQueue == null)
            {
                Log.Warn($"Printer {printerName} not found.");
                return PrinterDriver.None;
            }

            // 获取驱动名称
            string driverName = printQueue.QueueDriver.Name.ToLower();

            if (driverName.Contains("canon")) return PrinterDriver.Canon;
            if (driverName.Contains("brother")) return PrinterDriver.Brother;
            if (driverName.Contains("hp")) return PrinterDriver.HP;
            if (driverName.Contains("epson")) return PrinterDriver.Epson;
            if (driverName.Contains("pantum")) return PrinterDriver.Pantum;
            if (driverName.Contains("sharp")) return PrinterDriver.Sharp;
            if (driverName.Contains("ricoh")) return PrinterDriver.Ricoh;

            return PrinterDriver.Other;
        }
        catch (Exception ex)
        {
            Log.Error("Error retrieving printer driver information.", ex);
            return PrinterDriver.None;
        }

    }



    /// <summary>
    /// 获取本地打印机的驱动类型
    /// </summary>
    public static PrinterDriver GetPrinterDriver(PrintQueue printQueue)
    {
        try
        {
            // 获取驱动名称
            string driverName = printQueue.QueueDriver.Name.ToLower();

            if (driverName.Contains("canon")) return PrinterDriver.Canon;
            if (driverName.Contains("brother")) return PrinterDriver.Brother;
            if (driverName.Contains("hp")) return PrinterDriver.HP;
            if (driverName.Contains("epson")) return PrinterDriver.Epson;
            if (driverName.Contains("pantum")) return PrinterDriver.Pantum;
            if (driverName.Contains("sharp")) return PrinterDriver.Sharp;
            if (driverName.Contains("ricoh")) return PrinterDriver.Ricoh;

            return PrinterDriver.Other;
        }
        catch (Exception ex)
        {
            Log.Error("Error retrieving printer driver information.", ex);
            return PrinterDriver.None;
        }

    }

    /// <summary>
    /// 获取所有本地打印机的型号
    /// </summary>
    public static Dictionary<string, PrinterDriver> GetAllPrinterDrivers()
    {
        var printerDrivers = new Dictionary<string, PrinterDriver>();

        using var printServer = new PrintServer();
        var printQueues = printServer.GetPrintQueues();

        foreach (var printQueue in printQueues)
        {
            // 从打印机驱动程序名称中提取品牌信息
            string driverName = printQueue.QueueDriver.Name;
            string printerName = printQueue.Name;
            string lowerDriverName = driverName.ToLower();

            // 根据驱动程序名称返回打印机类型
            PrinterDriver driverType;
            if (lowerDriverName.Contains("canon"))
            {
                driverType = PrinterDriver.Canon;
            }
            else if (lowerDriverName.Contains("brother"))
            {
                driverType = PrinterDriver.Brother;
            }
            else if (lowerDriverName.Contains("hp"))
            {
                driverType = PrinterDriver.HP;
            }
            else if (lowerDriverName.Contains("epson"))
            {
                driverType = PrinterDriver.Epson;
            }
            else if (lowerDriverName.Contains("pantum"))
            {
                driverType = PrinterDriver.Pantum;
            }
            else if (lowerDriverName.Contains("ricoh"))
            {
                driverType = PrinterDriver.Ricoh;
            }
            else
            {
                driverType = PrinterDriver.Other;
            }

            printerDrivers.Add(printerName, driverType);
        }

        return printerDrivers;
    }


    /// <summary>
    ///  确认打印机驱动是否安装
    /// </summary>
    /// <param name="printerName"></param>
    /// <returns></returns>
    public static bool IsPrinterDriverInstalled(string printerName)
    {
        try
        {
            using var printServer = new LocalPrintServer();
            return printServer.GetPrintQueues()
                .Any(q => q.Name.Equals(printerName, StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception ex)
        {
            Log.Error($" IsPrinterDriverInstalled 查询失败: {ex.Message}");
        }
        return false;
    }
}