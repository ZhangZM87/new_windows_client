using System;
using System.Threading.Tasks;
using log4net;
using PrinterService.Properties;
using PrinterUtility.Util;

namespace PrinterService.Services;

internal class DnsService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(DnsService));

    public static void ResetDns()
    {
        return;
        Task.Run(async () =>
        {
            try
            {
                var url = Settings.Default.API_URL;
                var domain = DomainUtil.RemoveProtocolAndTrailingSlash(url);
                await DNSResolver.DNSServers(domain);
            }
            catch (Exception ex)
            {
                Log.Error($"dns 重新设置异常{ex}");
            }
        });
    }
}