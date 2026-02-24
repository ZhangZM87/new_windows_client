using System;
using System.Windows;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using PrinterSmart.Message;
using PrinterSmart.Models;

namespace PrinterSmart.Dialog;

/// <summary>
///     DeletePopup.xaml 的交互逻辑
/// </summary>
public partial class PrintTip : IDisposable
{
    private static readonly ILog log = LogManager.GetLogger(typeof(MainWindow));
    private HandyControl.Controls.Dialog dialog;
    private readonly int jobId;
    private readonly IMessenger messenger = App.Container?.Resolve<IMessenger>();

    public PrintTip(int id)
    {
        InitializeComponent();
        jobId = id;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private async void Confirm_Click(object sender, RoutedEventArgs e)
    {
        var winjobId = await WinJobs.DeleteWinDataBaseJobAsync(jobId);
        messenger?.Send(new WinJobDeletedMessage(winjobId));
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}