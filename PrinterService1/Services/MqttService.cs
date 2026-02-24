using Autofac;
using log4net;
using MQTTnet.Client;
using MQTTnet.Protocol;
using NamedPipe.Messages;
using PrinterCommon.Enum;
using PrinterService.Config;
using PrinterService.Listener;
using PrinterService.Tools;
using PrinterUtility.Mqtt;
using PrinterUtility.NetWork;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Tasks;

namespace PrinterService.Services;
[PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
internal class MqttService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(MqttService));

    private static MqttHelper _mqttHelper;
    public MqttHelper MqttHelper => _mqttHelper;


    public MqttService()
    {
        switch (SystemService.Service)
        {

            case SystemServiceEnum.Twain:
                break;
            case SystemServiceEnum.None:
            default:
                _ = this.Initialize();
                break;
        }

    }

    private static readonly PrinterJobsSyncListener SyncListener = AutofacConfig.Container.Resolve<PrinterJobsSyncListener>();
    private static readonly ConcurrentDictionary<string, MQTTnet.Protocol.MqttQualityOfServiceLevel> topices = new ConcurrentDictionary<string, MQTTnet.Protocol.MqttQualityOfServiceLevel>();
    public MqttHelper CreateMqttHelper()
    {
        var sn = Properties.Settings.Default.DeviceSn;
        var mac = MacAddress.GetDefaultMacAddress();
        var broker = Properties.Settings.Default.MqttBroker;
        var clientId = $"windows_{sn}{mac}";
        var username = $"username{sn}";
        var password = $"pwd_{sn}";
        var defaultMqttPort = Properties.Settings.Default.MqttPort;
        Log.Error($"mqtt: sn {sn} clientId{clientId} username{username} password {password} MqttPort{defaultMqttPort} mac{mac}");
        var mqttHelper = new MqttHelper(broker, defaultMqttPort, clientId, username, password);
        return mqttHelper;
    }

    private async Task OnConnected(MqttClientConnectedEventArgs args)
    {
        Debug.WriteLine("PrinterService mqtt 链接成功");
        Log.Info("PrinterService mqtt 链接成功");
        PipeServiceConfig.PipeService.SendMessageToAllClients(MqttServiceStatusMessages.ConnectedMessage);

        foreach (var listener in topices)
        {
            _ = _mqttHelper.SubscribeAsync(listener.Key, null, listener.Value);
        }
        await SyncListener.StartSyncJobs();
    }


    public async Task SubscribeAsync(string topic,
        Func<string, Task> topicHandler,
                MQTTnet.Protocol.MqttQualityOfServiceLevel qos =
            MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce
    )
    {
        topices.TryAdd(topic, qos);
        await _mqttHelper.SubscribeAsync(topic, topicHandler, qos);
    }

    private Task OnDisConnected(MqttClientDisconnectedEventArgs args)
    {
        if (_mqttHelper.IsConnected) return Task.CompletedTask;
        Debug.WriteLine("PrinterService mqtt 断开链接");
        Log.Info("PrinterService mqtt 断开链接");
        PipeServiceConfig.PipeService.SendMessageToAllClients(MqttServiceStatusMessages.DisconnectedMessage);
        return Task.CompletedTask;
    }

    public async Task Initialize()
    {
        try
        {
            _mqttHelper = CreateMqttHelper();
            await _mqttHelper.ConnectAsync(onConnected: OnConnected, onDisConnected: OnDisConnected);

            // mqtt 更新事件
            AutofacConfig.Container.Resolve<PrinterUpdateListener>().StartListener();
            // 初始化事件
            AutofacConfig.Container.Resolve<InitializeListener>().StartListener();
            // 重启事件
            AutofacConfig.Container.Resolve<RestartListener>().StartListener();

            AutofacConfig.Container.Resolve<ScheduledReboot>().StartListener();
            // 扫描文件
            AutofacConfig.Container.Resolve<MqttGetEventListener>().StartListener();

        }
        catch (Exception exception)
        {
            Log.Error($"MqttService Initialize 失败{exception} ");
        }
    }

    internal async Task UnsubscribeAsync(string v)
    {
        await _mqttHelper.UnsubscribeAsync(v);
    }

    internal async Task PublishAsync<T>(string topic, DefaultPayload<T> payload, MQTTnet.Protocol.MqttQualityOfServiceLevel qos =
            MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce)
    {
        await _mqttHelper.PublishAsync(topic, payload, qos);
    }
}