using System;
using System.Threading;
using log4net;
using PrinterService.Properties;
using PrinterService.Services;
using PrinterUtility.Util;

namespace PrinterService.Listener;

internal class AppErrorListener
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(AppErrorListener));

    private static int _errCount;
    private static int _maxError = 5;

    private static DateTime _preTiem = DateTime.Now;

    /// <summary>
    ///     异常超出次数后重启程序
    /// </summary>
    public static void Error()
    {
        var now = DateTime.Now;
        var difference = now - _preTiem;
        if (difference.TotalMinutes > 5)
        {
            _preTiem = now;
            Interlocked.Exchange(ref _errCount, 0);
        }

        Interlocked.Increment(ref _errCount);
        Log.Error($"异常次数。。。{_errCount}");
        // 异常超过三次 重新设置dns
        if (_errCount >= 3) DnsService.ResetDns();
        // 异常超出不再重启
        //if (_errCount >= _maxError)
        //{
        //    Environment.Exit(0);
        //}
    }

    public static void ResetDns()
    {
        var url = Settings.Default.API_URL;
        var domain = DomainUtil.RemoveProtocolAndTrailingSlash(url);
        //_ = DNSResolver.DNSServers(domain);
    }
}