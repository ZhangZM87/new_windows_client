using NamedPipe;
using NamedPipe.Messages;
using PrinterCommon.Attributes;
using PrinterCore.Core;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Services;
using System.Threading.Tasks;
namespace PrinterService.Listener;

/// <summary>
///  远程云端更新事件
/// </summary>

[Components(ServiceLifetime.Singleton)]
internal class PrinterUpdateListener(MqttService mqttService) : IListener
{
    private readonly PipeServer _pipeService = PipeServiceConfig.PipeService;


    public async void StartListener()
    {
        await mqttService.SubscribeAsync(TopicHelper.UpdateTopic, SendUpdateMessage);
    }

    private Task SendUpdateMessage(string _)
    {
        _pipeService.SendMessageToAllClients(new UpdateMessage());
        return Task.CompletedTask;
    }

    public async void StopListener()
    {
        await mqttService.UnsubscribeAsync(TopicHelper.UpdateTopic);
    }
}