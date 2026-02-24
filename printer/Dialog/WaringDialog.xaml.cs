using Printer.Library;
using System;
using System.Windows;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class WaringDialog
{
    public WaringDialog(string type = "snWaring")
    {
        InitializeComponent();
        switch (type)
        {
            case "snWaring":
                titleTxt.Text = LangHelper.GetLocalizedString("Confirm");
                waringTxt.Text = LangHelper.GetLocalizedString("SystemSettingUpdataTip");
                break;
            case "printerWaring":
                titleTxt.Text = LangHelper.GetLocalizedString("ImportantExplanation");
                waringTxt.Text = LangHelper.GetLocalizedString("ImportantExplanationTip");
                break;
        }
    }

    public event EventHandler ChildWindowConfirm;

    public event EventHandler ChildWindowClosed;

    //测试打印机
    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowConfirm?.Invoke(this, EventArgs.Empty);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }
}