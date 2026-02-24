using System;
using System.Threading.Tasks;
using System.Windows;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using HandyControl.Controls;
using HandyControl.Data;
using PrinterSmart.Db;
using PrinterSmart.Dialog;
using PrinterSmart.Dialog.Extend;
using PrinterSmart.Library;
using PrinterSmart.Listener;
using PrinterSmart.Message;
using PrinterSmart.Models;
using PrinterSmart.NamedPipe;
using PrinterSmart.Properties;
using PrinterSmart.ViewModel;
using PrinterUtility.Timers;

namespace PrinterSmart;

/// <summary>
///     MainWindow.xaml 的交互逻辑
/// </summary>
public partial class MainWindow
{
    private static readonly PipeClient Client = new("test");
    private readonly MessagePopup _messagePopup;
    private readonly MessagePopupViewModel _messagePopupViewModel;
    private readonly IMessenger _messenger;

    public MainWindow()
    {
        _messenger = App.Container?.Resolve<IMessenger>();
        _messagePopup = App.Container?.Resolve<MessagePopup>();
        _messagePopupViewModel = App.Container?.Resolve<MessagePopupViewModel>();
        InitializeComponent();
        InitializeTask();
        try
        {
            InitAsync();
            MySqLite.CreateDbTables();


            // Create a Person object to send

            Client.Start();

            #region old 监听打印任务 / 任务添加

            //Task.Run(() => PausePrintListener.StartListening(true));
            //Task.Run(() => WaitPrintListener.StartListening(true)); 

            #endregion
        }
        catch (Exception)
        {
            // ignored
        }
    }

    /// <summary>
    ///     初始化一些其他任务
    /// </summary>
    private void InitializeTask()
    {
        _messenger?.Register<SizeNotSupportedMessage>(this, Receive);
        var task = new DefaultTimer();
        task.Start(PrinterWatcher.Reset);
    }

    private void Receive(object recipient, SizeNotSupportedMessage message)
    {
        _messagePopupViewModel.Title = "温馨提示";
        _messagePopupViewModel.Message = message.Message;
        var messagePopup = _messagePopup;
        Application.Current.Dispatcher.Invoke(() =>
        {
            var notification = Notification
                .Show(messagePopup, ShowAnimation.Fade, true)
                .MoveCenter();

            if (messagePopup.DataContext is not MessagePopupViewModel view)
                return;

            void ViewOnChildWindowCancel(object o, EventArgs e)
            {
                notification.Close();
            }

            view.ChildWindowCancelInit(ViewOnChildWindowCancel);
        });
    }

    private async void InitAsync()
    {
        try
        {
            var xmlConfig = new XmlConfig();
            var deviceSn = xmlConfig.Read("DeviceSn");

            if (string.IsNullOrEmpty(deviceSn))
            {
                Growl.WarningGlobal("收银台：客户端未登录！请先进行登录");
                await Task.Delay(3000);
                // 退出应用程序
                Application.Current.Shutdown(); // 完全退出应用程序
                return;
            }

            Settings.Default.DeviceSn = deviceSn;
            Settings.Default.API_URL = xmlConfig.Read("API_URL");
            Settings.Default.DbFilePath = xmlConfig.Read("DbFilePath");
            Settings.Default.DeviceInfo = null;
            Settings.Default.Save();

            _ = DeviceInfo.GetDeviceInfo();
            Hide();
            WindowState = WindowState.Minimized;
            WindowManager.OpenIndexWindow();
        }
        catch (Exception ex)
        {
            Growl.ErrorGlobal($"发生错误：{ex.Message}");
        }
    }
}