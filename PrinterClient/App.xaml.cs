using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using System.Xml;
using log4net;
using log4net.Config;

namespace PrinterClient
{
    /// <summary>
    ///     App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        private readonly Mutex _mutex = new(true, @"Global\PrinterClient");

        private static readonly ILog Log = LogManager.GetLogger(typeof(App));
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
            #region 全局异常捕获

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            #endregion

            XmlConfigurator.Configure();
            GenerateLog4netConfig();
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

        private static void GenerateLog4netConfig()
        {
            // 构造动态生成的 log4net 配置
            var configXml = @"
            <log4net>
		        <appender name=""RollingLogFileAppender"" type=""log4net.Appender.RollingFileAppender"">
			        <file type=""log4net.Util.PatternString"" value=""..\\logs\\client\""/>
			        <appendToFile value=""true""/>
			        <encoding value=""UTF-8"" />
			        <rollingStyle value=""Date""/>
			        <datePattern value=""yyyyMMdd'.log'""/>
			        <staticLogFileName value=""false"" />
			        <maxSizeRollBackups value=""7""/>
			        <layout type=""log4net.Layout.PatternLayout"">
				        <conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline""/>
			        </layout>
		        </appender>
		        <root>
			        <level value=""All""/>
			        <appender-ref ref=""RollingLogFileAppender""/>
		        </root>
	        </log4net>";

            var doc = new XmlDocument();
            doc.LoadXml(configXml);
            var logConfigElement = doc.DocumentElement;
            XmlConfigurator.Configure(logConfigElement);
        }
    }
}