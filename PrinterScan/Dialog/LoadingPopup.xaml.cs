using System;
using System.Windows;
using System.Windows.Media;
using PrinterScan.Library;

namespace PrinterScan.Dialog;

public partial class LoadingPopup : IDisposable
{
    private MediaPlayer mediaPlayer = new();

    public LoadingPopup()
    {
        InitializeComponent();
        InitializeCountdownTimer();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler EndTime;

    private void Cancel_Scan(object sender, RoutedEventArgs e)
    {
        try
        {
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
            scaning.Visibility = Visibility.Collapsed;
            PopupCountdown.Instance.Stop();
        }
        catch
        {
        }
    }

    private void InitializeCountdownTimer()
    {
        PopupCountdown.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        PopupCountdown.Instance.Start();
    }

    private void CountdownTimer_CountdownFinished(object sender, EventArgs e)
    {
        scaning.Visibility = Visibility.Visible;
        EndTime?.Invoke(this, EventArgs.Empty);
    }

    ~LoadingPopup()
    {
        Dispose();
    }
}