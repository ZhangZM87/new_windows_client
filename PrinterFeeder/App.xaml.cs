using Autofac;
using CustomControlLibrary.Library;
using HandyControl.Tools;
using log4net;
using PrinterFeeder.Config;
using PrinterUtility.Config;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using WPFLocalizeExtension.Engine;
using WPFLocalizeExtension.Providers;

namespace PrinterFeeder;

/// <summary>
///     App.xaml 的交互逻辑
/// </summary>
public sealed partial class App : Application
{
    private readonly ILog _log = LogManager.GetLogger(typeof(App));


    #region todo 依赖注入配置

    public static IContainer Container { get; private set; }

    #endregion

    private readonly Mutex _mutex = new(true, @"Global\PrinterFeeder");
    protected override void OnStartup(StartupEventArgs e)
    {
        if (_mutex.WaitOne(TimeSpan.Zero, true))
        {
        }
        else
        {
            Current.Shutdown();
            return;
        }
        #region 全局异常捕获

        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        DispatcherUnhandledException += App_DispatcherUnhandledException;
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

        #endregion
        Initializer.StartInit();
        base.OnStartup(e);

        // Costura Fody打包为单exe文件
        _log.Info("Application started." + e.Args);
        _log.Info("Costura Fody打包为单exe文件");
        _log.Info("CurrentDirectory:" + AppDomain.CurrentDomain.BaseDirectory);
        Container = AutofacConfig.Register();
        InitLang();
        var mainWindow = App.Container.Resolve<MainWindow>();
        this.MainWindow = mainWindow;
        mainWindow.Show();
    }



    private void InitLang()
    {

        var lang = PrinterFeeder.Properties.Settings.Default.Lang;
        if (!string.IsNullOrEmpty(lang))
        {
            // 设置新的区域性
            WPFLocalizeExtension.Engine.LocalizeDictionary.Instance.Culture =
                System.Globalization.CultureInfo.GetCultureInfo(lang);

            ConfigHelper.Instance.SetLang(lang);
        }
        else
        {
            var culture = new System.Globalization.CultureInfo("zh-CN");
            LocalizeDictionary.Instance.Culture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            ConfigHelper.Instance.SetLang("zh-CN");
        }

        (LocalizeDictionary.Instance.DefaultProvider as ResxLocalizationProvider).SearchCultures =
            new List<System.Globalization.CultureInfo>()
            {
                System.Globalization.CultureInfo.GetCultureInfo("zh-CN"),
                System.Globalization.CultureInfo.GetCultureInfo("en"),
            };
        LocalizeDictionary.Instance.OutputMissingKeys = true;
        LocalizeDictionary.Instance.MissingKeyEvent += Instance_MissingKeyEvent;
        //var localizedString = LangHelper.GetLocalizedString("Test");
    }
    private void Instance_MissingKeyEvent(object sender, MissingKeyEventArgs e)
    {
        // Test of FallbackBehavior.
        if (e.Key == "UndefinedKey")
            return;
        try
        {
            var value = LangHelper.GetLocalizedString(e.Key);
            e.MissingKeyResult = value;
        }
        catch (Exception ex)
        {
            _log.Error(ex);
        }


    }
    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        _log.Error("Unhandled exception: " + e.ExceptionObject);
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        _log.Error("Dispatcher unhandled exception: " + e.Exception.Message);
        e.Handled = true;
    }

    private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
    {
        _log.Error("TaskScheduler unobserved exception: " + e.Exception.Message);
        e.SetObserved();
    }

}