using Autofac;
using log4net;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Dto;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Helper;
using System;
using System.Collections.Generic;
using System.Printing;
using System.Threading.Tasks;
using Settings = PrinterService.Properties.Settings;

namespace PrinterService.Services;

internal class PrinterStatusService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterStatusService));

    private static readonly CloudPrinterService CloudPrinterService = AutofacConfig.Container.Resolve<CloudPrinterService>();

    private static readonly Dictionary<string, string> StatusTranslations = new()
    {
        { "IsWeaning", LangHelper.GetLocalizedString("IsWeaning") },
        { "IsWarmingUp", LangHelper.GetLocalizedString("IsWarmingUp") },
        { "IsInError", LangHelper.GetLocalizedString("IsInError") },
        { "IsServerUnknown", LangHelper.GetLocalizedString("IsServerUnknown") },
        { "IsManualFeedRequired", LangHelper.GetLocalizedString("IsManualFeedRequired") },
        { "IsCoverOpen", LangHelper.GetLocalizedString("IsCoverOpen") },
        { "IsDoorOpened", LangHelper.GetLocalizedString("IsDoorOpened") },
        { "IsPaperJammed", LangHelper.GetLocalizedString("IsPaperJammed") },
        { "IsOffline", LangHelper.GetLocalizedString("IsOffline") },
        { "IsTonerLow", LangHelper.GetLocalizedString("IsTonerLow") },
        { "IsOutOfPaper", LangHelper.GetLocalizedString("IsOutOfPaper") }
    };
    /// <summary>
    ///     更新云端打印机状态
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public static async Task UpdatePrinterStatus(ICollection<PushDeviceStatusDto> data)
    {
        try
        {
            var url = "/api/cloud/win/printerStatus";
            var postData = new { sn = Settings.Default.DeviceSn, printer = data };
            var result = await CurlClient.PostAsync<ResultSuccess>(url, postData);
        }
        catch (Exception ex)
        {
            Log.Error("GetPrinterStatus" + ex.Message);
        }
    }


    public static async Task<CloudPrinter> GetPrinterStatus(CloudPrinter printer)
    {
        try
        {
            var printerName = printer.PrinterName;
            Log.Info($"获取本地打印机{printerName}---------------------begin");
            // 创建本地打印服务器对象

            //using (PrintServer ps = new PrintServer())
            //{
            //    using (PrintQueue queue = new PrintQueue(ps, printerName))
            //    {
            //        queue.Refresh();
            //        return CloudPrinterService.Parse(queue, Properties.Settings.Default.DeviceSn);
            //    }
            //}


            using var printServer = new LocalPrintServer();
            // 获取本地打印机队列集合
            using var printQueues = printServer.GetPrintQueues();
            // 遍历打印机队列并获取状态信息
            foreach (var printQueue in printQueues)
            {
                if (printQueue.Name != printerName) continue;
                // 在UI中显示打印机名称和状态信息
                printQueue.Refresh();
                var cloudPrinter = await CloudPrinterService.Parse(printQueue,printer);
                if (cloudPrinter == null) continue;
                Log.Info($"获取本地打印机{printerName}---------------------end");
                return cloudPrinter;
            }

            Log.Info($"未找到本地打印机{printerName}---------------------end");
        }
        catch (Exception ex)
        {
            Log.Error("GetPrinterStatus" + ex.Message);
        }

        return null;
    }




    /// <summary>
    /// 根据属性名获取翻译
    /// </summary>
    /// <param name="propertyName">属性名称</param>
    /// <returns>翻译后的文本</returns>
    public static string GetPrinteStatusTranslation(CloudPrinter printer)
    {
        var statuses = new List<string>();

        if (printer.IsWeaning > 0)
            statuses.Add(LangHelper.GetLocalizedString("IsWeaning"));

        if (printer.IsInError > 0)
            statuses.Add(LangHelper.GetLocalizedString("IsInError"));

        if (printer.IsServerUnknown > 0)
            statuses.Add(LangHelper.GetLocalizedString("IsServerUnknown"));

        if (printer.IsCoverOpen > 0)
            statuses.Add(LangHelper.GetLocalizedString("IsCoverOpen"));

        if (printer.IsDoorOpened > 0)
            statuses.Add(LangHelper.GetLocalizedString("IsDoorOpened"));

        if (printer.IsPaperJammed > 0)
            statuses.Add(LangHelper.GetLocalizedString("IsPaperJammed"));

        if (printer.IsOffline > 0)
            statuses.Add(LangHelper.GetLocalizedString("IsOffline"));

        if (printer.IsOutOfPaper > 0)
            statuses.Add(LangHelper.GetLocalizedString("IsOutOfPaper"));

        return statuses.Count > 0 ? string.Join(", ", statuses) : LangHelper.GetLocalizedString("PrinterUnknownStatus");
    }
}