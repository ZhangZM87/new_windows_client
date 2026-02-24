using NamedPipeWrapper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Attributes;
using System.Collections.Concurrent;
using System.Linq;

namespace NamedPipe;
[IgnoreClassLog]
public class PipeServer
{
    private readonly List<NamedPipeConnection<IMessage, IMessage>> _clients;
    private readonly NamedPipeServer<IMessage> _server;
    private static readonly ILog Log = LogManager.GetLogger(typeof(PipeServer));
    public event Action<IMessage> MessageHandler;
    public event Action<string> ClientDisconnected;
    private static readonly ConcurrentDictionary<string, int> clientNames = new();
    public PipeServer(string pipeName)
    {
        _server = new NamedPipeServer<IMessage>(pipeName);
        _clients = new List<NamedPipeConnection<IMessage, IMessage>>();

        _server.ClientConnected += conn =>
        {
            Log.Info($"Client {conn.Id} connected.");
            lock (_clients)
            {
                _clients.Add(conn);
            }
        };
        _server.ClientDisconnected += conn =>
        {
            Log.Error($"Client {conn.Id} disconnected.");
            lock (_clients)
            {
                _clients.Remove(conn);
            }
            var client = clientNames.FirstOrDefault(x => x.Value == conn.Id).Key;
            if (client != null)
            {
                ClientDisconnected?.Invoke(client);
            }

        };
        _server.ClientMessage += OnClientMessage;
    }

    public void Start()
    {
        _server.Start();
        Debug.WriteLine("Server started...");
    }

    public void Stop()
    {
        _server.Stop();
        Debug.WriteLine("Server stopped...");
    }

    private void OnClientMessage(NamedPipeConnection<IMessage, IMessage> connection, IMessage message)
    {
        try
        {
            var name = ((dynamic)message).Name;
            if (!string.IsNullOrEmpty(name))
            {
                var id = connection.Id;
                string clientName = name.ToString();
                clientNames.AddOrUpdate(clientName, _ => id, (_, oldId) => id);
            }
            Handler(message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }
    }

    private void Handler(IMessage message)
    {
        MessageHandler?.Invoke(message);
    }

    /// <summary>
    /// 发送消息到所有客户端，消息必须可序列化
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="data"></param>
    public void SendMessageToAllClients<T>(T data)
    {
        var message = new Message<T> { Name = PipeNames.PrinterService, Data = data };
        Log.Info($"发送所有消息 : {JsonConvert.SerializeObject(message)}");
        lock (_clients)
        {
            try
            {
                foreach (var client in _clients)
                {
                    // 将泛型消息转换为通用消息
                    var convertedMessage = message;
                    client.PushMessage(convertedMessage);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }
    }


    /// <summary>
    /// 发送消息到指定，消息必须可序列化
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="data"></param>
    public bool SendMessageByClientName<T>(string clientName, T data)
    {
        if (clientNames.TryGetValue(clientName, out var id))
        {

            lock (_clients)
            {
                var message = new Message<T> { Name = PipeNames.PrinterService, Data = data };
                Log.Info($"发送所有消息 : {JsonConvert.SerializeObject(message)}");
                try
                {
                    var client = _clients.FirstOrDefault(x => x.Id == id);
                    if (client != null)
                    {
                        client.PushMessage(message);
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"发送所有消息 : {JsonConvert.SerializeObject(message)} ex: {ex}");
                    Debug.WriteLine(ex);
                }
            }
        }
        return false;



    }
}