using log4net;
using NamedPipe;
using Printer.DTO;
using Printer.Properties;
using PrinterCommon.Attributes;
using PrinterCommon.Models.Vo;
using NamedPipe.Messages;
using System;
using System.Threading;
namespace Printer.Updater;

/// <summary>
///     自动更新监听器
/// </summary>
[Components(ServiceLifetime.Singleton)]
internal class UpdateListener : IMessageHandler<UpdateMessage>
{
    private static Timer _updateEventTimer;
    private static readonly ILog Log = LogManager.GetLogger(typeof(UpdateListener));

    /// <summary>
    ///     修改定时任务执行时间
    /// </summary>
    /// <param name="nextExecution"></param>
    /// <param name="timer"></param>
    private static void ScheduleTimer(DateTime nextExecution, Timer timer)
    {
        var delay = nextExecution - DateTime.Now;
        if (delay.TotalMilliseconds > 0) timer.Change((int)delay.TotalMilliseconds, Timeout.Infinite);
    }

    /// <summary>
    ///     启动定时器
    /// </summary>
    public static void Start()
    {
        _updateEventTimer = new Timer(UpdateEvent, null, Timeout.Infinite, Timeout.Infinite);
        ScheduleTimer(DateTime.Now.AddMilliseconds(1000 * 10), _updateEventTimer);
    }


    /// <summary>
    ///     获取更新事件
    /// </summary>
    /// <param name="state"></param>
    private static async void UpdateEvent(object state)
    {
        if (!Updater.Updating())
        {
            var url = "/api/cloud/v1/getEvent";
            var sn = Settings.Default.DeviceSn;
            var parma = new { sn };
            try
            {
                var async = await CurlClient.PostAsync<ResultVo<VersionsDto>>(url, parma);
                if (async is { code: 200 })
                {
                    Log.Info("UpdateEvent 获取云端更新事件---------->");
                    await Updater.UpdateStart(true);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"UpdateEvent 获取云端更新事件失败，ex {ex}");
            }
        }

        ScheduleTimer(DateTime.Now.AddMilliseconds(1000 * 10), _updateEventTimer);
    }

    public void Handle(UpdateMessage message)
    {
        try
        {
            _ = Updater.UpdateStart(true);
        }
        catch (Exception ex)
        {
            Log.Error($"UpdateListener Handle {ex}");
        }

    }
}