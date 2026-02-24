using Printer.Service;
using PrinterUtility.Config;
using System.Threading.Tasks;

namespace Printer.Config
{
    internal class ClientConfig : IInitialize
    {
        public void Initialize()
        {
            Task.Run(async () =>
            {
                while (!await DeviceConfigService.UpdateDeviceVersion())
                {
                    await Task.Delay(5000);
                }
            });
        }

        public int Order()
        {
            return -1;
        }
    }
}
