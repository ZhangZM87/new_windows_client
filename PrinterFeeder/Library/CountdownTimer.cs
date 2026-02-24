using System;
using System.Windows.Threading;
using CustomControlLibrary.ViewModel;

namespace PrinterFeeder.Library;

public class CountdownTimer : ViewModelBase
{
    private static CountdownTimer _instance;

    private int _countdownSeconds;

    private string _formattedTime;
    private bool _isListener;
    private DispatcherTimer _timer;

    public CountdownTimer()
    {
        _countdownSeconds = 300;
        InitializeTimer();
    }

    public string FormattedTime
    {
        get => _formattedTime;
        set => SetProperty(ref _formattedTime, value);
    }

    public static CountdownTimer Instance
    {
        get
        {
            _instance ??= new CountdownTimer();
            return _instance;
        }
    }

    public event EventHandler CountdownFinished;

    public void ResetTime(int seconds = 300)
    {
        _countdownSeconds = seconds;
    }

    private void InitializeTimer()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += Timer_Tick;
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
        _countdownSeconds = 300;
        UpdateFormattedTime();
        _timer.Start();
    }

    public void Stop()
    {
        _isListener = false;
        _timer.Stop();
    }
}