using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using HandyControl.Controls;
using log4net;
using Printer.Dialog;
using Printer.Event;
using Printer.Library;
using Printer.Message;
using Printer.Service;
using Printer.Users;
using Printer.ViewModel;
using PrinterCommon.Constant;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Printer.View.Pages;

/// <summary>
///     PrinterList.xaml 的交互逻辑
/// </summary>
public partial class SettingList : Page
{
    private readonly PrinterJobService printerJobService =
        App.Container.Resolve<PrinterJobService>();

    private readonly PrinterQueueService printerQueueService =
        App.Container.Resolve<PrinterQueueService>();

    private readonly RemoteService _remoteSrevice =
App.Container.Resolve<RemoteService>();

    private readonly PendingPrintTaskNotificationViewModel _printTaskNotificationViewModel =
    App.Container.Resolve<PendingPrintTaskNotificationViewModel>();
    private readonly ILog log = LogManager.GetLogger(typeof(SettingList));
    private readonly IMessenger messenger;
    private VersionInfo version = new VersionInfo();


    public event EventHandler<CustomEventArgs> WindowTitleHandler;

    public SettingList(IMessenger messenger)
    {
        InitializeComponent();
        this.messenger = messenger;
        this.DataContext = version;
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        //MessageBox.Show("lpout");
        //NavigationPanel.Visibility = Visibility.Collapsed;
        var logoutDialog = new LogoutDialog();
        logoutDialog.ChildWindowClosed += LogoutClosedHandler;
        //logoutDialog.PwdWindowOpened += PasswordChangeHandler;
        logoutDialog.ChildWindowCancel += CancelHandler;
        HandyControl.Controls.Dialog.Show(logoutDialog, Tokens.DialogInWindow);
    }

    private void CancelHandler(object sender, EventArgs e)
    {
        HandyControl.Controls.Dialog.Close(Tokens.DialogInWindow);
    }

    private void LogoutClosedHandler(object sender, EventArgs e)
    {
        HandyControl.Controls.Dialog.Close(Tokens.DialogInWindow);
        Logout();
    }

    private void Logout()
    {
        UserService.Logout();
        Dispatcher.Invoke(() =>
        {
            WindowManager.CloseIndexWindow();
            messenger.Send(new NotifyIconMessage());

            log.Info("About to show Login window");
            var loginWindow = new Login();
            loginWindow.Show();
            log.Info("Login window shown");
        });
    }

    private void Log_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var rootFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            // 使用 Process 启动文件浏览器，并指定目录路径
            Process.Start("explorer.exe", rootFolder);
        }
        catch
        {
            Growl.Error(LangHelper.GetLocalizedString("UnableToOpenDirectory"));
        }
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        var versionDialog = new VersionDialog();

        versionDialog.ChildWindowCancel += (_, _) =>
        {
            //HandyControl.Controls.Dialog.Close(versionDialog.Dialog);
            versionDialog.Dispatcher.InvokeAsync(() => versionDialog.Dialog.Close());
        };
        versionDialog.CheckVersion();

        versionDialog.Dialog = HandyControl.Controls.Dialog.Show(versionDialog);
    }

    private void System_Click(object sender, RoutedEventArgs e)
    {
        var settingDialog = App.Container.Resolve<SettingDialog>();
        settingDialog.ChildWindowClosed += ChildWindowClosedHandler;
        settingDialog.ChildWindowCancel += CancelHandler;
        HandyControl.Controls.Dialog.Show(settingDialog, Tokens.DialogInWindow);
    }

    private void ChildWindowClosedHandler(object sender, EventArgs e)
    {
        HandyControl.Controls.Dialog.Close(Tokens.DialogInWindow);
    }

    private async void InitializeService(object sender, RoutedEventArgs e)
    {
        await _remoteSrevice.InitializeService();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        var version = await SystemService.CurrentVersionInfo();
        //UpdataControl.Content = version;
        this.version.VersionNumber = version.VersionNumber;
        this.version.LastVersion = version.LastVersion;
        this.version.Version = version.Version;
        this.version.Update = version.Update;

    }

    private void ExceptionRecord(object sender, MouseButtonEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("ExceptionRecord"));
    }


}
