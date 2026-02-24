using Printer.Properties;
using PrinterUtility.Config;
using PrinterUtility.Http;

namespace Printer.Config;

internal class FlurlConfiguration
    : IInitialize
{
    public int Order()
    {
        return 0;
    }

    public void Initialize()
    {
        var baseUrl = Settings.Default.API_URL;
        FlurlClient.FlurlConfiguration(baseUrl);
    }

}