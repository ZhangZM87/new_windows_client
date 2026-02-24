using System;
using System.Windows.Threading;
using log4net;
using PrinterScan.ViewModel;

namespace PrinterScan.Library;

public class CountdownTimer : BaseViewModel
{
    private static CountdownTimer instance;
    private readonly ILog log = LogManager.GetLogger(typeof(CountdownTimer));

    private int countdownSeconds;

    private string formattedTime;
    private bool IsListener;
    private DispatcherTimer timer;

    public CountdownTimer()
    {
        countdownSeconds = 300;
        InitializeTimer();
    }

    public string FormattedTime
    {
        get => formattedTime;
        set => SetProperty(ref formattedTime, value);
    }

    public static CountdownTimer Instance
    {
        get
        {
            if (instance == null) instance = new CountdownTimer();
            return instance;
        }
    }

    public event EventHandler CountdownFinished;

    public void ResetTime(int resetTime = 300)
    {
        countdownSeconds = resetTime;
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
            GlobalScanStatus.IsScaning = false;
            OnCountdownFinished();
        }
    }

    private void UpdateFormattedTime()
    {
        FormattedTime = $"{countdownSeconds}s";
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
            countdownSeconds = 300;
            UpdateFormattedTime();
            timer.Start();
        }
    }

    public void Stop()
    {
        IsListener = false;
        //timer.Stop();
    }
}