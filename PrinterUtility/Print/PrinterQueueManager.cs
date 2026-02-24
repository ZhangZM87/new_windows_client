using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using log4net;
using Newtonsoft.Json;

namespace PrinterUtility.Print;

public class PrinterQueueManager
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterQueueManager));

    public static List<Tuple<int, string, string>> ListPrinterQueueJob(string printName = "")
    {
        //PrintJobStatus
        var list = new List<Tuple<int, string, string>>();
        var printServer = new LocalPrintServer();

        // 获取所有打印队列
        var printQueues = printServer.GetPrintQueues();

        // 遍历所有打印队列
        foreach (var printQueue in printQueues)
        {
            var tempList = PrinterJobHelper.ListPrinterQueueJob(printQueue.Name);
            list.AddRange(tempList);
        }

        if (list.Any()) log.Info(JsonConvert.SerializeObject(list));
        return list;
    }
}