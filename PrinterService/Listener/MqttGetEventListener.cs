using Autofac;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterCore.Core;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Services;
using PrinterService.Tools;
using System;
using System.Threading.Tasks;

namespace PrinterService.Listener
{
    [PrinterCommon.Attributes.Components]
    internal class MqttGetEventListener(MqttService mqttService) : IListener
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(MqttGetEventListener));
        private readonly RicohStatusListener ricohStatusListener = AutofacConfig.Container.Resolve<RicohStatusListener>();
        public async void StartListener()
        {
            var topic = TopicHelper.GetEvent;

            await mqttService.SubscribeAsync(topic, EventHandler);

        }

        private async Task EventHandler(string arg)
        {
            var message = JsonConvert.DeserializeObject<GetEventVo>(arg);

            switch (message.Event)
            {
                case "scanSubmit":
                    {
                        ScanDeviceService.Execute(message.Data);
                    }
                    break;
                case "jobCancel":
                    {
                        await PrintJobCancelService.CancelJob(message.Data);
                    }
                    break;
                case "unlock":
                    {
                        await LockService.Execute(message.Data);
                    }
                    break;
                case "enter_room":
                    {
                        try
                        {
                            var data = JsonConvert.DeserializeObject<EnterRoomMessage>(message.Data.ToString());
                            PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.PrinterVideo, data);
                        }
                        catch (Exception ex)
                        {
                            Log.Error(ex);
                        }
                    }
                    break;
                case "print_manager":
                    {
                        ricohStatusListener.Execute(message.Data);
                    }
                    break;
                case "reboot":
                    {
                        AutofacConfig.Container.Resolve<ScheduledReboot>().RebootSystem();
                    }
                    break;
                default:
                    break;
            }
        }

        public async void StopListener()
        {
            await mqttService.UnsubscribeAsync(TopicHelper.GetEvent);
        }
    }
}
