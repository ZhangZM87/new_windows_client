using System;
using System.ComponentModel;
using System.Windows.Threading;

namespace PrinterSmart.Library;

public class CountdownTimer : INotifyPropertyChanged
{
    private static CountdownTimer instance;

    private int countdownSeconds;

    private string formattedTime;
    private bool IsListener;
    private DispatcherTimer timer;

    public CountdownTimer()
    {
        countdownSeconds = 60;
        InitializeTimer();
    }

    public string FormattedTime
    {
        get => formattedTime;
        set
        {
            if (formattedTime != value)
            {
                formattedTime = value;
                OnPropertyChanged(nameof(FormattedTime));
            }
        }
    }

    public static CountdownTimer Instance
    {
        get
        {
            if (instance == null) instance = new CountdownTimer();
            return instance;
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public event EventHandler CountdownFinished;

    public void ResetTime()
    {
        countdownSeconds = 60;
    }

    private void InitializeTimer()
    {
        timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += Timer_Tick;
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        if (countdownSeconds > 0)
        {
            countdownSeconds--;
            UpdateFormattedTime();
        }
        else
        {
            timer.Stop();
            OnCountdownFinished();
        }
    }

    private void UpdateFormattedTime()
    {
        FormattedTime = $"{countdownSeconds}秒";
    }

    protected virtual void OnCountdownFinished()
    {
        IsListener = false;
        CountdownFinished?.Invoke(this, EventArgs.Empty);
    }

    public void Start()
    {
        if (IsListener == false)
        {
            IsListener = true;
            countdownSeconds = 60;
            UpdateFormattedTime();
            timer.Start();
        }
    }

    public void Stop()
    {
        IsListener = false;
        timer.Stop();
    }

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}