using System;

namespace NamedPipe.Messages;
[Serializable]
public struct MqttServiceStatusMessage
{
    public bool IsConnected { get; set; }
}

public static class MqttServiceStatusMessages
{
    // 静态字段，重用消息实例
    public static readonly MqttServiceStatusMessage ConnectedMessage = new MqttServiceStatusMessage { IsConnected = true };
    public static readonly MqttServiceStatusMessage DisconnectedMessage = new MqttServiceStatusMessage { IsConnected = false };
}

