using log4net;
using NamedPipe;
using NamedPipe.Messages;
using PrinterCommon.Attributes;
using PrinterCore.Core;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Services;
using System.Threading.Tasks;

namespace PrinterService.Listener;
[Components(ServiceLifetime.Singleton)]
internal class InitializeListener(MqttService mqttService) : IListener
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(InitializeListener));
    private readonly PipeServer _pipeService = PipeServiceConfig.PipeService;

    public async void StartListener()
    {
        await mqttService.SubscribeAsync(TopicHelper.Initialize, Initialize);
    }

    private Task Initialize(string arg)
    {
        _pipeService.SendMessageToAllClients(new InitializeMessage());
        Log.Info("远程控制设备初始化。。。");
        return Task.CompletedTask;
    }

    public async void StopListener()
    {
        await mqttService.UnsubscribeAsync(TopicHelper.Initialize);
    }
}