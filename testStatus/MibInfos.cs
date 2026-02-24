using System;
using System.Collections.Generic;
using System.Numerics;
using SnmpSharpNet;

namespace testStatus
{
    public class MibInfos
    {
        private static List<PrinterStatus> printerStatusOids;
        private static SimpleSnmp snmpClient;

        public static Dictionary<string, object> getPrinterMib(string ip, string printerName)
        {
            var mibInfo = new Dictionary<string, object>();

            printerStatusOids = new List<PrinterStatus>
            {
                new PrinterStatus("number", "1.3.6.1.2.1.43.5.1.1.19.1"),
                new PrinterStatus("printer_status_text", "1.3.6.1.4.1.2435.2.3.9.4.2.1.5.4.5.2.0"),
                new PrinterStatus("printer_status_code", "1.3.6.1.2.1.43.18.1.1.7.1.1"),
                new PrinterStatus("hrPrinterStatus", "1.3.6.1.2.1.25.3.5.1.1"),
                new PrinterStatus("printer_status", "1.3.6.1.2.1.43.16.5.1.2.1.1")
            };

            snmpClient = new SimpleSnmp(ip, "public");
            snmpClient.Retry = 3;

            if (!snmpClient.Valid)
            {
                Console.WriteLine("Invalid SNMP parameters.");
                return mibInfo;
            }

            if (printerName.Contains("Canon")) G5080Mib();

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

            return mibInfo;
        }

        public static void G5080Mib()
        {
            var pdu = new Pdu(PduType.Get);
            pdu.VbList.Add("1.3.6.1.2.1.43.5.1.1.19.1");
            var result = snmpClient.Get(SnmpVersion.Ver1, pdu);

            if (result == null) throw new Exception("SNMP request failed.");

            foreach (var entry in result)
                printerStatusOids.Add(new PrinterStatus(
                    "g5080_printer_errmsg",
                    "1.3.6.1.2.1.43.18.1.1.8.1." + entry.Value
                ));

            //printerStatusOids.Add(new PrinterStatus(
            //    "printer_status", "1.3.6.1.2.1.43.16.5.1.2.1.1"
            //));
        }
    }
}