using System;
using System.Windows;
using HandyControl.Controls;
using Printer.Library;
using Printer.Properties;
using Printer.Service;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class PasswordDialog
{
    public PasswordDialog()
    {
        InitializeComponent();

        var password = Settings.Default.Password;
        if (string.IsNullOrEmpty(password))
        {
            pwdTitle.Text = LangHelper.GetLocalizedString("SetPassword");
            oldPwd.Visibility = Visibility.Collapsed;
        }
        else
        {
            pwdTitle.Text = LangHelper.GetLocalizedString("ChangePassword");
            oldPwd.Visibility = Visibility.Visible;
        }
    }

    public event EventHandler ChildWindowClosed;

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        // 设置用户名
        var password = Settings.Default.Password;
        var passwordTxt = PasswordTxt.Password;
        var passwordTxt1 = PasswordTxt1.Password;
        var passwordTxt2 = PasswordTxt2.Password;
        if (!string.IsNullOrEmpty(password) && passwordTxt != password)
        {
            Growl.Warning(LangHelper.GetLocalizedString("OldPasswordErr"));
            return;
        }

        var pwd = PasswordTxt.Password;
        if (string.IsNullOrEmpty(passwordTxt1) || string.IsNullOrEmpty(passwordTxt2))
        {
            Growl.Warning(LangHelper.GetLocalizedString("PasswordNotNull"));
            return;
        }

        if (passwordTxt1 != passwordTxt2)
        {
            Growl.Warning(LangHelper.GetLocalizedString(nameof(Lang.PasswordInconsistency)));
            return;
        }

        Settings.Default.Password = passwordTxt1;
        Settings.Default.Save();
        UserModelService.UpdatePwd(passwordTxt1);
        Growl.Info(LangHelper.GetLocalizedString(nameof(Lang.PasswordChanged)));
        ClientConfigService.UpdatePassword(passwordTxt1);
        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }
}