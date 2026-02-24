using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using SnmpSharpNet;
using Zeroconf;

namespace testStatus
{
    internal class PrintManager
    {
        public void Print()
        {
            var printerIpAddress = "192.168.2.27"; // 替换为你的打印机IP地址
            //string printerIpAddress = "";//GetIpAddressByPortName("Brother DCP-T820DW Printer");
            // SNMP 社区字符串
            var community = "public";

            // 创建目标
            var snmp = new SimpleSnmp(printerIpAddress, community);

            // 要查询的OID     1.3.6.1.2.1.43.10.2.1.4
            //Oid oid = new Oid("1.3.6.1.2.1.43.10.2.1.4.1.1");

            // 进行SNMP Get查询
            var result = snmp.Get(SnmpVersion.Ver1, new[]
            {
                "1.3.6.1.2.1.43.18.1.1.7.1.1", "1.3.6.1.2.1.43.10.2.1.4.1.1", "1.3.6.1.2.1.43.10.2.1.5.1.1"
            });

            // 检查结果
            if (result == null)
            {
                Console.WriteLine("没有从SNMP代理接收到回复");
            }
            else
            {
                foreach (var entry in result) Console.WriteLine("{0} = {1}", entry.Key, entry.Value);
                Console.WriteLine();
            }

            //GetIpAddressByJobId(30);

            //var ip = GetIpAddressByPrintName("Canon GX6000 series");
            //Console.WriteLine(ip);
        }

        public string GetIpAddressByPrintName(string printName)
        {
            // 获取设备IP列表
            var deviceIPs = GetDeviceIPList().Result;
            // 查找包含实际打印机名称的设备
            var matchingDevice = deviceIPs.Keys.FirstOrDefault(deviceName => printName.Contains(deviceName));

            if (matchingDevice != null && deviceIPs.TryGetValue(matchingDevice, out var ipAddresses))
                return ipAddresses[0];
            //Console.WriteLine($"IP Addresses: {string.Join(", ", ipAddresses)}");
            throw new Exception($"没有找到设备的IP地址 printName={printName}");
        }

        public string GetIpAddressByJobId(int jobId)
        {
            // 获取打印任务信息
            var printJobs = GetPrintJobInfo(jobId);

            // 获取设备IP列表
            var deviceIPs = GetDeviceIPList().Result;

            // 打印每个打印任务的信息和对应的IP地址
            foreach (var job in printJobs)
            {
                //Console.WriteLine($"Job ID: {job.JobId}");
                //Console.WriteLine($"Document: {job.Document}");
                //Console.WriteLine($"Printer Name: {job.PrinterName}");
                //Console.WriteLine($"Status: {job.Status}");

                // 提取实际的打印机名称
                var printerNameParts = job.PrinterName.Split(',');
                var actualPrinterName = printerNameParts[0].Trim();

                // 查找包含实际打印机名称的设备
                var matchingDevice =
                    deviceIPs.Keys.FirstOrDefault(deviceName => actualPrinterName.Contains(deviceName));

                if (matchingDevice != null && deviceIPs.TryGetValue(matchingDevice, out var ipAddresses))
                    return ipAddresses[0];
            }

            throw new Exception($"没有找到设备的IP地址 winJob id = {jobId}");
        }

        public static async Task<Dictionary<string, List<string>>> GetDeviceIPList()
        {
            var serviceType = "_ipp._tcp.local.";

            var dict = new Dictionary<string, List<string>>();
            // 查找网络中的服务
            var responses = await ZeroconfResolver.ResolveAsync(serviceType);

            foreach (var response in responses)
            {
                Console.WriteLine($"服务名称: {response.DisplayName}");
                Console.WriteLine($"IP 地址: {string.Join(", ", response.IPAddresses)}");

                dict.Add(response.DisplayName, response.IPAddresses.ToList());
            }

            return dict;
        }

        public static List<PrintJobInfo> GetPrintJobInfo(int jobId)
        {
            var printJobs = new List<PrintJobInfo>();
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob WHERE JobId='" + jobId + "'");
            foreach (ManagementObject printJob in searcher.Get())
            {
                var jobInfo = new PrintJobInfo
                {
                    JobId = printJob["JobId"].ToString(),
                    Document = printJob["Document"].ToString(),
                    PrinterName = printJob["Name"].ToString(),
                    Status = printJob["Status"].ToString()
                };
                printJobs.Add(jobInfo);
            }

            return printJobs;
        }
    }

    public class PrintJobInfo
    {
        public string JobId { get; set; }
        public string Document { get; set; }
        public string PrinterName { get; set; }
        public string Status { get; set; }
    }
}