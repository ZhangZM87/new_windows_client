using System;
using System.Windows;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class OpenDialog
{
    public OpenDialog()
    {
        InitializeComponent();
    }

    public event EventHandler ChildWindowCancel;

    public event EventHandler ChildWindowConfirm;

    //测试打印机
    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowConfirm?.Invoke(this, EventArgs.Empty);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}