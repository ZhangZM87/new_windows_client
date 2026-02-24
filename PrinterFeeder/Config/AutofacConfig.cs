using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.View.Pages;
using CustomControlLibrary.ViewModel;
using log4net;
using PrinterCommon.Attributes;
using PrinterCommon.Enum;
using PrinterCommon.Models.Dto;
using PrinterFeeder.Dialog;
using PrinterFeeder.Library;
using PrinterFeeder.Properties;
using PrinterFeeder.Service;
using PrinterFeeder.ViewModel;
using Scaner;
using System;
using System.Collections.Generic;
using System.Linq;
using CampusPassPage = PrinterFeeder.Views.CampusPassPage;
using CampusPassViewModel = PrinterFeeder.ViewModel.CampusPassViewModel;


namespace PrinterFeeder.Config;

internal class AutofacConfig
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(AutofacConfig));
    public static IContainer Register()
    {
        // 步骤 1：创建 ContainerBuilder
        var builder = new ContainerBuilder();

        // 步骤 2：注册组件
        builder.Register((c, p) => GetScan()).InstancePerDependency();
        //builder.RegisterType<TwainScanner>().Named<IScan>("TwainScan");
        builder.Register<IMessenger>((c, p) => new WeakReferenceMessenger()).SingleInstance();
        builder.Register((s, t) => new CopyPreviewPage()).As<CopyPreviewPage>()
            .Named<CopyPreviewPage>("scan").SingleInstance();

        builder.Register((s, t) => new CopyPreviewPage("feeder")).As<CopyPreviewPage>()
            .Named<CopyPreviewPage>("feeder").SingleInstance();

        builder.RegisterType<FeederPopup>().InstancePerDependency();
        builder.RegisterType<SecondWindow>();
        builder.RegisterType<CampusPassViewModel>();
        builder.RegisterType<CampusPassPage>();
        builder.RegisterType<CampusPassService>().SingleInstance();
        builder.RegisterType<MainWindow>().SingleInstance();
        builder.RegisterType<MainWindowViewModel>().SingleInstance();
        builder.RegisterType<PhotoItemPage>();
        builder.RegisterType<PhotoItemPageViewModel>();
        builder.RegisterType<TipsImagePage>().SingleInstance();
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

    // todo 后续加入依赖注入
    private static IScan GetScan()
    {
        try
        {
            var sourceIndex = Settings.Default.SourceIndex;
            var defaultResolution = Settings.Default.Resolution;

            var xmlConfig = new XmlConfig();
            var read = xmlConfig.Read<List<Scanner>>("Scanners");
            var deviceName = string.Empty;
            var driver = ScanDriver.Wia;
            if (read.Any())
            {
                var scanner = read.FirstOrDefault(x => x.Id.ToString() == sourceIndex);
                if (scanner != null)
                {
                    deviceName = scanner.Name;
                    driver = scanner.Driver;
                    if (driver == ScanDriver.Twain)
                    {
                        Settings.Default.TwainDriver = true;
                    }
                    else
                    {
                        Settings.Default.TwainDriver = false;
                    }
                    Settings.Default.Save();
                }
            }
            if (string.IsNullOrEmpty(defaultResolution) || !int.TryParse(defaultResolution, out var resolution))
            {
                defaultResolution = "300";
            }

            if (Settings.Default.TwainDriver)
            {
                return new NTwainScanner(defaultResolution, deviceName);
            }

            return new Naps2Scanner(defaultResolution, deviceName, driver);
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }
        return new Naps2Scanner("100");
    }
}