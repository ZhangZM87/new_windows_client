using System;
using System.Windows;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class LoadingDialog
{
    public LoadingDialog()
    {
        InitializeComponent();
    }

    public event EventHandler ChildWindowCancel;

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}