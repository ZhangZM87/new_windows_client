using System.Collections.Generic;
using System.Numerics;
using log4net;
using Newtonsoft.Json;
using SnmpSharpNet;

namespace PrinterUtility.Mib;

public class MibPrinterCountInfos
{
    private static readonly ILog log = LogManager.GetLogger(typeof(MibPrinterCountInfos));

    private static List<PrinterStatus> printerStatusOids;
    private static SimpleSnmp snmpClient;

    public static Dictionary<string, string> GetPrinterMib(string ip, string printerName)
    {
        var mibInfo = new Dictionary<string, string>();

        printerStatusOids = new List<PrinterStatus>
        {
            new("prtMarkerLifeCount", "1.3.6.1.2.1.43.10.2.1.4.1.1"),
            new("prtMarkerPowerOnCount", "1.3.6.1.2.1.43.10.2.1.5.1.1")
        };

        snmpClient = new SimpleSnmp(ip, "public");
        snmpClient.Retry = 3;

        if (!snmpClient.Valid)
        {
            log.Error("Invalid SNMP parameters.");
            return mibInfo;
        }

        foreach (var status in printerStatusOids)
        {
            var oids = status.Oid.Split('|');
            foreach (var oid in oids)
            {
                var pdu = new Pdu(PduType.Get);
                pdu.VbList.Add(oid);
                var result = snmpClient.Get(SnmpVersion.Ver1, pdu);

                if (result != null)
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

        log.Info($"MibPrinterCountInfos=={JsonConvert.SerializeObject(mibInfo)}");

        return mibInfo;
    }
}