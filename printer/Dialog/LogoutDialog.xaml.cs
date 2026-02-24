using System;
using System.Windows;
using HandyControl.Controls;
using Printer.Library;
using Printer.Properties;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class LogoutDialog
{
    private HandyControl.Controls.Dialog dialog;

    public LogoutDialog()
    {
        InitializeComponent();
    }

    public event EventHandler ChildWindowClosed;
    public event EventHandler PwdWindowOpened;
    public event EventHandler ChildWindowCancel;

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        // 设置用户名
        var password = Settings.Default.Password;
        if (string.IsNullOrEmpty(password))
        {
            Growl.Error(LangHelper.GetLocalizedString("EmptyPassword"));
            return;
        }

        var pwd = PasswordTxt.Password;
        if (pwd != password)
        {
            Growl.Warning(LangHelper.GetLocalizedString("WrongPassword"));
            return;
        }

        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void Password_Click(object sender, RoutedEventArgs e)
    {
        var passwordDialog = new PasswordDialog();
        passwordDialog.ChildWindowClosed += CancelHandler;
        dialog = HandyControl.Controls.Dialog.Show(passwordDialog);
    }

    private void CancelHandler(object sender, EventArgs e)
    {
        if (dialog == null) return;
        dialog.Close();
        dialog = null;
    }
}