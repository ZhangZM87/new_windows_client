using PrinterService.Services;
using PrinterUtility.Config;

namespace PrinterService.Config;

internal class DnsServiceConfig : IInitialize
{
    void IInitialize.Initialize()
    {
        DnsService.ResetDns();
    }

    int IOrder.Order()
    {
        return 0;
    }
}