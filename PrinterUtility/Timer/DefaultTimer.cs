using System;
using System.Timers;

namespace PrinterUtility.Timers;

public class DefaultTimer
{
    private static Timer dailyTimer;

    public event Action Task;

    public void Start(Action action)
    {
        Task += action;
        InitializeDailyTimer();
    }

    private void InitializeDailyTimer()
    {
        dailyTimer = new Timer();
        dailyTimer.Interval =
            24 *
            60 * 60 *
            1000; // 24 hours in milliseconds
        dailyTimer.AutoReset = false;
        dailyTimer.Enabled = true;
        dailyTimer.Elapsed += DailyTimer_Elapsed;
        dailyTimer.Start();
        AdjustFirstTriggerTimeToMidnight();
    }

    private void AdjustFirstTriggerTimeToMidnight()
    {
        var todayAtMidnight = DateTime.Today.AddHours(3);
        //DateTime todayAtMidnight = DateTime.Now.AddMilliseconds(3000);

        var now = DateTime.Now;

        if (now >= todayAtMidnight) todayAtMidnight = todayAtMidnight.AddDays(1);

        var timeUntilMidnight = todayAtMidnight - now;

        dailyTimer.Stop();

        dailyTimer.Interval = timeUntilMidnight.TotalMilliseconds;

        dailyTimer.Start();
    }

    private void DailyTimer_Elapsed(object sender, ElapsedEventArgs e)
    {
        DoDailyTask();

        dailyTimer.Start();
    }

    private void DoDailyTask()
    {
        Task?.Invoke();
    }
}