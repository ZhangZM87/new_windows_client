using Autofac;
using NamedPipe;
using PrinterUtility.Config;
using PrinterUtility.Util;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace PrinterService.Config;

internal class PipeServiceConfig : IInitialize
{
    public static PipeServer PipeService { get; private set; }

    void IInitialize.Initialize()
    {
        PipeService = new PipeServer(PipeNames.PrinterService);
        PipeService.MessageHandler += Client_MessageHandler;
        PipeService.ClientDisconnected += PipeService_ClientDisconnected;
        PipeService.Start();

        //Task.Run(async () =>
        //{
        //    while (true)
        //    {
        //        /// todo test
        //        await Task.Delay(10000);

        //        PipeServiceConfig.PipeService.SendMessageToAllClients(new RestartMessage());
        //    }
        //});

    }

    private void PipeService_ClientDisconnected(string obj)
    {
        ShowTaskbar();
    }
    //显示任务栏
    private void ShowTaskbar()
    {
        NativeWindowMethods.ShowTaskbar();
    }
    int IOrder.Order()
    {
        return 1;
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
                    if (AutofacConfig.Container?.TryResolve(handlerType, out var handler) != true) continue;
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

}