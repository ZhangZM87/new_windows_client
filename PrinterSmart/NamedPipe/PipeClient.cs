using Autofac;
using NamedPipe;
using NamedPipeWrapper;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
namespace PrinterSmart.NamedPipe;

public class PipeClient
{
    private readonly NamedPipeClient<IMessage> _client;

    public PipeClient(string pipeName)
    {
        _client = new NamedPipeClient<IMessage>(pipeName);
        _client.ServerMessage += OnServerMessage;
    }

    public void Start()
    {
        _client.Start();
        Debug.WriteLine("Client started...");
    }

    public void Stop()
    {
        _client.Stop();
        Debug.WriteLine("Client stopped...");
    }

    public void SendMessage<T>(T data, string type)
    {
        var message = new Message<T> { Data = data };
        _client.PushMessage(message);
    }

    private void OnServerMessage(NamedPipeConnection<IMessage, IMessage> connection, IMessage message)
    {
        try
        {
            Handler(message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }
    }


    private void Handler(IMessage message)
    {
        var data = ((dynamic)message).Data;
        var messageType = data.GetType(); // 获取实际类型

        // 获取实现了 IMessageHandler<T> 的所有类型
        var handlerTypes = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.GetInterfaces().Any(i =>
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMessageHandler<>)))
            .ToList();

        foreach (var handlerType in handlerTypes)
        {
            // 找到实现的 IMessageHandler<T> 接口
            var interfaceTypes = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMessageHandler<>))
                .ToList();

            foreach (var interfaceType in interfaceTypes)
                try
                {
                    // 尝试解析处理器
                    if (App.Container?.TryResolve(handlerType, out var handler) == true)
                    {
                        var handlerGenericArgument = interfaceType.GetGenericArguments()[0];

                        // 检查 handler 是否实现 IMessageHandler<messageType>
                        if (handlerGenericArgument.IsAssignableFrom(messageType))
                        {
                            // 动态调用 Handle 方法
                            var handleMethod = handler.GetType().GetMethod("Handle", new[] { handlerGenericArgument });
                            handleMethod?.Invoke(handler, new[] { data });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                }
        }
    }
}