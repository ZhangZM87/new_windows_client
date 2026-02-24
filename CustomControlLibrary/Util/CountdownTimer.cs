using CustomControlLibrary.ViewModel;
using System;
using System.Windows.Threading;

namespace CustomControlLibrary.Util;

public class CountdownTimer : ViewModelBase
{
    private readonly DispatcherTimer _timer;
    private TimeSpan _timeLeft;
    public event EventHandler CountdownFinished;

    public CountdownTimer(TimeSpan duration, TimeSpan? interval = null)
    {
        _timeLeft = duration;
        _timer = new DispatcherTimer
        {
            Interval = interval ?? TimeSpan.FromSeconds(1)
        };
        _timer.Tick += Timer_Tick;
    }

    public TimeSpan TimeLeft
    {
        get => _timeLeft;
        private set
        {
            if (_timeLeft != value)
            {
                _timeLeft = value;
                OnPropertyChanged(nameof(TimeLeft));
            }
        }
    }

    public void Start()
    {
        if (_timeLeft.TotalSeconds > 0)
            _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
    }

    public void Reset(TimeSpan newDuration)
    {
        Stop();
        TimeLeft = newDuration;
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        if (TimeLeft.TotalSeconds <= 1)
        {
            TimeLeft = TimeSpan.Zero;
            _timer.Stop();
            CountdownFinished?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            TimeLeft -= _timer.Interval;
        }
    }

}