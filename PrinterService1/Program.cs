using Autofac;
using log4net;
using PrinterService.Config;
using PrinterService.Listener;
using PrinterService.Services;
using PrinterService.Tools;
using PrinterUtility.Config;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace PrinterService;

internal static class Program
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Program));
    private const bool LISTENING = true;

    private static readonly Mutex Mutex = new(true, @"Global\PrinterService");
    private static async Task Main()
    {
        if (!Mutex.WaitOne(TimeSpan.Zero, true))
        {
            return;
        }
        // 注册全局异常处理
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        // 注册全局 Task 异常捕获（通常在程序启动时调用）
        TaskScheduler.UnobservedTaskException += (sender, e) =>
        {
            Log.Error(e.Exception);
            e.SetObserved(); // 标记为已处理，避免进程崩溃
        };

        //定时重启的代码
        Initializer.StartInit();
        Log.Error("PrinterService Initializer.StartInit...");
        AutofacConfig.Container.Resolve<ScheduledReboot>().ScheduleReboot();


        await Task.Run(Function);
    }

    // 非托管线程异常
    private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            Log.Error(ex);
        }
    }

    private static async Task Function()
    {
        Debug.WriteLine("命令行应用已启动。");
        await Task.Run(StartThread);
        await Task.Delay(-1);
    }



    private static void StartThread()
    {
        Log.Info("StartThread:" + DateTime.Now);
        Log.Info("CurrentDirectory:" + AppDomain.CurrentDomain.BaseDirectory);
        // 任务 添加 移除
        Task.Run(() => AutofacConfig.Container.Resolve<NewPrintJobRemoveListener>().StartListener());
        // 保持 客户端连接
        //Task.Run(() => AutofacConfig.Container.Resolve<Services.PrinterService>().StartListener());
        // 获取打印机状态
        Task.Run(() => AutofacConfig.Container.Resolve<DeviceStatusListener>().StartListener());
        // 推送打印机状态
        Task.Run(() => AutofacConfig.Container.Resolve<PushPrinterStatusListener>().StartListener());

        switch (SystemService.Service)
        {
            case PrinterCommon.Enum.SystemServiceEnum.None:
                //mqtt 新订单
                Task.Run(() => AutofacConfig.Container.Resolve<NewWaitOrderListener>().StartListener());
                break;
            case PrinterCommon.Enum.SystemServiceEnum.Twain:
                break;
        }

        // 订单打印
        Task.Run(() => WaitOrderListener.StartListening(LISTENING));

        //Task.Run(() =>
        //{
        //    var printJobRemoveListener = AutofacConfig.Container.Resolve<PrintJobRemoveListener>();

        //    printJobRemoveListener.StartListener();
        //});

        Task.Run(() => QueueListener.StartListening(LISTENING));
        //log.Info($"===GetMibInfosEvent end===");
    }


}