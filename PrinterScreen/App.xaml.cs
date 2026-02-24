using Autofac;
using CustomControlLibrary.Util;
using log4net;
using log4net.Config;
using PrinterScreen.Config;
using PrinterUtility.Config;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace PrinterScreen
{
    /// <summary>
    ///     App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        private readonly ILog log = LogManager.GetLogger(typeof(App));

        public static IContainer Container { get; private set; }

        private readonly Mutex _mutex = new(true, @"Global\PrinterScreen");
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
            #region 全局异常捕获

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            #endregion
            Initializer.StartInit();
            Container = AutofacConfig.Register();
            var mainWindow = Container.Resolve<MainWindow>();
            this.MainWindow = mainWindow;
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            //NativeWindowMethods.ShowTaskbar();
            base.OnExit(e);
        }


        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            log.Error("Unhandled exception: " + e.ExceptionObject);
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            log.Error("Dispatcher unhandled exception: " + e.Exception.Message);
            e.Handled = true;
        }

        private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            log.Error("TaskScheduler unobserved exception: " + e.Exception.Message);
            e.SetObserved();
        }
    }
}