using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using PrinterSmart.Library;

namespace PrinterSmart.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class PasswordDialog
{
    private readonly string payPwd;

    public PasswordDialog()
    {
        InitializeComponent();
        var xmlConfig = new XmlConfig();
        payPwd = xmlConfig.Read("PayPwd");
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler ChildWindowConfirm;

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        // 设置用户名
        var passwordTxt = PasswordTxt1.Password;
        errorTip.Text = "";
        if (string.IsNullOrEmpty(passwordTxt))
        {
            errorTip.Text = "请输入密码";
            return;
        }

        if (payPwd != GetMD5Hash(passwordTxt))
        {
            errorTip.Text = "密码错误请重试";
            return;
        }

        ChildWindowConfirm?.Invoke(this, EventArgs.Empty);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    public static string GetMD5Hash(string input)
    {
        using (var md5Hash = MD5.Create())
        {
            var data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            var stringBuilder = new StringBuilder();
            for (var i = 0; i < data.Length; i++) stringBuilder.Append(data[i].ToString("x2"));
            return stringBuilder.ToString();
        }
    }
}