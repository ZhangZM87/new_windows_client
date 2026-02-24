using Autofac;
using HandyControl.Tools;
using log4net;
using log4net.Config;
using Printer.Config;
using Printer.Library;
using Printer.Properties;
using Printer.Service;
using Printer.Tools;
using Printer.Updater;
using PrinterCommon.Constant;
using PrinterUtility.Config;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using WPFLocalizeExtension.Engine;
using WPFLocalizeExtension.Providers;

namespace Printer;

/// <summary>
///     App.xaml 的交互逻辑
/// </summary>
public partial class App : Application
{
    public static DispatcherTimer DTimer = new();
    private readonly ILog _log = LogManager.GetLogger(typeof(App));
    private readonly Mutex _mutex = new(true, @"Global\PrinterTools");

    public static IContainer Container { get; private set; }


    protected override void OnStartup(StartupEventArgs e)
    {
        // 配置 log4net
        XmlConfigurator.Configure(new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"log4net.config"));

        try
        {
            var sn = Printer.Properties.Settings.Default.DeviceSn;
        }
        catch (ConfigurationErrorsException ex)
        {
            _log.Error("配置文件损坏，尝试修复...");
            RecoverUserConfig(ex);
        }

        if (_mutex.WaitOne(TimeSpan.Zero, true) || Printer.Properties.Settings.Default.Restart || Printer.Properties.Settings.Default.ProfileCorrupted)
        {
            Printer.Properties.Settings.Default.ProfileCorrupted = false;
            Printer.Properties.Settings.Default.Restart = false;
            Printer.Properties.Settings.Default.Save();
            base.OnStartup(e);
            DeleteOpenLog();
        }
        else
        {
            CreateOpenLog();
            Current.Shutdown();
            return;
        }

        try
        {

            #region 全局异常捕获

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            #endregion

            Initializer.StartInit();
            _log.Info("Initializer.StartInit() started.");
            Container = AutofacConfig.Register();
            _log.Info("AutofacConfig.Register() started.");
            InitApplication();
            GlobalSurcharge.IsAutoStart = true;
            _log.Info("InitApplication started.");

            InitLang();

            //_log.Info("  InitLang(); started.");
            // 获取所有本地化资源的键

            // 创建并显示 MainWindow
            var main = new MainWindow();
            MainWindow = main;
            main.InitMainTask();
        }
        catch (System.IO.FileLoadException ex)
        {
            // 捕获并记录异常
            _log.Error($"startup ex 应用程序启动失败：文件加载失败 {ex}");
            MessageBox.Show("应用程序启动失败：文件加载失败。详细信息已记录。");

            // 退出应用程序
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            MessageBox.Show("应用程序启动失败：未知错误。");
            _log.Error($"startup ex {ex}");
            Application.Current.Shutdown();
        }
    }

    private void RecoverUserConfig(ConfigurationErrorsException ex)
    {
        string configFilePath = ((ConfigurationErrorsException)ex.InnerException)?.Filename;

        if (!string.IsNullOrEmpty(configFilePath) && File.Exists(configFilePath))
        {
            try
            {
                File.Delete(configFilePath);
                string appPath = Application.ResourceAssembly.Location;
                // 启动一个新的进程来运行当前应用程序
                Process.Start(appPath);
                _log.Info($"重新启动程序{appPath}");
                Application.Current.Shutdown();
            }
            catch (Exception deleteEx)
            {
                _log.Error("删除配置文件失败：" + deleteEx.Message);
            }
        }
    }

    private void InitLang()
    {
        var xml = new XmlConfig();
        var lang = xml.Read(SettingConstant.Lang);
        //var lang = Printer.Properties.Settings.Default.Lang;
        if (!string.IsNullOrEmpty(lang))
        {
            // 设置新的区域性
            WPFLocalizeExtension.Engine.LocalizeDictionary.Instance.Culture =
                System.Globalization.CultureInfo.GetCultureInfo(lang);
            ConfigHelper.Instance.SetLang(lang);
        }
        else
        {
            lang = "zh-CN";
            var culture = new System.Globalization.CultureInfo(lang);
            LocalizeDictionary.Instance.Culture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            ConfigHelper.Instance.SetLang(lang);
        }
        Settings.Default.Lang = lang;
        Settings.Default.Save();
        (LocalizeDictionary.Instance.DefaultProvider as ResxLocalizationProvider).SearchCultures =
                   new List<System.Globalization.CultureInfo>()
                   {
                    System.Globalization.CultureInfo.GetCultureInfo("zh-CN"),
                    System.Globalization.CultureInfo.GetCultureInfo("en"),
                    System.Globalization.CultureInfo.GetCultureInfo("fil-PH"),
                   };
        LocalizeDictionary.Instance.OutputMissingKeys = true;
        LocalizeDictionary.Instance.MissingKeyEvent += Instance_MissingKeyEvent;
        var xmlConfig = new XmlConfig();
        _ = xmlConfig.UpdateAll(SettingConstant.Lang, lang);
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
    protected override void OnExit(ExitEventArgs e)
    {
        try
        {
            if (_mutex.WaitOne(0)) // 仅检查是否可以获取锁
            {
                _mutex.ReleaseMutex();
                // todo 关闭一些程序
                AppServiceManager.StopRunApp();
            }
        }
        catch (ApplicationException)
        {
            // 处理未能释放互斥锁的情况
        }
        finally
        {
            _mutex.Dispose();
        }
        base.OnExit(e);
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
        _log.Error("TaskScheduler unobserved exception: " + e.Exception);
        //e.SetObserved();
    }

    private void CreateOpenLog()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var logPath = Path.Combine(localAppData, @"Printer", @"open.log");
        try
        {
            using var fs = new FileStream(logPath, FileMode.Create, FileAccess.Write);
            using var writer = new StreamWriter(fs);
            writer.WriteLine("open");
        }
        catch (Exception)
        {
            // ignored
        }
    }

    private void DeleteOpenLog()
    {
        try
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var logPath = Path.Combine(localAppData, @"Printer", @"open.log");
            if (File.Exists(logPath)) File.Delete(logPath);
        }
        catch (Exception)
        {
            // ignored
        }
    }


    private void InitApplication()
    {
        try
        {
            // 软件更新监听器 mqtt 不需要监听了
            switch (Printer.Properties.Settings.Default.API_URL)
            {
                case "http://api.jingzaowu.com":
                case "https://api.jingzaowu.com":
                    break;
                case "http://pc.iprinter.com.tw":
                case "https://pc.iprinter.com.tw":
                    //海外台湾需要启用更新监听
                    UpdateListener.Start();
                    break;
                default:
                    break;
            }


            var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
            if (baseDirectory != null)
            {
                var rootFolder = Path.Combine(baseDirectory, "public");
                if (!Directory.Exists(rootFolder)) Directory.CreateDirectory(rootFolder);
            }

            //设置定时任务
            DTimer.Interval = TimeSpan.FromMilliseconds(100);
            DTimer.Tick += (sender, e) => PrintWindowUtil.ClosePrintWindow();
            if (bool.TryParse(SettingService.Read(SettingConstant.OPERATION_QUEUE), out var operationQueue))
                if (!operationQueue)
                    DTimer.Start();


            //设置开机自动登录
            SetAutoLoginWindowSystem();
            //日志清理
            //LogCleaner.ClearStart();
        }
        catch (Exception ex)
        {
            _log.Error(ex);
            // ignored
        }
    }

    private void SetAutoLoginWindowSystem()
    {
        var autoPath = "AutoLogin.bat";
        // 创建一个新的ProcessStartInfo对象
        var startInfo = new ProcessStartInfo
        {
            // 设置要执行的文件路径
            FileName = autoPath,
            // 使用隐藏窗口执行
            CreateNoWindow = true,
            // 不将执行结果输出到控制台
            RedirectStandardOutput = true,
            // 不将执行错误输出到控制台
            RedirectStandardError = true,
            // 不显示窗口
            UseShellExecute = false
        };
        Process.Start(startInfo);
        _log.Info("设置用户自动登录操作系统");
    }
}