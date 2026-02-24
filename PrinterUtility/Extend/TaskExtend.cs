#nullable enable
using System;
using System.Threading.Tasks;

namespace PrinterUtility.Extend;

public static class TaskExtend
{
    /// <summary>
    ///     同步方法内部调用异步方法扩展实现
    /// </summary>
    /// <param name="task"></param>
    /// <param name="onCompleted"></param>
    /// <param name="onError"></param>
    public static async void SafeFireAndForget(this Task task, Action? onCompleted = null,
        Action<Exception>? onError = null)
    {
        try
        {
            await task;
            onCompleted?.Invoke();
        }
        catch (Exception ex)
        {
            onError?.Invoke(ex);
        }
    }
}