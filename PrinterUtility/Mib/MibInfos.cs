using log4net;
using SnmpSharpNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using System.Threading;

namespace PrinterUtility.Mib;

public class MibInfos
{
    private static readonly ILog log = LogManager.GetLogger(typeof(MibInfos));

    private static readonly List<PrinterStatus> _printerStatusOids =
    [
        new("number", "1.3.6.1.2.1.43.5.1.1.19.1"),
        new("printer_status_text", "1.3.6.1.4.1.2435.2.3.9.4.2.1.5.4.5.2.0"),
        new("printer_status_code", "1.3.6.1.2.1.43.18.1.1.7.1.1"),
        new("printer_status_code", "1.3.6.1.2.1.43.18.1.1.7"),
        new("hrPrinterStatus", "1.3.6.1.2.1.25.3.5.1.1"),
        new("printer_status", "1.3.6.1.2.1.43.16.5.1.2.1.1"),
        new("printer_offLine", "1.3.6.1.2.1.43.5.1.1.1.1.2")
    ];


    public static Dictionary<string, string> GetPrinterMib(string ip, string printerName)
    {
        var mibInfo = new Dictionary<string, string>();
        var snmpClient = new SimpleSnmp(ip, "public")
        {
            Retry = 3,
            Timeout = 5000
        };

        if (!snmpClient.Valid)
        {
            log.Error("Invalid SNMP parameters.");
            return mibInfo;
        }

        var pdu = new Pdu(PduType.Get);


        pdu.VbList.Add("1.3.6.1.2.1.1.1.0");
        var result = snmpClient.Get(SnmpVersion.Ver1, pdu);
        var brand = string.Empty;
        if (result != null)
        {
            var value = result.FirstOrDefault().Value;
            if (value?.Type == SnmpConstants.SMI_STRING)
                brand = value.ToString();
        }
        // 佳能打印机
        if (brand.Contains("Canon"))
            try
            {
                G5080Mib(snmpClient);
            }
            catch (Exception)
            {
                log.Error("G5080Mib==Invalid SNMP parameters.");
                return mibInfo;
            }

        foreach (var status in _printerStatusOids.ToList())
        {
            var oids = status.Oid.Split('|');
            foreach (var oid in oids)
            {
                pdu = new Pdu(PduType.Get);
                pdu.VbList.Add(oid);
                result = snmpClient.Get(SnmpVersion.Ver1, pdu);

                if (result == null) continue;
                foreach (var entry in result)
                    if (entry.Value.Type == SnmpConstants.SMI_STRING)
                    {
                        mibInfo[status.StatusDescription] = entry.Value.ToString();
                    }
                    else
                    {
                        var bigIntValue = BigInteger.Parse(entry.Value.ToString());
                        if (bigIntValue != 0) mibInfo[status.StatusDescription] = bigIntValue.ToString();
                    }
            }
        }

        mibInfo["ip"] = ip;
        mibInfo["printer_name"] = printerName;
        mibInfo["printer_brand"] = brand;

        return mibInfo;
    }

    public static Dictionary<string, string> GetPrinterMibWithTimeout(string ip, string printerName)
    {
        var mibInfo = new Dictionary<string, string>();
        var snmpClient = new SimpleSnmp(ip, "public")
        {
            Retry = 1,  // 减少阻塞叠加时间
            Timeout = 3000 // 每次请求最大等待 3 秒
        };

        if (!snmpClient.Valid)
        {
            log.Error("Invalid SNMP parameters.");
            return mibInfo;
        }

        string brand = string.Empty;

        // 封装 SNMP 请求 + 超时控制
        bool TryGet(string oid, out Dictionary<Oid, AsnType> result)
        {
            result = null;
            try
            {
                var cts = new CancellationTokenSource(5000); // 总体超时 5 秒
                var task = Task.Run(() =>
                {
                    var pdu = new Pdu(PduType.Get);
                    pdu.VbList.Add(oid);
                    return snmpClient.Get(SnmpVersion.Ver1, pdu);
                }, cts.Token);

                task.Wait(cts.Token);
                result = task.Result;
                return result != null;
            }
            catch (OperationCanceledException)
            {
                log.Warn($"SNMP请求超时：{oid}");
                return false;
            }
            catch (Exception ex)
            {
                log.Error($"SNMP请求异常：{oid} - {ex}");
                return false;
            }
        }

        // 获取品牌
        if (TryGet("1.3.6.1.2.1.1.1.0", out var brandResult))
        {
            var value = brandResult.FirstOrDefault().Value;
            if (value?.Type == SnmpConstants.SMI_STRING)
                brand = value.ToString();
        }

        // 佳能打印机专属处理
        if (brand.Contains("Canon"))
        {
            try
            {
                G5080Mib(snmpClient);
            }
            catch (Exception)
            {
                log.Error("G5080Mib==Invalid SNMP parameters.");
                return mibInfo;
            }
        }

        // 查询状态OID
        foreach (var status in _printerStatusOids.ToList())
        {
            var oids = status.Oid.Split('|');
            foreach (var oid in oids)
            {
                if (!TryGet(oid, out var result))
                    continue;

                foreach (var entry in result)
                {
                    if (entry.Value.Type == SnmpConstants.SMI_STRING)
                    {
                        mibInfo[status.StatusDescription] = entry.Value.ToString();
                    }
                    else
                    {
                        if (BigInteger.TryParse(entry.Value.ToString(), out var bigIntValue) && bigIntValue != 0)
                        {
                            mibInfo[status.StatusDescription] = bigIntValue.ToString();
                        }
                    }
                }
            }
        }

        mibInfo["ip"] = ip;
        mibInfo["printer_name"] = printerName;
        mibInfo["printer_brand"] = brand;

        return mibInfo;
    }


    public static void G5080Mib(SimpleSnmp simpleSnmp)
    {
        var pdu = new Pdu(PduType.Get);
        pdu.VbList.Add("1.3.6.1.2.1.43.5.1.1.19.1");
        var result = simpleSnmp.Get(SnmpVersion.Ver1, pdu);

        if (result == null)
        {
            log.Error("G5080Mib SNMP request failed.");
            throw new Exception("SNMP request failed.");
        }

        foreach (var entry in result)
            _printerStatusOids.Add(new PrinterStatus(
                "g5080_printer_errmsg",
                "1.3.6.1.2.1.43.18.1.1.8.1." + entry.Value
            ));

        _printerStatusOids.Add(new PrinterStatus(
            "printer_status", "1.3.6.1.2.1.43.16.5.1.2.1.1"
        ));
    }


    /// <summary>
    ///  获取页数
    /// </summary>
    /// <param name="ip"></param>
    /// <returns></returns>
    public static bool GetPrintedPage(string ip, out long page)
    {
        page = 0;
        var snmpClient = new SimpleSnmp(ip, "public")
        {
            Retry = 3,
            Timeout = 3000
        };
        var pdu = new Pdu(PduType.Get);
        pdu.VbList.Add("1.3.6.1.2.1.43.10.2.1.5.1.1");
        var result = snmpClient.Get(SnmpVersion.Ver1, pdu);
        if (result != null)
        {
            foreach (var entry in result)
                if (entry.Value.Type == SnmpConstants.SMI_COUNTER32)
                {
                    var bigIntValue = BigInteger.Parse(entry.Value.ToString());
                    page = (long)bigIntValue;
                    return true;
                }
        }
        return false;
    }
}