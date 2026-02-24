using System;
using System.ComponentModel;
using System.Windows.Threading;

namespace PrinterFeeder.Library;

public class PopupCountdown : INotifyPropertyChanged
{
    private static PopupCountdown _instance;

    private int _countdownSeconds;

    private string _formattedTime;
    private bool _isListener;
    private DispatcherTimer _timer;

    public PopupCountdown()
    {
        _countdownSeconds = 180;
        InitializeTimer();
    }

    public string FormattedTime
    {
        get => _formattedTime;
        set
        {
            if (_formattedTime == value) return;
            _formattedTime = value;
            OnPropertyChanged(nameof(FormattedTime));
        }
    }

    public static PopupCountdown Instance => _instance ?? (_instance = new PopupCountdown());

    public event PropertyChangedEventHandler PropertyChanged;

    public event EventHandler CountdownFinished;

    private void InitializeTimer()
    {
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;
    }

    public void ResetTime(int seconds = 180)
    {
        _countdownSeconds = seconds;
        _isListener = false;
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        if (_countdownSeconds > 0)
        {
            _countdownSeconds--;
            UpdateFormattedTime();
        }
        else
        {
            _timer.Stop();
            GlobalScanStatus.IsScaning = -1;
            OnCountdownFinished();
        }
    }

    private void UpdateFormattedTime()
    {
        FormattedTime = $"{_countdownSeconds}s";
    }

    protected virtual void OnCountdownFinished()
    {
        _isListener = false;
        CountdownFinished?.Invoke(this, EventArgs.Empty);
    }

    public void Start()
    {
        if (_isListener) return;
        _isListener = true;
        UpdateFormattedTime();
        _timer.Start();
    }

    public void Stop()
    {
        _isListener = false;
        _timer.Stop();
    }

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}