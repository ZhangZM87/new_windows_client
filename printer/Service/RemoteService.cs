using Autofac;
using HandyControl.Controls;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Printer.Library;
using Printer.Services;
using Printer.ViewModel;
using PrinterUtility.Util;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
namespace Printer.Service
{
    [PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
    internal class RemoteService : IMessageHandler<InitializeMessage>, IMessageHandler<RestartMessage>
    {

        private readonly ILog Log = LogManager.GetLogger(typeof(RemoteService));

        private readonly PrinterJobService _printerJobService =
            App.Container.Resolve<PrinterJobService>();
        private readonly PrinterQueueService _printerQueueService =
            App.Container.Resolve<PrinterQueueService>();

        private readonly PendingPrintTaskNotificationViewModel _pendingPrintTaskNotificationViewModel =
            App.Container.Resolve<PendingPrintTaskNotificationViewModel>();
        private readonly PrintWinJobService printWinJobService =
             App.Container.Resolve<PrintWinJobService>();
        private readonly ExceptionRecordService exceptionRecordService =
            App.Container.Resolve<ExceptionRecordService>();
        public async Task InitializeService()
        {
            try
            {
                // 初始化数据库，
                // 重启service
                //清理打印机状态
                //重置整个服务 回到初始化状态
                // 异步初始化服务
                await Task.WhenAll(
                    _printerJobService.Initialize(),
                    _printerQueueService.Initialize(),
                    _pendingPrintTaskNotificationViewModel.Clear(),
                    printWinJobService.Clear(false),
                    exceptionRecordService.Clear(false)
                );
                ProcessUtil.KellProcess("PrinterService.exe");
                ProcessUtil.KellProcess("PrinterService");
                await Task.Delay(1000);
                PrinterServiceStart.InitTask();
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    Growl.Info(LangHelper.GetLocalizedString("InitializationServiceCompleted"));
                });
            }
            catch (Exception ex)
            {
                Growl.Warning(LangHelper.GetLocalizedString("InitializationServiceErr"));
                Log.Error($"初始化服务失败，异常{ex.Message}");
            }

        }

        public void Handle(InitializeMessage message)
        {
            _ = InitializeService();
        }

        private void RestartApplication()
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    Printer.Properties.Settings.Default.Restart = true;
                    Printer.Properties.Settings.Default.Save();
                    // 获取当前应用程序的可执行文件路径
                    string appPath = Application.ResourceAssembly.Location;
                    // 启动一个新的进程来运行当前应用程序
                    Process.Start(appPath);
                    Log.Info($"重启中。。。 应用程序位置{appPath}");
                    Application.Current.Shutdown();

                }
                catch (Exception ex)
                {
                    Log.Error($"重启应用程序时发生错误: {ex.Message}");
                }
            });


        }

        public void Handle(RestartMessage message)
        {
            RestartApplication();
        }

    }
}
