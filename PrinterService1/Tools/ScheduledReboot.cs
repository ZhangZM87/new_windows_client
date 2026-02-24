using Autofac;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using PrinterCommon.Attributes;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Properties;
using PrinterService.Services;
using System;
using System.Diagnostics;
using System.Threading;
namespace PrinterService.Tools;
[Components(ServiceLifetime.Singleton)]
public class ScheduledReboot : IMessageHandler<SettingChangeMessage>
    //, IListener
{
    private Timer _timer;
    private DateTime _nextReboot;
    private TimeSpan _remainingTimeToReboot;

    private static readonly ILog Log = LogManager.GetLogger(typeof(ScheduledReboot));
    public void ScheduleReboot()
    {
        try
        {
            if (!Settings.Default.AutoReBoot) return;
            // 设置下次重启时间为今天的凌晨3点30分
            var now = DateTime.Now;
            _nextReboot = now.Date.AddDays(1).AddHours(3).AddMinutes(30);
            //// 如果当前时间已经过了今天的凌晨3点30分，设置为明天的凌晨3点30分
            //if (now > _nextReboot)
            //    _nextReboot = _nextReboot.AddDays(1);
            // 计算到下次重启的剩余时间
            _remainingTimeToReboot = _nextReboot - now;
            // 如果定时器已经存在，先停止它
            _timer?.Change(Timeout.Infinite, Timeout.Infinite);
            _timer?.Dispose();
            // 启动定时器
            _timer = new Timer(RebootCallback, null, _remainingTimeToReboot, Timeout.InfiniteTimeSpan);
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }


    }

    private void RebootCallback(object state)
    {
        // 执行重启操作
        RebootSystem();
    }

    public void RebootSystem()
    {
        var killProcessInfo = new ProcessStartInfo("taskkill", "/F /IM *");
        killProcessInfo.CreateNoWindow = true;
        killProcessInfo.UseShellExecute = false;
        Process.Start(killProcessInfo)?.WaitForExit(); // Wait for the process to complete

        var processInfo = new ProcessStartInfo("shutdown", "/r /t 0");
        processInfo.CreateNoWindow = true;
        processInfo.UseShellExecute = false;
        Process.Start(processInfo);
        // Schedule the next reboot for the next day at the same time
        ScheduleReboot();
    }

    public void Handle(SettingChangeMessage message)
    {
        Settings.Default.AutoReBoot = message.AutoReboot;
        Settings.Default.UseAdobe = message.UseAdobe;
        Settings.Default.Save();
        if (message.AutoReboot)
        {
            ScheduleReboot();
        }
        else
        {
            if (_timer == null) return;
            // 停止定时器
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
            _timer.Dispose();
        }
    }

    public async void StartListener()
    {
        //var service = AutofacConfig.Container.Resolve<MqttService>();
        //var topic = TopicHelper.Reboot;
        //await service.SubscribeAsync(topic, ((_) =>
        //{
        //    RebootSystem();
        //    return Task.CompletedTask;
        //}));
    }

    public async void StopListener()
    {
        var service = AutofacConfig.Container.Resolve<MqttService>();
        var topic = TopicHelper.Reboot;
        await service.UnsubscribeAsync(topic);
    }
}