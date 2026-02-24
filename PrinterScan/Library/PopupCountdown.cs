using System;
using System.ComponentModel;
using System.Windows.Threading;

namespace PrinterScan.Library;

/// <summary>
///     弹窗倒计时
/// </summary>
public class PopupCountdown : INotifyPropertyChanged
{
    private static PopupCountdown _instance;

    private int _countdownSeconds;

    private string _formattedTime;
    private bool _isListener;
    private DispatcherTimer _timer;

    public PopupCountdown(int countdownSeconds = 180)
    {
        _countdownSeconds = countdownSeconds;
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
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += Timer_Tick;
    }

    public void ResetTime(int countdownSeconds = 180)
    {
        _countdownSeconds = countdownSeconds;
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
            GlobalScanStatus.IsScaning = false;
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
        if (_isListener == false)
        {
            _isListener = true;
            UpdateFormattedTime();
            _timer.Start();
        }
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