using System;
using System.Windows;
using System.Windows.Controls;
using log4net;
using Printer.Event;

namespace Printer;

/// <summary>
///     PrinterList.xaml 的交互逻辑
/// </summary>
public partial class PluginList : Page
{
    private readonly ILog log = LogManager.GetLogger(typeof(PluginList));
    private HandyControl.Controls.Dialog dialog;

    public PluginList()
    {
        InitializeComponent();
    }

    public event EventHandler<CustomEventArgs> WindowTitleHandler;

    private void Plugin_Loaded(object sender, RoutedEventArgs e)
    {
    }

    private void PluginCashier_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("Cashier"));
    }

    private void PluginVoice_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginVoice"));
    }

    private void PluginScreen_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginScreen"));
    }

    private void PluginScan_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginScan"));
    }

    private void PluginFeeder_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginFeeder"));
    }

    private void ContentControl_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("Monitoring"));
    }
}
