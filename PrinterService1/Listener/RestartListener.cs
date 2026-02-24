using NamedPipe;
using NamedPipe.Messages;
using PrinterCommon.Attributes;
using PrinterCore.Core;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Services;
using System.Threading.Tasks;
namespace PrinterService.Listener
{
    [Components(ServiceLifetime.Singleton)]
    internal class RestartListener(MqttService mqttService) : IListener
    {
        private readonly PipeServer _pipeService = PipeServiceConfig.PipeService;
        public async void StartListener()
        {
            await mqttService.SubscribeAsync(TopicHelper.Restart, SendRestartMessage);
        }

        private Task SendRestartMessage(string _)
        {
            _pipeService.SendMessageToAllClients(new RestartMessage());
            return Task.CompletedTask;
        }

        public async void StopListener()
        {
            await mqttService.UnsubscribeAsync(TopicHelper.Restart);
        }
    }
}
