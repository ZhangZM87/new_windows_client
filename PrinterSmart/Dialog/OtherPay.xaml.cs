using System;
using System.Windows;

namespace PrinterSmart.Dialog;

/// <summary>
///     DeletePopup.xaml 的交互逻辑
/// </summary>
public partial class OtherPay : IDisposable
{
    public OtherPay()
    {
        InitializeComponent();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
    }
}