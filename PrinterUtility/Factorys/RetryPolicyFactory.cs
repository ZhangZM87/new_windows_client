using log4net;
using Polly;
using Polly.Retry;
using System;
using System.Threading.Tasks;

namespace PrinterUtility.Factorys;

public class RetryPolicyFactory
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(RetryPolicyFactory));
    public static readonly AsyncRetryPolicy RetryPolicy = Policy
    .Handle<Exception>()
    .WaitAndRetryForeverAsync(
        sleepDurationProvider: _ => TimeSpan.FromSeconds(5),
        onRetryAsync: async (exception, retryCount, context) =>
        {
            Log.Error($"""
                ❗打印重试中...
                    ▶ 异常类型: {exception.GetType().Name}
                    ▶ 异常信息: {exception.Message}
                    ▶ 异常方法: {exception.TargetSite}
                    ▶ 异常堆栈: {exception.StackTrace}
                """);
            await Task.CompletedTask;
        });
}
