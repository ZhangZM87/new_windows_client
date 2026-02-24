using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using Printer.Db;
using Printer.Service;
using Printer.Services;
using Printer.View.Pages;
using Printer.ViewModel;
using PrinterCommon.Attributes;
using System;
using System.Linq;

namespace Printer.Config;

internal class AutofacConfig
{
    public static IContainer Register()
    {
        // 步骤 1：创建 ContainerBuilder
        var builder = new ContainerBuilder();
        builder.Register<IMessenger>((s, t) => StrongReferenceMessenger.Default).SingleInstance();
        builder.RegisterType<PendingPrintTaskNotificationViewModel>().SingleInstance();
        builder.RegisterType<QueueList>().SingleInstance();
        builder.RegisterType<SettingList>();
        builder.Register<LocalPrinterService>((_, _) => new LocalPrinterService(App.Container.ResolveNamed<IFreeSql>("PrinterDb")));
        builder.Register<CloudPrinterService>((_, _) => new CloudPrinterService(App.Container.ResolveNamed<IFreeSql>("PrinterDb")));
        builder.RegisterType<PrinterList>().SingleInstance();
        builder.RegisterType<PrinterListViewModel>().SingleInstance();
        builder.RegisterType<ExceptionRecordPage>();
        builder.RegisterType<ExceptionRecordPageViewModel>();
        builder.Register<PrinterQueueService>((_, _) => new PrinterQueueService(App.Container.ResolveNamed<IFreeSql>("PrinterDb")));
        builder.Register<ExceptionRecordService>((_, _) => new ExceptionRecordService(App.Container.ResolveNamed<IFreeSql>("PrinterDb")));
        builder.Register<SettingService>((_, _) => new SettingService(App.Container.ResolveNamed<IFreeSql>("PrinterDb")));


        builder.Register((_, _) =>
            new PrinterJobService(App.Container.ResolveNamed<IFreeSql>("PrinterDb")));

        builder.Register((_, _) =>
    new PrintWinJobService(App.Container.ResolveNamed<IFreeSql>("PrinterDb")));
        builder.Register(_ =>
            SqlLiteDbContext.PrinterDb).Named<IFreeSql>("PrinterDb").SingleInstance();
        builder.Register(_ =>
            SqlLiteDbContext.QueueDb).Named<IFreeSql>("QueueDb").SingleInstance();

        // 使用并行处理和缓存机制来优化性能
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        var typesWithAttribute = assemblies.AsParallel() // 并行处理
            .SelectMany(a => a.GetTypes())
            .Where(t => t.IsDefined(typeof(ComponentsAttribute), false))
            .ToArray();  // 缓存所有符合条件的类型

        foreach (var type in typesWithAttribute)
        {
            // 获取 ComponentsAttribute 属性
            var attr = (ComponentsAttribute)Attribute.GetCustomAttribute(type, typeof(ComponentsAttribute));

            // 根据 ComponentsAttribute 中的生命周期选择注册方式
            var registration = builder.RegisterType(type).AsSelf(); // 预先设置注册类型

            switch (attr.Lifetime)
            {
                case ServiceLifetime.Singleton:
                    registration.SingleInstance();
                    break;

                case ServiceLifetime.Transient:
                    registration.InstancePerDependency();
                    break;

                case ServiceLifetime.Scoped:
                    registration.InstancePerLifetimeScope();
                    break;

                case ServiceLifetime.InstancePerMatchingLifetimeScope:
                    registration.InstancePerMatchingLifetimeScope("myScope");
                    break;

                default:
                    break;
            }
        }

        // 步骤 3：构建容器
        return builder.Build();
    }
}