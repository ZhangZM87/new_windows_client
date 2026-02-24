using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Message;
using Printer.ViewModel;
using System;
namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class PrinterSettingDialog
{
    private readonly PrinterSettingDialogViewModel viewModel;
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    public event EventHandler ChildWindowCancel;
    // 启用状态检测绑定控件名称
    public PrinterSettingDialog(long id)
    {
        InitializeComponent();
        viewModel = new PrinterSettingDialogViewModel(id);
        this.DataContext = viewModel;
        messenger.Register<CloseDialogMessage>(this, (s, e) =>
        {
            if (e.Sender?.Target == this.DataContext)
            {
                ChildWindowCancel?.Invoke(s, null);
            }
        });
    }
}