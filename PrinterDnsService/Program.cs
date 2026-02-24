using System;
using System.Threading.Tasks;

namespace PrinterDnsService
{
    internal class Program
    {
        public static async Task Main(string[] args)
        {
            // 调用解析和测速方法
            await DNSResolver.TestDNSServers("pcdayin.jingdayin.cn");
            Console.ReadKey();
        }
    }
}