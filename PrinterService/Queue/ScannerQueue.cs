using System.Collections.Concurrent;
using log4net;

namespace PrinterService.Queue;

public class ScannerQueue
{
    private static ConcurrentQueue<string> concurrentQueue = new();
    private static readonly ILog log = LogManager.GetLogger(typeof(ScannerQueue));

    public static bool EnqueueItems(string path)
    {
        concurrentQueue.Enqueue(path);
        log.Info("ScannerQueue:" + path);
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