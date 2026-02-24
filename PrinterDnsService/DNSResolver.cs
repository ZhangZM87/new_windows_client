using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using DnsClient;
using Newtonsoft.Json;

public class DNSResolver
{
    private static List<DnsIpResult> resultData = new List<DnsIpResult>();


    public static async Task TestDNSServers(string domain)
    {
        var jsonContent =
            "{\"dns_servers\":[{\"name\":\"114 DNS\",\"servers\":[\"114.114.114.114\",\"114.114.115.115\"]},{\"name\":\"阿里 AliDNS\",\"servers\":[\"223.5.5.5\",\"223.6.6.6\"]},{\"name\":\"百度 BaiduDNS\",\"servers\":[\"180.76.76.76\"]},{\"name\":\"DNSPod DNS+\",\"servers\":[\"119.29.29.29\",\"119.29.29.29\"]},{\"name\":\"CNNIC SDNS\",\"servers\":[\"1.2.4.8\",\"210.2.4.8\"]},{\"name\":\"oneDNS\",\"servers\":[\"117.50.11.11\",\"52.80.66.66\"]},{\"name\":\"Google DNS\",\"servers\":[\"8.8.8.8\",\"8.8.4.4\"]},{\"name\":\"IBM Quad9\",\"servers\":[\"9.9.9.9\"]},{\"name\":\"OpenDNS\",\"servers\":[\"208.67.222.222\",\"208.67.220.220\"]},{\"name\":\"V2EX DNS\",\"servers\":[\"199.91.73.222\",\"178.79.131.110\"]},{\"name\":\"北京联通 DNS\",\"servers\":[\"123.123.123.123\",\"123.123.123.124\",\"202.106.0.20\",\"202.106.195.68\"]},{\"name\":\"重庆联通 DNS\",\"servers\":[\"221.5.203.98\",\"221.7.92.98\"]},{\"name\":\"广东联通 DNS\",\"servers\":[\"210.21.196.6\",\"221.5.88.88\"]},{\"name\":\"河北联通 DNS\",\"servers\":[\"202.99.160.68\",\"202.99.166.4\"]},{\"name\":\"河南联通 DNS\",\"servers\":[\"202.102.224.68\",\"202.102.227.68\"]},{\"name\":\"黑龙江联通 DNS\",\"servers\":[\"202.97.224.69\",\"202.97.224.68\"]},{\"name\":\"吉林联通 DNS\",\"servers\":[\"202.98.0.68\",\"202.98.5.68\"]},{\"name\":\"江苏联通 DNS\",\"servers\":[\"221.6.4.66\",\"221.6.4.67\"]},{\"name\":\"内蒙古联通 DNS\",\"servers\":[\"202.99.224.68\",\"202.99.224.8\"]},{\"name\":\"山东联通 DNS\",\"servers\":[\"202.102.128.68\",\"202.102.152.3\",\"202.102.134.68\",\"202.102.154.3\"]},{\"name\":\"山西联通 DNS\",\"servers\":[\"202.99.192.66\",\"202.99.192.68\"]},{\"name\":\"陕西联通 DNS\",\"servers\":[\"221.11.1.67\",\"221.11.1.68\"]},{\"name\":\"上海联通 DNS\",\"servers\":[\"210.22.70.3\",\"210.22.84.3\"]},{\"name\":\"四川联通 DNS\",\"servers\":[\"119.6.6.6\",\"124.161.87.155\"]},{\"name\":\"天津联通 DNS\",\"servers\":[\"202.99.104.68\",\"202.99.96.68\"]},{\"name\":\"浙江联通 DNS\",\"servers\":[\"221.12.1.227\",\"221.12.33.227\"]},{\"name\":\"辽宁联通 DNS\",\"servers\":[\"202.96.69.38\",\"202.96.64.68\"]},{\"name\":\"安徽电信 DNS\",\"servers\":[\"61.132.163.68\",\"202.102.213.68\"]},{\"name\":\"北京电信 DNS\",\"servers\":[\"219.141.136.10\",\"219.141.140.10\"]},{\"name\":\"重庆电信 DNS\",\"servers\":[\"61.128.192.68\",\"61.128.128.68\"]},{\"name\":\"福建电信 DNS\",\"servers\":[\"218.85.152.99\",\"218.85.157.99\"]},{\"name\":\"甘肃电信 DNS\",\"servers\":[\"202.100.64.68\",\"61.178.0.93\"]},{\"name\":\"广东电信 DNS\",\"servers\":[\"202.96.128.86\",\"202.96.128.166\",\"202.96.134.33\",\"202.96.128.68\"]},{\"name\":\"广西电信 DNS\",\"servers\":[\"202.103.225.68\",\"202.103.224.68\"]},{\"name\":\"贵州电信 DNS\",\"servers\":[\"202.98.192.67\",\"202.98.198.167\"]},{\"name\":\"河南电信 DNS\",\"servers\":[\"222.88.88.88\",\"222.85.85.85\"]},{\"name\":\"黑龙江电信 DNS\",\"servers\":[\"219.147.198.230\",\"219.147.198.242\"]},{\"name\":\"湖北电信 DNS\",\"servers\":[\"202.103.24.68\",\"202.103.0.68\"]},{\"name\":\"湖南电信 DNS\",\"servers\":[\"222.246.129.80\",\"59.51.78.211\"]},{\"name\":\"江苏电信 DNS\",\"servers\":[\"218.2.2.2\",\"218.4.4.4\",\"61.147.37.1\",\"218.2.135.1\"]},{\"name\":\"江西电信 DNS\",\"servers\":[\"202.101.224.69\",\"202.101.226.68\"]},{\"name\":\"内蒙古电信 DNS\",\"servers\":[\"219.148.162.31\",\"222.74.39.50\"]},{\"name\":\"山东电信 DNS\",\"servers\":[\"219.146.1.66\",\"219.147.1.66\"]},{\"name\":\"陕西电信 DNS\",\"servers\":[\"218.30.19.40\",\"61.134.1.4\"]},{\"name\":\"上海电信 DNS\",\"servers\":[\"202.96.209.133\",\"116.228.111.118\",\"202.96.209.5\",\"180.168.255.118\"]},{\"name\":\"四川电信 DNS\",\"servers\":[\"61.139.2.69\",\"218.6.200.139\"]},{\"name\":\"天津电信 DNS\",\"servers\":[\"219.150.32.132\",\"219.146.0.132\"]},{\"name\":\"云南电信 DNS\",\"servers\":[\"222.172.200.68\",\"61.166.150.123\"]},{\"name\":\"浙江电信 DNS\",\"servers\":[\"202.101.172.35\",\"61.153.177.196\",\"61.153.81.75\",\"60.191.244.5\"]},{\"name\":\"江苏移动 DNS\",\"servers\":[\"221.131.143.69\",\"112.4.0.55\"]},{\"name\":\"安徽移动 DNS\",\"servers\":[\"211.138.180.2\",\"211.138.180.3\"]},{\"name\":\"山东移动 DNS\",\"servers\":[\"218.201.96.130\",\"211.137.191.26\"]}]}";

        // 将 JSON 字符串反序列化为 Person 对象
        var data = JsonConvert.DeserializeObject<DnsIp>(jsonContent);
        var dnsServers = data.dns_servers;
        //var dnsServers = person.dns_servers.SelectMany(x => x.servers).ToArray();

        var tasks = dnsServers.SelectMany(dnsServer =>
            dnsServer.servers.Select(dnsIp => testDnsOne(dnsIp, domain, dnsServer.name)));


        await Task.WhenAll(tasks);
        resultData = resultData.OrderBy(x => x.TimeTaken).Select(x =>
        {
            Console.WriteLine($"服务名称{x.Name} 服务地址 {x.Ip} 解析时间{x.TimeTaken}");
            return x;
        }).Take(2).ToList();

        // 创建 DnsConfigurator 实例
        var configurator = new DnsConfigurator();

        // 设置 DNS 服务器
        configurator.SetDnsServers(resultData.First().Ip, resultData.Last().Ip);
    }

    public static async Task testDnsOne(string dnsServer, string domain, string dnsName)
    {
        // 创建用于指定 DNS 服务器的 LookupClient
        var options = new LookupClientOptions(new IPEndPoint(IPAddress.Parse(dnsServer), 53))
        {
            Retries = 0,
            UseCache = false, // 禁用缓存，确保每次请求都是新查询
            Timeout = TimeSpan.FromMilliseconds(100) // 设置超时时间
        };
        var lookup = new LookupClient(options);

        try
        {
            // 开始计时
            var stopwatch = Stopwatch.StartNew();

            // 解析域名
            var result = await lookup.QueryAsync(domain, QueryType.A);

            // 停止计时
            stopwatch.Stop();
            var timeTaken = stopwatch.ElapsedMilliseconds;

            // 输出结果
            if (result.HasError)
            {
                Console.WriteLine($"DNS 服务器 {dnsName} {dnsServer} 解析失败: {result.ErrorMessage}");
            }
            else
            {
                var ipAddresses = result.Answers.ARecords().Select(a => a.Address.ToString());
                Console.WriteLine(
                    $"DNS 服务器 {dnsName} {dnsServer} 解析成功，耗时: {timeTaken} ms，IP 地址: {string.Join(", ", ipAddresses)}");
            }

            resultData.Add(new DnsIpResult
            {
                Name = dnsName,
                Ip = dnsServer,
                TimeTaken = timeTaken
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DNS 服务器 {dnsServer} 解析异常: {ex.Message}");
        }
    }

    // 测试Ping并返回延迟时间
    public static long PingHost(string ip)
    {
        try
        {
            using (var ping = new Ping())
            {
                var reply = ping.Send(ip, 1000); // 设置超时时间为1秒
                return reply.Status == IPStatus.Success ? reply.RoundtripTime : long.MaxValue;
            }
        }
        catch
        {
            return long.MaxValue; // 如果Ping失败，返回最大延迟
        }
    }


    public class DnsIpResult
    {
        public string Name { get; set; }
        public string Ip { get; set; }
        public long TimeTaken { get; set; }
    }
}