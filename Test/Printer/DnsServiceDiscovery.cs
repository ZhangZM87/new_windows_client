using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Lextm.SharpSnmpLib;
using Lextm.SharpSnmpLib.Messaging;

namespace Test.PrinterTest;

public class DnsServiceDiscovery
{
    public static async Task<Dictionary<string, List<string>>> GetPrinterIPsAsync()
    {
        var result = Messenger.Get(VersionCode.V1,
            new IPEndPoint(IPAddress.Parse("192.168.1.2"), 161),
            new OctetString(".1.3.6.1.2.1.4.20.1.1"),
            new List<Variable> { new(new ObjectIdentifier(".1.3.6.1.2.1.4.20.1.1")) },
            60000);


        //var printerIPs = new Dictionary<string, List<string>>();
        //var target = new Target(ipAddress, 161, new CommunityData(community));

        //// 创建一个 SNMP Session
        //var session = new Session(target);

        //// 获取打印机的 IP 地址
        //var ipAddrOID = new OctetString(".1.3.6.1.2.1.4.20.1.1"); // ipAdEntAddr.1
        //var response = await session.GetAsync(ipAddrOID);

        //if (response.ErrorStatus != 0)
        //{
        //    Console.WriteLine($"Error: {response.ErrorStatus} - {response.ErrorIndex} - {response.ErrorStatusText}");
        //    return printerIPs;
        //}

        //// 解析 IP 地址
        //var ipAddressOctets = (OctetString)response.Values[0];
        //var ipAddressBytes = ipAddressOctets.ToBytes();
        //var ipAddressValue = new IPAddress(ipAddressBytes).ToString();

        //printerIPs[ipAddress] = new List<string> { ipAddressValue };

        return null;
    }
}