using System;
using System.Collections.Concurrent;
using log4net;
using PrinterUtility.Db;
using PrinterUtility.Print;

namespace PrinterUtility.queue;

public class ErrorQueue
{
    private static readonly ILog log = LogManager.GetLogger(typeof(ErrorQueue));

    // 单例实例
    private static readonly Lazy<ErrorQueue> instance = new(() => new ErrorQueue());

    // 线程安全的队列
    private readonly ConcurrentQueue<string> errorQueue;

    // 私有构造函数，防止外部实例化
    private ErrorQueue()
    {
        errorQueue = new ConcurrentQueue<string>();
    }

    // 获取单例实例
    public static ErrorQueue Instance => instance.Value;

    // 向队列中添加错误信息
    public void LogError(string error)
    {
        log.Info($"======start==={error}");
        errorQueue.Enqueue(error);
        log.Info($"======end==={error}");
    }

    /// <summary>
    ///     向SQLite数据库中写错误
    /// </summary>
    /// <param name="error"></param>
    public void LogErrorDb(PrinterError error)
    {
        log.Info($"{error} 往数据库里写");
        MySqLite.InsertErrorQueue(error);
    }

    // 从队列中读取所有错误信息
    public string[] GetAllErrors()
    {
        var errors = new ConcurrentQueue<string>();

        while (errorQueue.TryDequeue(out var error)) errors.Enqueue(error);

        return errors.ToArray();
    }

    // 打印所有错误信息
    public void PrintAllErrors()
    {
        while (errorQueue.TryDequeue(out var error)) Console.WriteLine(error);
    }
}