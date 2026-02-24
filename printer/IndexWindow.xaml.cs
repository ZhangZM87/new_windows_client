using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using HandyControl.Controls;
using log4net;
using Microsoft.Win32;
using Printer.Components;
using Printer.Dialog;
using Printer.Event;
using Printer.Library;
using Printer.Message;
using Printer.Service;
using Printer.Tools;
using Printer.Users;
using Printer.View.Pages;
using Printer.ViewModel;
using PrinterCommon.Attributes;
using PrinterCommon.Models.Vo;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Settings = Printer.Properties.Settings;
using Window = System.Windows.Window;

namespace Printer;

/// <summary>
///     Index.xaml 的交互逻辑
/// </summary>
[Components(ServiceLifetime.Singleton)]
public partial class Index : Window
{

    private readonly ILog _log = LogManager.GetLogger(typeof(Index));
    private HandyControl.Controls.Dialog _dialog;
    private PwdWindow _pwdWindow;
    private VoicePlugin _voicePlugin;
    private string _windowName = "QueueList";

    private readonly IndexViewModel _viewModel = App.Container.Resolve<IndexViewModel>();

    private readonly IMessenger _messenger = App.Container.Resolve<IMessenger>();

    private CancellationTokenSource cts = new CancellationTokenSource();
    public Index()
    {
        InitializeComponent();
        //this.btn_Min.Click += Btn_Min_Click;
        btn_Max.Click += Btn_Max_Click;
        btn_Close.Click += Btn_Close_Click;
        InitAsync();
        DataContext = _viewModel;
        this.Loaded += Index_Loaded;
        _messenger.Register<NotifyIconMessage>(this, (s, e) =>
        {
            notifyIcon.Visibility = Visibility.Collapsed;
        });
    }


    private void Index_Loaded(object sender, RoutedEventArgs e)
    {

        _viewModel.InitIndex();

    }


    private async void InitAsync()
    {
        //Properties.Settings.Default.CheckVersion = true;
        //Properties.Settings.Default.Save();
        // 不要用await，否则会自动重启，隐藏窗口无法生效，阻塞主线程
        _ = ActiveHideWindow();

        // 检查启动条目,程序程序通过自启动条目启动
        //bool isAutoStart = CheckIfAutoStart();

        if (
            GlobalSurcharge.IsAutoStart
            && string.Equals(SettingService.Read("isAutoClose"), "true", StringComparison.OrdinalIgnoreCase)
        )
        {
            _log.Info("开机隐藏。。。。。。。。。。。");
            await Task.Delay(2000);
            GlobalSurcharge.IsAutoStart = false;
            Close_Window();
        }

        //  更新时不再运行,避免关闭的程序再次被打开

        var token = cts.Token;
        while (!token.IsCancellationRequested)
            try
            {
                _log.Info("InitAsync。。。");
                if (Updater.Updater.Updating()) continue;
                await Task.Run(PrinterServiceStart.InitTask);
                await Task.Run(PrinterClientStart.InitTask);
                // 这里什么也没做
                //await Task.Run(SendServerInfo);
                // 不再在此检测新版本
                await Task.Run(LoginStatus);
            }
            finally
            {
                await Task.Delay(60000);
            }
    }

    private bool CheckIfAutoStart()
    {
        using var startupKey = Registry.CurrentUser.OpenSubKey(
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run"
        );
        if (startupKey == null)
            return false;
        return (
            from key in startupKey.GetValueNames()
            where key.Equals("无人自助打印", StringComparison.OrdinalIgnoreCase)
            select (string)startupKey.GetValue(key)
        ).Any(path =>
            path.Equals(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "无人自助打印.exe"),
                StringComparison.OrdinalIgnoreCase
            )
        );
    }
    private void MainWindow_Deactivated(object sender, EventArgs e)
    {
        // 窗口未激活时
        if (MainFrame is { CanGoBack: true }) MainFrame.NavigationService.RemoveBackEntry();
    }

    private void Window_StateChanged(object sender, EventArgs e)
    {
        var isActivePage = Settings.Default.IsActivePage;
        if (WindowState == WindowState.Minimized)
        {
            // 窗口最小化时的逻辑
            if (isActivePage != "QueueList")
                return;
            Settings.Default.IsActivePage = "Main";
            Settings.Default.Save();
        }
        else if (isActivePage == "Main")
        {
            Settings.Default.IsActivePage = "QueueList";
            Settings.Default.Save();
            Window_Nav("QueueList");
        }
    }

    private void Window_Nav(string pageName)
    {
        // todo 刷新列宽
        //if (_windowName == pageName)
        //{
        //    return;
        //}
        _log.Info($"导航。Window_Nav{pageName}");
        while (MainFrame.CanGoBack)
        {
            MainFrame.RemoveBackEntry();
        }
        _windowName = pageName;

        switch (pageName)
        {
            //case "JobList":
            //    {
            //        Image imageControl = FindVisualChild<Image>(jobListBtn);
            //        if (imageControl != null)
            //        {
            //            imageControl.Source = _jobSource;
            //        }
            //        pageTitle.Text = "任务列表";
            //        MainFrame.Navigate(JobList.Instance);
            //        break;
            //    }

            case "Monitoring":
                {
                    var setting = App.Container.Resolve<PrinterMonitorPage>();
                    setting.WindowTitleHandler += ChangeWindowTitle;
                    MainFrame.Navigate(setting);
                    break;
                }
            case "SettingList":
                {
                    var setting = App.Container.Resolve<SettingList>();
                    setting.WindowTitleHandler += ChangeWindowTitle;
                    MainFrame.Navigate(setting);
                    break;
                }
            case "ExceptionRecord":
                {
                    var record = App.Container.Resolve<ExceptionRecordPage>();
                    MainFrame.Navigate(record);
                    break;
                }
            case "PrinterList":
                {
                    var print = App.Container.Resolve<PrinterList>();
                    print.RefreshDevice();
                    MainFrame.Navigate(print);
                    break;
                }
            case "OrderList":
                {
                    MainFrame.Navigate(new OrderList());
                    break;
                }

            case "PluginList":
                {
                    var pluginList = new PluginList();
                    pluginList.WindowTitleHandler += ChangeWindowTitle;
                    MainFrame.Navigate(pluginList);
                    break;
                }

            case "Cashier":
                {

                    var cashierPlugin = new CashierPlugin();
                    cashierPlugin.WindowTitleHandler += ChangeWindowTitle;
                    MainFrame.Navigate(cashierPlugin);
                    break;
                }
            case "PluginVoice":
                {

                    var voicePlugin = GetVoicePlugin();

                    MainFrame.Navigate(voicePlugin);
                    break;
                }
            case "PluginScan":
                {

                    var screenPlugin = new ScanPlugin();
                    screenPlugin.WindowTitleHandler += ChangeWindowTitle;
                    MainFrame.Navigate(screenPlugin);
                    break;
                }
            case "PluginFeeder":
                {

                    var _feederPlugin = new FeederPlugin();
                    _feederPlugin.WindowTitleHandler += ChangeWindowTitle;
                    _feederPlugin.Init();
                    MainFrame.Navigate(_feederPlugin);
                    break;
                }
            case "PluginScreen":
                {
                    var screenPlugin = new ScreenPlugin();
                    screenPlugin.WindowTitleHandler += ChangeWindowTitle;
                    MainFrame.Navigate(screenPlugin);
                    break;
                }
            case "JobList":
            case "QueueList":
            default:
                {
                    _windowName = pageName = "QueueList";
                    var queueList = App.Container.Resolve<QueueList>();
                    MainFrame.Navigate(queueList);
                    break;
                }

        }
        Settings.Default.IsActivePage = _windowName;
        Settings.Default.Save();
        pageTitle.Text = LangHelper.GetLocalizedString(pageName);

        _log.Info($"导航结束。Window_Nav{pageName}");
    }

    private void ChangeWindowTitle(object sender, CustomEventArgs e)
    {
        Window_Nav(e.Value);
    }

    private VoicePlugin GetVoicePlugin()
    {
        //if (_voicePlugin != null)
        //    return _voicePlugin;
        _voicePlugin = new VoicePlugin();
        _voicePlugin.WindowTitleHandler += ChangeWindowTitle;
        return _voicePlugin;
    }


    private void CancelHandler(object sender, EventArgs e)
    {
        //NavigationPanel.Visibility = Visibility.Collapsed;
        if (_dialog == null) return;
        _dialog.Close();
        _dialog = null;
    }

    private void Open_Window(object sender, EventArgs e)
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
        Topmost = true;
    }

    private void NotifyIcon_Click(object sender, RoutedEventArgs e)
    {
        if (IsVisible)
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }
        else
        {
            OpenPwdWindow("Open");
        }
    }

    private void MenuItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem menuItem) return;
        var commandParameter = menuItem.CommandParameter as string;
        if (IsVisible)
        {
            switch (commandParameter)
            {
                case "Open":
                    Show();
                    WindowState = WindowState.Normal;
                    Activate();
                    break;
                case "Exit":
                    Exit_Click(sender, e);
                    break;
            }

            return;
        }

        OpenPwdWindow(commandParameter);
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        //Application.Current.Shutdown();
        Show();
        Activate();
        var exitDialog = new ExitDialog();
        exitDialog.ChildWindowClosed += LogoutClosedHandler;
        //exitDialog.PwdWindowOpened += PasswordChangeHandler;
        exitDialog.ChildWindowCancel += CancelHandler;
        _dialog = HandyControl.Controls.Dialog.Show(exitDialog);
    }
    private void LogoutClosedHandler(object sender, EventArgs e)
    {
        if (_dialog != null)
        {
            _dialog.Close();
            _dialog = null;
        }
        Logout();
    }

    private void Logout()
    {
        UserService.Logout();
        Dispatcher.Invoke(() =>
        {
            WindowManager.CloseIndexWindow();
            notifyIcon.Visibility = Visibility.Collapsed;

            var loginWindow = new Login();
            loginWindow.Show();
        });
    }

    private void Close_Window()
    {
        if (Settings.Default.IsActivePage == "QueueList")
        {
            Settings.Default.IsActivePage = "Main";
            Settings.Default.Save();
        }

        // 最小化到托盘
        Hide();
        // 显示托盘图标
    }


    private void Btn_Close_Click(object sender, RoutedEventArgs e)
    {
        Close_Window();
    }

    private void Btn_Max_Click(object sender, RoutedEventArgs e)
    {
        WindowState =
            WindowState.Maximized == WindowState
                ? WindowState.Normal
                : WindowState.Maximized;
    }

    private void OpenPwdWindow(string parameter)
    {
        if (_pwdWindow != null)
        {
            _pwdWindow.Close();
            _pwdWindow = null;
        }

        _pwdWindow = new PwdWindow(parameter);
        _pwdWindow.ChildWindowOpen += Open_Window;
        _pwdWindow.ChildWindowClosed += LogoutClosedHandler;
        _pwdWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        _pwdWindow.Topmost = true;
        _pwdWindow.ShowDialog();
    }

    //获取版本信息
    private async Task LoginStatus()
    {
        try
        {
            var url = "/api/cloud/win/checkStatus";
            var postData = new
            {
                sn = Settings.Default.DeviceSn,
                access_token = Settings.Default.AccessToken,
                version = Settings.Default.Version
            };
            var result = await CurlClient.PostAsync<ResultVo<AppStatus>>(
                url,
                postData
            );
            if (result is { code: 200 })
            {
                var appStatus = result.data;
                if (appStatus.LoginStatus == false)
                {
                    Growl.Error(LangHelper.GetLocalizedString("LoginedIn"), Login.GrowlToken);
                    //Logout();
                    return;
                }

                if (appStatus.VersionStatus)
                {
                    // 不再提示新版本信息，版本更新改为主动更新，被动更新几种方式
                    //Growl.Success("软件有新版本，请在系统设置中更新软件");
                }
            }
        }
        catch (Exception ex)
        {
            _log.Error("LoginStatus", ex);
        }
    }

    private async Task ActiveHideWindow()
    {
        _log.Info("激活隐藏窗口。。。ActiveHideWindow");
        var localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData
        );
        var logPath = Path.Combine(localAppData, @"Printer", @"open.log");
        var token = cts.Token;
        while (!cts.IsCancellationRequested)
        {
            try
            {
                if (File.Exists(logPath))
                {
                    if (WindowState == WindowState.Minimized)
                    {
                        Show();
                        WindowState = WindowState.Normal;
                        Activate();
                        Topmost = true;
                    }
                    else
                    {
                        OpenPwdWindow("Open");
                    }

                    await Task.Delay(1000);
                    File.Delete(logPath);
                }
            }
            catch (Exception ex)
            {
                _log.Error("ActiveWindow", ex);
            }

            await Task.Delay(1000);
            Topmost = false;
        }
    }




    private async void Selector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // 获取选中的项的 Key 值
        var selectedKey = (sender as ListBox)?.SelectedValue.ToString();
        Window_Nav(selectedKey);

        _ = Task.Run(async () =>
        {
            var version = AssemblyUtil.GetCurrentVersion();
            var lastVersion = await SystemService.LastVersion();
            var newVersion = lastVersion.VersionNumber.CompareTo(version) > 0;
            this.Dispatcher.Invoke(() => { _viewModel.ShowNewVersion(newVersion); });
        });

    }

    private void UIElement_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        Window_Nav(_viewModel.SelectValue);
    }

    private void ListBox_GotMouseCapture(object sender, MouseEventArgs e)
    {
        if (sender is ListBox listBox && listBox.IsMouseCaptured)
        {
            listBox.ReleaseMouseCapture();
        }
    }

    private void Window_Unloaded(object sender, RoutedEventArgs e)
    {
        cts.Cancel();
    }
}