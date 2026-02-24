using System;
using log4net;
using SnmpSharpNet;

namespace PrinterUtility.Print;

public class PrinterSnmpClient
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterIp));
    private readonly string _community;
    private readonly string _printerIp;
    private readonly SimpleSnmp _snmp;

    public PrinterSnmpClient(string printerIp, string community = "public")
    {
        _printerIp = printerIp;
        _community = community;
        _snmp = new SimpleSnmp(printerIp, community);
    }

    // 获取打印机错误代码
    public int GetPrinterAlertCode()
    {
        // OID for prtAlertCode
        var oid = "1.3.6.1.2.1.43.18.1.1.7.1.1";
        var result = _snmp.Get(SnmpVersion.Ver1, new[] { oid });

        if (result == null) throw new Exception("SNMP request failed.");

        foreach (var entry in result)
        {
            log.Info($"{entry.Key} = {entry.Value}");
            return int.Parse(entry.Value.ToString());
        }

        throw new Exception("No data received.");
    }

    /// <summary>
    ///     获取打印机的状态
    /// </summary>
    /// <returns></returns>
    public string GetPrinterStatus()
    {
        // OID for prtAlertCode
        var oid = "1.3.6.1.2.1.43.18.1.1.7.1.1";
        var result = _snmp.Get(SnmpVersion.Ver1, new[] { oid });

        if (result == null) throw new Exception("SNMP request failed.");

        foreach (var entry in result)
        {
            log.Info($"{entry.Key} = {entry.Value}");
            return entry.Value.ToString();
        }

        throw new Exception("No data received.");
    }

    // 打印获取到的错误信息
    public PrinterError PrintPrinterError()
    {
        try
        {
            var alertCode = GetPrinterAlertCode();
            return PrinterErrorRepository.GetPrinterErrorByCode(alertCode);
        }
        catch (Exception ex)
        {
            log.Error($"Error: {ex.Message}");
            throw ex;
        }
    }
}