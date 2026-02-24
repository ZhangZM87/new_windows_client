using Autofac;
using CustomControlLibrary.Library;
using HandyControl.Tools;
using log4net;
using log4net.Config;
using PrinterScan.Config;
using PrinterScan.Library;
using PrinterUtility.Config;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using WPFLocalizeExtension.Engine;
using WPFLocalizeExtension.Providers;

namespace PrinterScan;

/// <summary>
///     App.xaml 的交互逻辑
/// </summary>
public partial class App : Application
{
    private readonly ILog log = LogManager.GetLogger(typeof(App));

    public static IContainer Container { get; private set; }
    private readonly Mutex _mutex = new(true, @"Global\PrinterScan");
    protected override void OnStartup(StartupEventArgs e)
    {
        if (_mutex.WaitOne(TimeSpan.Zero, true))
        {
            base.OnStartup(e);
        }
        else
        {
            Current.Shutdown();
            return;
        }
        
        XmlConfigurator.Configure();
        Container = AutofacConfig.Register();
        ///// 订阅未捕获的异常事件
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        DispatcherUnhandledException += App_DispatcherUnhandledException;
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        // Costura Fody打包为单exe文件
        Exit += App_Exit;
        HideTaskbar();
        Initializer.StartInit();
        log.Info("Application started." + e.Args);
        InitLang();
        var main = App.Container.Resolve<MainWindow>();
        MainWindow = main;
        main.Show();
    }


    private void InitLang()
    {

        var lang = PrinterScan.Properties.Settings.Default.Lang;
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
            log.Error(ex);
        }


    }

    private void App_Exit(object sender, ExitEventArgs e)
    {
        ShowTaskbar();
        log.Info("应用程序即将退出！");
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        // 处理非UI线程未捕获的异常
        HandleException(e.ExceptionObject as Exception);
        log.Error(e.ExceptionObject.ToString());
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // 处理UI线程未捕获的异常
        HandleException(e.Exception);
        e.Handled = true; // 防止应用程序自动关闭
        log.Error(e.Exception.ToString());
    }

    private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
    {
        // 处理任务未观察到的异常
        HandleException(e.Exception);
        e.SetObserved(); // 防止应用程序崩溃
        log.Error(e.Exception.ToString());
    }

    private void HandleException(Exception ex)
    {
        if (ex != null)
            // 在这里处理异常，例如记录日志，显示消息，或者进行其他清理操作
            log.Error("应用程序遇到未处理的异常", ex);
        ShowTaskbar();
        // 强制退出应用程序
        Environment.Exit(1);
    }

    //隐藏任务栏
    private void HideTaskbar()
    {
        var taskbarHandle = NativeMethods.FindWindow("Shell_TrayWnd", null);
        if (taskbarHandle != 0) NativeMethods.ShowWindow(taskbarHandle, NativeMethods.SW_HIDE);
    }

    //显示任务栏
    private void ShowTaskbar()
    {
        var taskbarHandle = NativeMethods.FindWindow("Shell_TrayWnd", null);
        if (taskbarHandle != 0) NativeMethods.ShowWindow(taskbarHandle, NativeMethods.SW_SHOW);
    }
}