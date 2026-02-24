using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using HandyControl.Controls;
using Printer.Library;
using Printer.Properties;
using Printer.Service;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class PayPwdDialog
{
    private readonly string payPwd;
    private string payPwdLength;

    public PayPwdDialog()
    {
        InitializeComponent();
        var xmlConfig = new XmlConfig();
        payPwd = xmlConfig.Read("PayPwd", "smart.xml");
        payPwdLength = xmlConfig.Read("PayPwdLength", "smart.xml");
        if (string.IsNullOrEmpty(payPwd))
        {
            pwdTitle.Text = LangHelper.GetLocalizedString(nameof(Lang.SetPassword));
            oldPwd.Visibility = Visibility.Collapsed;
        }
        else
        {
            pwdTitle.Text = LangHelper.GetLocalizedString(nameof(Lang.ChangePassword));
            oldPwd.Visibility = Visibility.Visible;
        }
    }

    public event EventHandler ChildWindowClosed;

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        // 设置用户名
        var password = payPwd;
        var passTxt = PasswordTxt.Password ?? "";
        var passwordTxt = PrinterUtility.Util.Md5Util.GetMd5Hash(passTxt);
        var passwordTxt1 = PasswordTxt1.Password;
        var passwordTxt2 = PasswordTxt2.Password;
        if (!string.IsNullOrEmpty(password) && passwordTxt != password)
        {
            Growl.Warning(LangHelper.GetLocalizedString(nameof(Lang.OldPasswordErr)));
            return;
        }

        if (string.IsNullOrEmpty(passwordTxt1) || string.IsNullOrEmpty(passwordTxt2))
        {
            Growl.Warning(LangHelper.GetLocalizedString(nameof(Lang.PasswordNotNull)));
            return;
        }

        if (passwordTxt1 != passwordTxt2)
        {
            Growl.Warning(LangHelper.GetLocalizedString(nameof(Lang.PasswordInconsistency)));
            return;
        }

        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateSmart("PayPwd", PrinterUtility.Util.Md5Util.GetMd5Hash(passwordTxt1));
        xmlConfig.UpdateSmart("PayPwdLength", passwordTxt1.Length.ToString());
        Growl.Info(LangHelper.GetLocalizedString(nameof(Lang.PasswordChanged)));
        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
        // todo 上传密码
        ClientConfigService.UpdatePassword(cashierPassword: passwordTxt1);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }


}