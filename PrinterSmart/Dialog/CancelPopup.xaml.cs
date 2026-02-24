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
public partial class CancelPopup : IDisposable
{
    private static readonly ILog log = LogManager.GetLogger(typeof(MainWindow));
    private readonly IMessenger messenger = App.Container?.Resolve<IMessenger>();

    public CancelPopup()
    {
        InitializeComponent();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler ClearWinJobs;

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private async void Confirm_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var winJobsList = WinJobs.GetAllWinJobs();
            foreach (var winJob in winJobsList)
            {
                var winJobid = await WinJobs.DeleteWinDataBaseJobAsync(winJob.Id);
                messenger.Send(new WinJobDeletedMessage(winJobid));
            }
        }
        catch (Exception)
        {
        }

        ClearWinJobs?.Invoke(this, EventArgs.Empty);
    }
}