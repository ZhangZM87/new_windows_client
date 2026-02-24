using Autofac;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Dto;
using PrinterCore.Core;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Services;
using PrinterUtility.Mqtt;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace PrinterService.Listener
{
    [PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
    internal class PushPrinterStatusListener : IListener
    {
        private string _sn;
        private const int DELAY_TIME = 1000 * 5;
        // 不同设备 相同打印机，以后面打印机状态为准
        public static ConcurrentDictionary<string, PushDeviceStatusDto> PushDeviceStatusMessage = new();
        private readonly MqttService mqttService = AutofacConfig.Container.Resolve<MqttService>();
        public void StartListener()
        {
            this._sn = Properties.Settings.Default.DeviceSn;
            PushDeviceStatus();
        }

        public async void StopListener()
        {
            await mqttService.UnsubscribeAsync(TopicHelper.DeviceDetails);
        }

        private void PushDeviceStatus()
        {
            _ = Task.Run(async () =>
            {
                var topic = TopicHelper.PrinterPushStatusTopic;
                while (true)
                {

                    if (PushDeviceStatusMessage.Values.Count > 0)
                    {
                        try
                        {
                            switch (SystemService.Service)
                            {
                                case PrinterCommon.Enum.SystemServiceEnum.None:
                                default:
                                    var payload = new DefaultPayload<PushStatusPayload>(new PushStatusPayload()
                                    { Sn = _sn, Printer = PushDeviceStatusMessage.Values })
                                    {
                                        Sn = _sn,
                                        Url = "/cloud/win/mqttPrinterStatus",
                                    };
                                    await mqttService.PublishAsync(topic, payload);
                                    break;
                                case PrinterCommon.Enum.SystemServiceEnum.Twain:
                                    await PrinterStatusService.UpdatePrinterStatus(PushDeviceStatusMessage.Values);
                                    break;
                            }
                        }
                        catch
                        {
                            //ignore
                        }

                    }

                    await Task.Delay(DELAY_TIME);


                }
            });
        }

        internal void TryAddPrinter(CloudPrinter c)
        {
            if (PushDeviceStatusMessage.TryGetValue(c.PrinterName, out var p))
            {
                AutoMapperConfig.Mapper.Map<CloudPrinter, PushDeviceStatusDto>(c, p);
            }
            else
            {
                var newPrinter = new PushDeviceStatusDto();
                AutoMapperConfig.Mapper.Map<CloudPrinter, PushDeviceStatusDto>(c, newPrinter);
                newPrinter.PrinterStatus = 0;
                newPrinter.IsInError = 1;
                PushDeviceStatusMessage.TryAdd(c.PrinterName, newPrinter);
            }
        }
    }
}
