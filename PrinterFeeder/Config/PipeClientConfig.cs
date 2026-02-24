using Autofac;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using PrinterUtility.Config;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
namespace PrinterFeeder.Config;

internal class PipeClientConfig : IInitialize
{

    private static readonly ILog Log = LogManager.GetLogger(typeof(PipeClientConfig));
    public static PipeClient Client { get; private set; }

    //// todo 
    //static PipeClientConfig()
    //{
    //    Client = new PipeClient(PipeNames.TestService);
    //    Task.Run(() =>
    //    {
    //        var test = new PipeClientConfig();
    //        Client.MessageHandler += test.Client_MessageHandler;
    //        Client.WaitForConnection();
    //        Log.Info("链接至服务端。。。");
    //    });
    //}

    void IInitialize.Initialize()
    {
        Client = new PipeClient(PipeNames.PrinterService);
        Task.Run(() =>
        {
            Client.MessageHandler += Client_MessageHandler;
            Client.WaitForConnection();
            Client.SendMessage(PipeNames.PrinterFeeder, new PipeClienSettingMessage() { Name = PipeNames.PrinterFeeder });
            Log.Info("链接至服务端。。。");
        });
    }

    private void Client_MessageHandler(IMessage message)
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
                    if (App.Container?.TryResolve(handlerType, out var handler) != true) continue;
                    var handlerGenericArgument = interfaceType.GetGenericArguments()[0];

                    // 检查 handler 是否实现 IMessageHandler<messageType>
                    if (!handlerGenericArgument.IsAssignableFrom(messageType)) continue;
                    // 动态调用 Handle 方法 暂时需要公开方法，不能显示实现
                    var handleMethod = handler.GetType().GetMethod("Handle", new[] { handlerGenericArgument });
                    handleMethod?.Invoke(handler, new[] { data });
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                }
        }
    }

    int IOrder.Order()
    {
        return 0;
    }
}