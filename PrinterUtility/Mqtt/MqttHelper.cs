using log4net;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Packets;
using Newtonsoft.Json;
using Polly;
using Polly.Retry;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PrinterUtility.Mqtt;

public class MqttHelper
{
    private readonly IMqttClient _mqttClient;
    private readonly MqttClientOptions _mqttOptions;

    /// <summary>
    ///     重试策略
    /// </summary>
    //private readonly AsyncRetryPolicy _retryPolicy;

    private static readonly ILog Log = LogManager.GetLogger(typeof(MqttHelper));

    private readonly ConcurrentDictionary<string, Func<string, Task>> _topicHandlers = new();

    public bool IsConnected => _mqttClient.IsConnected;
    /// <summary>
    /// 重试策略 5 秒一次
    /// </summary>
    private readonly AsyncRetryPolicy _retryPolicy = Policy
        .Handle<Exception>()
        .WaitAndRetryForeverAsync(_ =>
            TimeSpan.FromSeconds(5) // 每 5 秒重试一次
        );

    /// <summary>
    ///     构造函数，用于初始化 MQTT 客户端配置。
    /// </summary>
    /// <param name="broker">MQTT 代理地址</param>
    /// <param name="port">MQTT 代理端口，通常为 1883</param>
    /// <param name="clientId">MQTT 客户端 ID</param>
    /// <param name="username">（可选）用户名</param>
    /// <param name="password">（可选）密码</param>
    public MqttHelper(
        string broker,
        int port,
        string clientId,
        string username = null,
        string password = null
    )
    {
        var factory = new MqttFactory();
        _mqttClient = factory.CreateMqttClient();

        // 设置 MQTT 客户端选项
        var optionsBuilder = new MqttClientOptionsBuilder()
            .WithClientId(clientId) // 设置客户端 ID
            .WithKeepAlivePeriod(TimeSpan.FromSeconds(30))
            .WithTcpServer(broker, port) // 设置代理地址和端口
            .WithWillRetain(true) // 消息保留
            .WithSessionExpiryInterval(60 * 60 * 24) // 会话过期间隔
            .WithWillQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce)
            .WithCleanSession(false); // 开启清理会话

        // 如果提供了用户名和密码，设置认证信息
        if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            optionsBuilder.WithCredentials(username, password);

        _mqttOptions = optionsBuilder.Build(); // 构建选项对象

    }

    /// <summary>
    ///     连接到 MQTT 服务器
    /// </summary>
    public async Task ConnectAsync(
        CancellationToken cancellationToken = default,
        Func<MqttClientConnectedEventArgs, Task> onConnected = null,
        Func<MqttClientDisconnectedEventArgs, Task> onDisConnected = null
    )
    {
        if (onConnected != null)
            _mqttClient.ConnectedAsync += onConnected;

        if (onDisConnected != null)
            _mqttClient.DisconnectedAsync += onDisConnected;

        _mqttClient.DisconnectedAsync += MqttClientOnDisconnectedAsync;
        // 注册消息接收的处理事件
        _mqttClient.ApplicationMessageReceivedAsync += OnDefaultMessageReceived;

        // 使用 Polly 重试策略执行连接操作
        await _retryPolicy.ExecuteAsync(async () =>
        {
            // 如果未连接，尝试连接到 MQTT 服务器
            if (!_mqttClient.IsConnected)
            {
                await _mqttClient.ConnectAsync(_mqttOptions, cancellationToken);
                Debug.WriteLine("MQTT 客户端已连接");
                Log.Info($"MQTT 已连接服务端 客户端id {_mqttClient.Options.ClientId}");
            }
        });
    }

    private async Task MqttClientOnDisconnectedAsync(MqttClientDisconnectedEventArgs arg)
    {
        try
        {
            //防止重新连接频率过高
            await Task.Delay(1000);
            await _mqttClient.ConnectAsync(_mqttOptions);
            Console.WriteLine("Reconnected to broker.");
            Log.Info("Reconnected to broker.");
        }
        catch (Exception ex)
        {
            Log.Error($"Failed to reconnect: {ex.Message}");
        }
    }

    /// <summary>
    ///     取消订阅
    /// </summary>
    /// <param name="topic"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task UnsubscribeAsync(string topic, CancellationToken cancellationToken = default)
    {
        await _mqttClient.UnsubscribeAsync(topic, cancellationToken);
        _topicHandlers.TryRemove(topic, out _);
        Debug.WriteLine($"已取消订阅主题: {topic}");
        Log.Info($"已取消订阅主题: {topic}");
    }

    /// <summary>
    ///     发布消息到指定主题
    /// </summary>
    /// <param name="topic">要发布的主题</param>
    /// <param name="payload"></param>
    /// <param name="qos"></param>
    /// <param name="cancellationToken"></param>
    public async Task PublishAsync<T>(
        string topic,
        Payload<T> payload,
        MQTTnet.Protocol.MqttQualityOfServiceLevel qos =
            MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce,
        CancellationToken cancellationToken = default
    )
    {
        if (_mqttClient.IsConnected)
        {
            var data = JsonConvert.SerializeObject(payload);
            var mqttMessage = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithQualityOfServiceLevel(qos)
                .WithPayload(data)
                .Build();
            await _mqttClient.PublishAsync(mqttMessage, cancellationToken);
            //Debug.WriteLine($"消息已发布: {topic} -> {data}");
            Log.Info($"消息已发布: {topic} -> {data}");
        }
        else
        {
            Log.Error("MQTT 客户端未连接。");
            Debug.WriteLine("MQTT 客户端未连接。");
        }
    }

    /// <summary>
    ///     订阅指定主题，并检查是否成功
    /// </summary>
    /// <param name="topic">要订阅的主题</param>
    /// <param name="topicHandler"></param>
    /// <param name="qos"></param>
    /// <param name="cancellationToken">取消令牌，允许任务取消</param>
    /// <returns>异步任务</returns>
    public async Task SubscribeAsync(
        string topic,
        Func<string, Task> topicHandler,
                MQTTnet.Protocol.MqttQualityOfServiceLevel qos =
            MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce,
        CancellationToken cancellationToken = default
    )
    {
        // 先注册事件处理程序，重启后马上就能执行
        _topicHandlers.TryAdd(topic, topicHandler);
        // 订阅主题，设置 QoS 为 2
        var topicFilter = new MqttTopicFilter
        {
            Topic = topic,  // 你想订阅的主题
            QualityOfServiceLevel = qos  // QoS 2
        };
        // 构建订阅选项
        var subscribeOptions = new MqttClientSubscribeOptionsBuilder()
            .WithTopicFilter(topicFilter)
            .Build();

        await _retryPolicy.ExecuteAsync(async () =>
        {
            // 发送订阅请求并获取订阅结果
            var mqttClientSubscribeResult = await _mqttClient.SubscribeAsync(
                subscribeOptions,
                cancellationToken
            );



            // 查找与当前主题相关的订阅结果
            var result = mqttClientSubscribeResult.Items.FirstOrDefault(x =>
                x.TopicFilter.Topic == topic
            );

            // 检查结果是否成功订阅
            if (
                result is
                {
                    ResultCode: MqttClientSubscribeResultCode.GrantedQoS0
                        or MqttClientSubscribeResultCode.GrantedQoS1
                        or MqttClientSubscribeResultCode.GrantedQoS2
                }
            )
            {
                Debug.WriteLine($"已成功订阅主题: {topic}，QoS: {result.ResultCode}");
                Log.Info($"已成功订阅主题: {topic}，QoS: {result.ResultCode}");
            }
            else
            {
                Debug.WriteLine($"订阅失败: {topic}，错误代码: {result?.ResultCode}");
                Log.Error($"订阅失败: {topic}，错误代码: {result?.ResultCode}");
            }
        });
    }

    /// <summary>
    ///     当接收到 MQTT 消息时触发
    /// </summary>
    private Task OnDefaultMessageReceived(MqttApplicationMessageReceivedEventArgs e)
    {
        var topic = e.ApplicationMessage.Topic;
        var qos = e.ApplicationMessage.QualityOfServiceLevel;
        Log.Info($"MqttReceive 接收到消息: {topic} qos {qos}");
        if (!_topicHandlers.TryGetValue(topic, out var handler))
        {
            Log.Warn($"未找到{topic}处理方式===》全部订阅{string.Join(", ", _topicHandlers.Keys)}");
            return Task.CompletedTask;
        }
        var message = string.Empty;
        if (e.ApplicationMessage.PayloadSegment.Array != null)
        {
            message = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment.Array);
        }
        Log.Info($"MqttReceive Data: {message}");
        handler?.Invoke(message);
        return Task.CompletedTask;
    }
}
