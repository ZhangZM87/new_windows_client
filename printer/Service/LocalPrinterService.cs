using HandyControl.Controls;
using log4net;
using Printer.Library;
using PrinterCommon.Models.DbModel;
using PrinterCore.Utils;
using PrinterUtility.Db;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Printing;
using System.Threading.Tasks;

namespace Printer.Service;


internal class LocalPrinterService(IFreeSql dbContext) : BaseServiceAsync<LocalPrinter, int>(dbContext)
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(LocalPrinterService));

    //保存打印任务
    public async Task<int> BatchInsert(List<LocalPrinter> printers)
    {
        var task = await this.BatchCreate(printers);
        return task;

    }



    //获取所有本地打印机
    public async Task<List<LocalPrinter>> GetAllPrinters()
    {

        return await this.ListAll();

    }

    public async Task GetLocalPrinterSetting()
    {
        var localPrinterList = new List<LocalPrinter>();
        // 获取本地打印服务器
        var printServer = new LocalPrintServer();
        // 获取所有打印队列
        using var printQueues = printServer.GetPrintQueues();
        // 创建一个用于显示打印任务的列表
        foreach (var queue in printQueues)
        {
            try
            {
                Log.Info($"获取打印机{queue.Name}信息");
                // 使用 log4net 记录打印队列信息
                var localPrinter = GetPrinterConfig(queue);
                localPrinterList.Add(localPrinter);
            }
            catch (Exception ex)
            {
                Log.Error(ex);

                Growl.Error(LangHelper.GetLocalizedString("GetPrinterPropertysErrorMessage", formatArgs: queue.Name));
            }


        }
        await ClearTable();
        await BatchInsert(localPrinterList);
    }

    public LocalPrinter GetPrinterConfig(PrintQueue queue)
    {
        using var printDocument = new PrintDocument();
        var name = queue.Name;
        printDocument.PrinterSettings.PrinterName = name;

        // 获取打印机纸张大小
        var paperNames = new List<string> { LangHelper.GetLocalizedString("Default", "MediaType") };
        paperNames.AddRange(printDocument.PrinterSettings.PaperSizes.Cast<PaperSize>()
            .Select(paperSize => paperSize.PaperName));


        // 获取打印机功能
        PrintCapabilities capabilities = queue.GetPrintCapabilities();

        var mediaTypes = new List<string>();

        // 获取介质类型（纸张类型）
        if (capabilities.PageMediaTypeCapability != null)
        {
            mediaTypes.AddRange(capabilities.PageMediaTypeCapability.Select(m => m.ToString()));
        }
        var dpiList = new List<int>();

        if (capabilities?.PageResolutionCapability != null)
        {
            foreach (var res in capabilities.PageResolutionCapability)
            {
                if (res.X.HasValue)
                {
                    dpiList.Add(res.X.Value);
                }
            }
        }

        var distinctDpiList = dpiList.Distinct().OrderBy(x => x).Select(x => x.ToString()).ToList();

        // 获取打印机纸张来源
        var sourceNames = printDocument.PrinterSettings.PaperSources.Count > 0
            ? printDocument.PrinterSettings.PaperSources.Cast<PaperSource>()
                .Select(paperSource => paperSource.SourceName).ToList()
            : [LangHelper.GetLocalizedString("AutoSelect", "MediaType")];

        //sourceNames.Insert(0, "暂不支持");

        // 获取打印机分辨率
        var resolutionNames = new List<string> { LangHelper.GetLocalizedString("Default", "MediaType") };
        resolutionNames.AddRange(printDocument.PrinterSettings.PrinterResolutions.Cast<PrinterResolution>()
            .Select(resolution => resolution.Kind.ToString()));
        var printerDriver = LocalPrintUtil.GetPrinterDriver(queue);

        return new LocalPrinter
        {
            Name = name,
            PaperSource = sourceNames,
            PaperSize = paperNames,
            PrinterResolution = resolutionNames,
            PrinterDriver = printerDriver,
            MediaTypes = mediaTypes,
            SupportedDpi = distinctDpiList,
            PrinterDriverName = queue.QueueDriver.Name
        };
    }

    private async Task ClearTable()
    {
        await base.Clear(false);
    }
}