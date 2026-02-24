using System;
using System.Threading.Tasks;
using log4net;
using PrinterUtility.Config;
using PrinterUtility.Util;

namespace Printer.Config;

internal class TimeSyncConfig : IInitialize
{
    private static readonly ILog log = LogManager.GetLogger(typeof(TimeSyncConfig));

    public void Initialize()
    {
        Task.Run(async () =>
        {
            try
            {
                log.Info($"时间同步开始，当前时间{DateTime.Now}");
                await TimeSyncUtility.SyncTimeAsync();
                //TimeSyncUtil.SyncTime();
                log.Info($"时间同步开始，当前时间{DateTime.Now}");
            }
            catch (Exception ex)
            {
                log.Error($"时间同步失败，当前时间{DateTime.Now}，err{ex.Message}");
            }
        });
    }

    public int Order()
    {
        return 0;
    }
}