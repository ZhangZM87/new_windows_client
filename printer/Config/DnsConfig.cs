using PrinterUtility.Config;
using System;
using System.Net;
using System.Threading.Tasks;
using log4net;

namespace Printer.Config;

internal class DnsConfig : IInitialize
{

    private readonly ILog _log = LogManager.GetLogger(typeof(DnsConfig));
    public int Order()
    {
        return 0;
    }

    public void Initialize()
    {
        Task.Run(() =>
        {
            try
            {
                // 使用 Uri 提取主机名
                var uri = new Uri(Properties.Settings.Default.API_URL);
                string host = uri.Host; // 仅提取域名部分

                // 使用 Dns.GetHostAddresses 解析域名
                Dns.GetHostAddresses(host);
            }
            catch (Exception ex)
            {
                _log.Error($"dns 域名刷新失败，{ex}");
            }


        });

    }
}