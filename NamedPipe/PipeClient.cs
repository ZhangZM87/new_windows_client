using NamedPipeWrapper;
using System;
using System.Diagnostics;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Attributes;

namespace NamedPipe;
[IgnoreClassLog]
public class PipeClient
{
    private readonly string _pipeName;
    private static readonly ILog Log = LogManager.GetLogger(typeof(PipeClient));
    private NamedPipeClient<IMessage> _client;
    public event Action<IMessage> MessageHandler;
    public event Action ClientConnectionEvent;
    public PipeClient(string pipeName)
    {
        _pipeName = pipeName;
        Start();
    }



    private void Client_Error(Exception exception)
    {
        Log.Error($"Server Error: {exception}");
        Stop();
        Start();
        WaitForConnection();
    }

    private void Start()
    {
        _client = new NamedPipeClient<IMessage>(_pipeName)
        {
            AutoReconnect = false
        };
        _client.ServerMessage += OnServerMessage;
        _client.Error += Client_Error;
        // 订阅断开连接事件
        _client.Disconnected += Client_Disconnected;
        Debug.WriteLine("Client started...");
    }

    private void Client_Disconnected(NamedPipeConnection<IMessage, IMessage> connection)
    {
        Log.Error($"Server disconnected: {connection.Id}");
        WaitForConnection();
    }

    public void WaitForConnection()
    {
        _client.Start();
        _client.WaitForConnection();
        Log.Info("Client started...");
        ClientConnectionEvent?.Invoke();
    }


    public void Stop()
    {
        _client.ServerMessage -= OnServerMessage;
        _client.Error -= Client_Error;
        _client.Disconnected -= Client_Disconnected;
        _client.Stop();
        Log.Info("Client stopped...");
    }

    public void SendMessage<T>(string clientName, T data)
    {
        var message = new Message<T> { Name = clientName, Data = data };
        _client.PushMessage(message);
    }

    private void OnServerMessage(NamedPipeConnection<IMessage, IMessage> connection, IMessage message)
    {
        try
        {
            Log.Info($"接收到消息 : {JsonConvert.SerializeObject(message)}");
            Handler(message);
        }
        catch (Exception ex)
        {
            Log.Error($"OnServerMessage {ex}");
            Debug.WriteLine(ex);
        }
    }


    private void Handler(IMessage message)
    {
        MessageHandler?.Invoke(message);
    }
}