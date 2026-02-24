using Autofac;
using PrinterCommon.Attributes;
using PrinterService.Listener;
using PrinterService.Properties;
using PrinterService.Services;
using PrinterUtility.Config;
using PrinterUtility.Db;
using System;
using System.Linq;
using System.Reflection;

namespace PrinterService.Config;

internal class AutofacConfig
    : IInitialize
{
    public static IContainer Container { get; private set; }

    public int Order()
    {
        return 1;
    }

    public void Initialize()
    {
        Container = Register();
    }

    public static IContainer Register()
    {
        var printerDbPath = Settings.Default.DbFilePath;
        var queueDbPath = printerDbPath.Replace("PrinterDb.db", "QueueDb.db");

        // 步骤 1：创建 ContainerBuilder
        var builder = new ContainerBuilder();
        builder.Register(_ =>
            SqlLiteDbContextUtil.InitializeDatabase(printerDbPath)).Named<IFreeSql>("PrinterDb").SingleInstance();
        builder.Register(_ =>
            SqlLiteDbContextUtil.InitializeDatabase(queueDbPath)).Named<IFreeSql>("QueueDb").SingleInstance();
        builder.Register(_ =>
        {
            var freeSql = Container?.ResolveNamed<IFreeSql>("PrinterDb");
            return new PrinterJobService(freeSql);
        });

        builder.Register(_ =>
        {
            var freeSql = Container?.ResolveNamed<IFreeSql>("PrinterDb");
            return new CloudPrinterService(freeSql);
        });

        builder.Register(_ =>
        {
            var freeSql = Container?.ResolveNamed<IFreeSql>("PrinterDb");
            return new PrintWinJobService(freeSql);
        });

        builder.Register(_ =>
        {
            var freeSql = Container?.ResolveNamed<IFreeSql>("PrinterDb");
            return new PrinterQueueService(freeSql);
        });

        builder.Register(_ =>
        {
            var freeSql = Container?.ResolveNamed<IFreeSql>("PrinterDb");
            return new SettingsService(freeSql);
        });


        builder.Register(_ =>
        {
            var freeSql = Container?.ResolveNamed<IFreeSql>("PrinterDb");
            return new OrderVideoService(freeSql);
        });

        builder.RegisterType<PrintJobStatusChangeListener>().SingleInstance();
        builder.RegisterType<LocalPrinterService>().SingleInstance();
        builder.RegisterType<NewWaitOrderListener>().SingleInstance();
        //builder.Register<MqttHelper>((_, _) =>
        //{
        //    var mqttConfig = Container.Resolve<MqttService>();
        //    _ = mqttConfig.Initialize();
        //    return mqttConfig.MqttHelper;
        //}).SingleInstance();

        builder.RegisterType<NewPrintJobRemoveListener>().SingleInstance();
        builder.RegisterType<LangService>();
      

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