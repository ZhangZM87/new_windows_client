using System.Collections.Concurrent;
using log4net;

namespace PrinterService.Queue;

public class JobsQueue
{
    private static ConcurrentQueue<string> concurrentQueue = new();
    private static readonly ILog log = LogManager.GetLogger(typeof(JobsQueue));

    public static bool EnqueueItems(string id)
    {
        concurrentQueue.Enqueue(id);
        log.Info("EnqueueItems:" + id);
        return true;
    }

    public static string DequeueItems()
    {
        string result = null;
        if (!concurrentQueue.IsEmpty) concurrentQueue.TryDequeue(out result);
        return result;
    }

    public static void RemoveItem(string valueToRemove)
    {
        var tempArray = concurrentQueue.ToArray();
        concurrentQueue = new ConcurrentQueue<string>();

        foreach (var item in tempArray)
            if (item != valueToRemove)
                concurrentQueue.Enqueue(item);
    }
}