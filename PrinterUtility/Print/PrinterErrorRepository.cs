using System.Collections.Generic;
using log4net;
using PrinterUtility.queue;

namespace PrinterUtility.Print;

public static class PrinterErrorRepository
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterErrorRepository));

    // 获取所有打印机错误信息列表
    public static List<PrinterError> GetPrinterErrors()
    {
        return new List<PrinterError>
        {
            new("cover open", "机盖未关闭", 3),
            new("Missing input media cassette", "纸盒被拉出", 801),
            new("No paper", "缺纸", 808),
            new("Paper jam", "卡纸", 8),
            new("No ink", "需更换墨水", 1102),
            new("Low ink", "墨水余量不足", 1105),
            new("Waste ink almost full", "维护墨盒将满", 1108),
            new("Waste ink full", "维护墨盒满", 1110),
            new("Ink cartridge missing", "墨盒缺失", 1115),
            new("Call error", "打印机硬件故障或操作故障", 1)
        };
    }

    // 根据错误代码获取打印机错误信息
    public static PrinterError GetPrinterErrorByCode(int alertCode)
    {
        var errors = GetPrinterErrors();
        return errors.Find(e => e.AlertCode == alertCode);
    }

    public static PrinterError GetPrinterErrorByPrinterName(string printerName)
    {
        var printerIp = PrinterIp.GetIpAddressByPrintName(printerName);
        log.Info(printerIp);
        if (printerIp == null)
        {
            printerIp = PrinterIp.GetIpAddressByPrintName(printerName);
            log.Info(printerIp);
        }

        if (printerIp == null)
            return null;
        var printerClient = new PrinterSnmpClient(printerIp);
        var error = printerClient.PrintPrinterError();
        log.Info(error);
        return error;
    }

    public static void AddPrinterErrorQueue(string printerName, string origin, string jobId)
    {
        var error = GetPrinterErrorByPrinterName(printerName);
        if (error != null)
        {
            error.ErrorOrigin = origin;
            error.JobId = jobId;
            log.Info("========往ErrorQueue里写error====");
            ErrorQueue.Instance.LogError(error.ChineseDescription);
            ErrorQueue.Instance.LogErrorDb(error);
        }
    }
}