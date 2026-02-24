using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Autofac;
using log4net;
using log4net.Config;
using PrinterSmart.Config;
using PrinterSmart.Listener;
using PrinterSmart.Models;
using PrinterUtility.Config;
using PrinterUtility.Util;

namespace PrinterSmart;

/// <summary>
///     App.xaml 的交互逻辑
/// </summary>
public partial class App : Application
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(App));

    public static IContainer Container { get; private set; }
    private readonly Mutex _mutex = new(true, @"Global\PrinterSmart");
    /// <summary>
    ///     注册需要依赖注入的类
    /// </summary>
    protected async override void OnStartup(StartupEventArgs e)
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
        #region 全局异常捕获
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        DispatcherUnhandledException += App_DispatcherUnhandledException;
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

        #endregion

        Container = AutofacConfig.Register();
        Initializer.StartInit();
        #region todo test 打印队列新任务添加
        PrintJobAddListener.StartListener();
        await WaitPrintJobsListener.StartListening(true);
        #endregion

        //if (WindowsVersionUtil.IsWindows10() || WindowsVersionUtil.IsWindows11())
        //{
        //    Log.Info("操作系统 win10 。。。");

        //    #region todo test 打印队列新任务添加

        //    Task.Run(() => WinJobAddListener.StartListening(true));
        //    Task.Run(() => WaitPrintJobsListener.StartListening(true));

        //    #endregion
        //}
        //else
        //{
        //    // todo ，后续修改为删除已经暂停的任务，排除正在打印的
        //    var allPrintJobs = PausePrintListener.AllPrintJobs();
        //    foreach (var job in allPrintJobs) WinJobs.DeleteJob(int.Parse(job["JobId"].ToString()));
        //    Log.Info("操作系统 win 7 。。。");

        //    #region old 监听打印任务 / 任务添加

        //    Task.Run(() => PausePrintListener.StartListening(true));
        //    Task.Run(() => WaitPrintListener.StartListening(true));

        //    #endregion
        //}

        XmlConfigurator.Configure();
        // 获取命令行参数
        //var commandLineArgs = Environment.GetCommandLineArgs();
        // 如果有参数传递
        //if (commandLineArgs.Length > 1)
        //{
        //    // 第一个元素是程序路径，从第二个元素开始是传递的参数
        //    DeviceSn = commandLineArgs[1];
        //    ApiUrl = commandLineArgs[2];
        //}

        // Costura Fody打包为单exe文件
        Log.Info("Application started." + e.Args);
        Log.Info("Costura Fody打包为单exe文件");
        Log.Info("CurrentDirectory:" + AppDomain.CurrentDomain.BaseDirectory);
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        Log.Error("Unhandled exception: " + e.ExceptionObject);
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error("Dispatcher unhandled exception: " + e.Exception.Message);
        e.Handled = true;
    }

    private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
    {
        Log.Error("TaskScheduler unobserved exception: " + e.Exception.Message);
        e.SetObserved();
    }
}