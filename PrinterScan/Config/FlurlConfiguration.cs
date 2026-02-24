using PrinterScan.Properties;
using PrinterUtility.Config;
using PrinterUtility.Http;

namespace PrinterScan.Config;

internal class FlurlConfiguration : IInitialize
{
    public int Order()
    {
        return 0;
    }

    void IInitialize.Initialize()
    {
        var baseUrl = Settings.Default.API_URL;
        FlurlClient.FlurlConfiguration(baseUrl);
    }
}