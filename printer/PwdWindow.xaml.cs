using System;
using System.Windows;
using System.Windows.Input;
using Printer.Dialog;
using Printer.Library;
using Printer.Properties;

namespace Printer;

/// <summary>
///     PwdWindow.xaml 的交互逻辑
/// </summary>
public partial class PwdWindow : Window
{
    private HandyControl.Controls.Dialog dialog;
    private readonly string handleType;

    public PwdWindow(string type)
    {
        InitializeComponent();
        handleType = type;
        if (string.IsNullOrEmpty(Settings.Default.Password)) pwdSetting.Visibility = Visibility.Visible;
    }

    public event EventHandler ChildWindowOpen;
    public event EventHandler ChildWindowClosed;

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        var password = Settings.Default.Password;
        if (string.IsNullOrEmpty(password))
        {
            MessageBox.Show(LangHelper.GetLocalizedString("PasswordEmpty"));
            return;
        }

        var pwd = PasswordTxt.Password;
        if (string.IsNullOrEmpty(pwd))
        {
            MessageBox.Show(LangHelper.GetLocalizedString("EnterPassword"));
            return;
        }

        if (pwd != password)
        {
            MessageBox.Show(LangHelper.GetLocalizedString("IncorrectPassword"));
            return;
        }

        Close();
        switch (handleType)
        {
            case "Open":
                ChildWindowOpen?.Invoke(this, EventArgs.Empty);
                break;
            case "Exit":
                ChildWindowClosed?.Invoke(this, EventArgs.Empty);
                break;
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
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