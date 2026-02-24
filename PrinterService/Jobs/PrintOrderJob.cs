using Autofac;
using log4net;
using MediatR;
using PdfPrintingNet;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Interfaces;
using PrinterService.Listener;
using PrinterService.MediatR.Notification;
using PrinterService.Properties;
using PrinterService.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Printing;
using System.Threading;
using System.Threading.Tasks;
using static PdfPrintingNet.PdfPrint;
using Settings = PrinterService.Properties.Settings;
using TaskStatus = PrinterCommon.Models.DbModel.TaskStatus;

namespace PrinterService.Jobs;

public class PrintOrderJob : IPrintJobLogInterface
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrintOrderJob));
    private static IMediator mediator = ServiceLocator.GetService<IMediator>();
    private static readonly PrinterJobService JobService = AutofacConfig.Container.Resolve<PrinterJobService>();
    private static readonly NewPrintJobRemoveListener RemoveListener = AutofacConfig.Container.Resolve<NewPrintJobRemoveListener>();
    private static readonly PrinterJobsSyncListener SyncListener = AutofacConfig.Container.Resolve<PrinterJobsSyncListener>();
    //private static readonly PrintJobStatusChangeListener PrintJobStatusChangeListener = AutofacConfig.Container.Resolve<PrintJobStatusChangeListener>();

    //private readonly Dictionary<string, string> PaperTypes = new()
    //{
    //    { "AutoSelect", "自动选择" },
    //    { "Archival", "存档" },
    //    { "BackPrintFilm", "背面印刷薄膜" },
    //    { "Bond", "书写纸" },
    //    { "CardStock", "卡纸" },
    //    { "Continuous", "连续纸" },
    //    { "EnvelopePlain", "普通信封" },
    //    { "EnvelopeWindow", "透明窗口信封" },
    //    { "Fabric", "布料" },
    //    { "HighResolution", "高分辨率" },
    //    { "Label", "标签" },
    //    { "MultiLayerForm", "多层表格" },
    //    { "MultiPartForm", "多部分表格" },
    //    { "Photographic", "照片纸" },
    //    { "PhotographicFilm", "照片胶片" },
    //    { "PhotographicGlossy", "光面照片纸" },
    //    { "PhotographicHighGloss", "高光面照片纸" },
    //    { "PhotographicMatte", "哑光照片纸" },
    //    { "PhotographicSatin", "缎面照片纸" },
    //    { "PhotographicSemiGloss", "半光面照片纸" },
    //    { "Plain", "普通纸" },
    //    { "Screen", "屏幕" },
    //    { "ScreenPaged", "分页屏幕" },
    //    { "Stationery", "文具" },
    //    { "TabStockFull", "全尺寸标签纸" },
    //    { "TabStockPreCut", "预切标签纸" },
    //    { "Transparency", "透明胶片" },
    //    { "TShirtTransfer", "T恤转印纸" },
    //    { "Default", "默认纸张" }
    //};

    private readonly Dictionary<string, string> PaperTypes = new()
    {
        { "AutoSelect", LangHelper.GetLocalizedString("AutoSelect",  "MediaType") },
        { "Archival", LangHelper.GetLocalizedString("Archival","MediaType")  },
        { "BackPrintFilm", LangHelper.GetLocalizedString("BackPrintFilm","MediaType")  },
        { "Bond", LangHelper.GetLocalizedString("Bond","MediaType")  },
        { "CardStock", LangHelper.GetLocalizedString("CardStock","MediaType") },
        { "Continuous", LangHelper.GetLocalizedString("Continuous","MediaType")  },
        { "EnvelopePlain", LangHelper.GetLocalizedString("EnvelopePlain","MediaType")  },
        { "EnvelopeWindow", LangHelper.GetLocalizedString("EnvelopeWindow","MediaType")  },
        { "Fabric", LangHelper.GetLocalizedString("Fabric","MediaType")  },
        { "HighResolution", LangHelper.GetLocalizedString("HighResolution","MediaType") },
        { "Label", LangHelper.GetLocalizedString("Label","MediaType") },
        { "MultiLayerForm", LangHelper.GetLocalizedString("MultiLayerForm","MediaType")  },
        { "MultiPartForm", LangHelper.GetLocalizedString("MultiPartForm","MediaType")  },
        { "Photographic",LangHelper.GetLocalizedString("Photographic","MediaType") },
        { "PhotographicFilm", LangHelper.GetLocalizedString("PhotographicFilm","MediaType")  },
        { "PhotographicGlossy", LangHelper.GetLocalizedString("PhotographicGlossy","MediaType")  },
        { "PhotographicHighGloss", LangHelper.GetLocalizedString("PhotographicHighGloss","MediaType") },
        { "PhotographicMatte",LangHelper.GetLocalizedString("PhotographicMatte","MediaType")  },
        { "PhotographicSatin",LangHelper.GetLocalizedString("PhotographicSatin","MediaType")  },
        { "PhotographicSemiGloss", LangHelper.GetLocalizedString("PhotographicSemiGloss","MediaType") },
        { "Plain", LangHelper.GetLocalizedString("Plain","MediaType")  },
        { "Screen", LangHelper.GetLocalizedString("Screen","MediaType")  },
        { "ScreenPaged", LangHelper.GetLocalizedString("ScreenPaged","MediaType")  },
        { "Stationery", LangHelper.GetLocalizedString("Stationery","MediaType")  },
        { "TabStockFull", LangHelper.GetLocalizedString("TabStockFull","MediaType")  },
        { "TabStockPreCut", LangHelper.GetLocalizedString("TabStockPreCut","MediaType")  },
        { "Transparency", LangHelper.GetLocalizedString("Transparency","MediaType")  },
        { "TShirtTransfer", LangHelper.GetLocalizedString("TShirtTransfer","MediaType")  },
        { "Default", LangHelper.GetLocalizedString("Default","MediaType")  }
    };

    private readonly PrintJobs _printJob;
    private int _copies = 1;

    /// <summary>
    ///     已打印份数
    /// </summary>
    private int _printedCopies;


    public PrintOrderJob(PrintJobs job)
    {
        _printJob = job;
    }

    public async Task StatPrint()
    {
        try
        {
            PrinterSetting printerSetting;
            if (_printJob.JobSetting.DefaultSetting)
            {
                printerSetting = GetDefaultPrinterSetting();
            }
            else
            {
                printerSetting = GetPrinterSettings();
                if (!string.IsNullOrEmpty(_printJob.JobSetting.MediaType) && _printJob.JobSetting.MediaType != "默认纸张")
                    SetPageMediaType(_printJob.DeviceName, _printJob.JobSetting.MediaType);
            }

            #region 图片文件转成pdf 两台打印机的打印出的大小不一致

            var ext = Path.GetExtension(_printJob.LocalPath).ToLowerInvariant();
            switch (ext)
            {
                case ".png" or ".jpeg" or ".jpg" or ".bmp":
                    _printJob.LocalPath = PrintImageJob.ConverPdf(_printJob.DeviceName, _printJob.LocalPath);
                    //File.ReadAllBytes(_printJob.LocalPath);
                    Log.Info($"转换结果：{_printJob.LocalPath}");
                    break;
            }

            #endregion

            var res = await PrintPdf(printerSetting);
            Log.Info($"打印结束=={res}");
        }
        catch (Exception ex) when (ex.Message == "StartDoc call failed. Error 1905: 已删除指定的打印机。")
        {
            PrintFailure(LangHelper.GetLocalizedString("PrinterNotFound", formatArgs: _printJob.DeviceName));
        }
        catch (Exception ex)
        {
            Log.Error($"StatPrint:Fail {ex} ");
            PrintFailure(ex.Message);
        }
    }

    private void PrintFailure(string message)
    {
        _printJob.Status = 0;
        _ = JobService.Update(_printJob);
        UpdateOrderStatus();

        #region 打印失败

        _printJob.TaskStatus = TaskStatus.PrintFail;
        _printJob.Information = message;
        NamedPipeService.UpdatePendingPrintTask(_printJob);

        #endregion
    }

    //更新状态
    private async void UpdateOrderStatus()
    {
        try
        {
            var url = "/api/cloud/win/confirmPrintJob";
            var postData = new
            { sn = Settings.Default.DeviceSn, job_id = _printJob.Id, status = _printJob.Status, msg = "提交打印机失败" };
            await CurlClient.PostAsync<ResultSuccess>(url, postData);
        }
        catch (Exception exception)
        {
            // ignored
            Log.Error($"UpdateOrderStatus 异常{exception}");
        }
    }

    private async void BeginPrintHandler(object sender, DocumentPrintBeginEventArgs e)
    {
        await mediator.Publish(new JobAddedNotification { Id = _printJob.Id, JobId = e.JobId, PrinterName = _printJob.DeviceName });
        if (_printedCopies == 0)
        {
            #region 
            // 打印机添加新任务
            NamedPipeService.SendQueueNewJob(_printJob.DeviceName);
            #endregion
            // 部分打印机打印完成过快，放在这里执行已发送打印机
            #region 已发送至打印机
            _printJob.TaskStatus = TaskStatus.SendToPrinter;
            _printJob.Information = LangHelper.GetLocalizedString("TaskStatus_SendToPrinter");
            NamedPipeService.UpdatePendingPrintTask(_printJob);
            #endregion
            // todo 打印多份目前之监听了第一份的
            // 注册打印状态监听事件
            //PrintJobStatusChangeListener.RegisterHandler(e.JobId, (status, page) =>
            //{
            //    var descriptionOrString = status.ToDescriptionString();
            //    printJob.Information = descriptionOrString;
            //    printJob.PrintedPages = page;

            //    #region

            //    NamedPipeService.UpdatePendingPrintTask(printJob);

            //    #endregion

            //    Log.Info("RegisterHandler：" + printJob.Id);
            //});

            Log.Info("BeginPrintHandler：" + _printJob.Id);
            await JobService.UpdateStatusBeginPrint(_printJob.Id);

        }
        else
        {
            #region 打印份数

            _printJob.TaskStatus = TaskStatus.Printing;
            _printJob.PrintedCopies = _printedCopies;
            NamedPipeService.UpdatePendingPrintTask(_printJob);
            #endregion
        }
        RemoveListener.RegisterHandler(_printJob.Id, SuccessAction, TimeoutAction);

    }

    private void TimeoutAction(string jobId)
    {
        #region 打印超时
        _printJob.TaskStatus = TaskStatus.Timeout;
        //printJob.Information = LangHelper.GetLocalizedString("PrintTimeout");
        NamedPipeService.UpdatePendingPrintTask(_printJob);
        #endregion
    }

    private async void SuccessAction(string jobId)
    {


        #region 打印份数更新

        Interlocked.Increment(ref _printedCopies);
        _printJob.PrintedCopies = _printedCopies;
        NamedPipeService.UpdatePendingPrintTask(_printJob);

        #endregion

        // 队列任务完成后再变更状态完成
        if (_printedCopies >= _copies)
        {
            RemoveListener.UnRegisterHandler(jobId);
            // 取消打印任务状态监听
            //PrintJobStatusChangeListener.UnRegisterHandler(jobId);

            #region 打印完成

            _printJob.TaskStatus = TaskStatus.Printed;
            _printJob.Information = LangHelper.GetLocalizedString(nameof(Lang.TaskStatus_Printed));
            _printJob.Status = 1;
            NamedPipeService.UpdatePendingPrintTask(_printJob);

            #endregion

            if (!await JobService.UpdateStatusEndPrint(_printJob.Id))
            {
                SyncListener.RegisterJob(_printJob.Id);
            }
            Log.Info("EndPrintHandler：" + _printJob.Id);
        }

        if (RemoveListener.IsEmpty)
        {
            #region

            await NamedPipeService.AllJobCompleted(_printJob.DeviceId);

            #endregion
        }
    }


    // 打印pdf
    private async Task<bool> PrintPdf(PrinterSetting printerSetting)
    {
        var pdfFilePath = _printJob.LocalPath;
        var fullPath = Path.GetFullPath(pdfFilePath);

        var pdfPrint = new PdfPrint("", "");
        pdfPrint.DocumentPrintBegin += BeginPrintHandler;
        PdfPrinterInfo.SetPrinterSetting(pdfPrint, printerSetting);
        _copies = printerSetting.Copies;

        for (var i = 0; i < _copies; i++)
        {
            // 部分打印机打印多份不生效，这里将多份打印任务逐次发送至打印机
            pdfPrint.Copies = 1;

            var result = pdfPrint.Print(fullPath, "", _printJob.Id);

            if (result == Status.OK)
            {
                continue;
            }

            #region 打印失败

            _printJob.TaskStatus = TaskStatus.PrintFail;
            var message = GetChineseTranslation(result);
            _printJob.Information = message;
            NamedPipeService.UpdatePendingPrintTask(_printJob);

            #endregion

            return false;
        }

        return true;
    }

    /// <summary>
    ///     打印状态
    /// </summary>
    /// <param name="status"></param>
    /// <returns></returns>
    private static string GetChineseTranslation(Status status)
    {
        return status switch
        {
            Status.OK => LangHelper.GetLocalizedString("const_0"),
            Status.FILE_DOESNT_EXIST => LangHelper.GetLocalizedString("FILE_DOESNT_EXIST"),
            Status.CANNOT_PRINT_FILE => LangHelper.GetLocalizedString("CANNOT_PRINT_FILE"),
            Status.PRINTER_DOESNT_EXIST => LangHelper.GetLocalizedString("PRINTER_DOESNT_EXIST"),
            Status.INVALID_DEVMOD => LangHelper.GetLocalizedString("INVALID_DEVMOD"),
            Status.NOT_AVAILABLE_PRINTER_PROPERTIES => LangHelper.GetLocalizedString("NOT_AVAILABLE_PRINTER_PROPERTIES"),
            Status.CANT_INITIALIZE_PRINTER => LangHelper.GetLocalizedString("CANT_INITIALIZE_PRINTER"),
            Status.INVALID_PDF => LangHelper.GetLocalizedString("INVALID_PDF"),
            Status.FILENAME_NOT_SET => LangHelper.GetLocalizedString("FILENAME_NOT_SET"),
            Status.PASSWORD_NOT_PROVIDED => LangHelper.GetLocalizedString("PASSWORD_NOT_PROVIDED"),
            Status.PASSWORD_INVALID => LangHelper.GetLocalizedString("PASSWORD_INVALID"),
            Status.UNKNOWN_ERROR => LangHelper.GetLocalizedString("UNKNOWN_ERROR"),
            Status.INVALID_PRINT_RANGE => LangHelper.GetLocalizedString("INVALID_PRINT_RANGE"),
            Status.PAGE_NUMBER_DOESNT_EXIST => LangHelper.GetLocalizedString("PAGE_NUMBER_DOESNT_EXIST"),
            Status.PRINTING_CANCELLED => LangHelper.GetLocalizedString("PRINTING_CANCELLED"),
            Status.INVALID_ADOBE_PRINT_RANGE => LangHelper.GetLocalizedString("INVALID_ADOBE_PRINT_RANGE"),
            Status.NOT_32_BIT => LangHelper.GetLocalizedString("NOT_32_BIT"),
            Status.INVALID_IMAGE_TYPE => LangHelper.GetLocalizedString("INVALID_IMAGE_TYPE"),
            _ => LangHelper.GetLocalizedString("UNKNOWN"),
        };
    }


    private PrinterSetting GetDefaultPrinterSetting()
    {
        var printerSettings = new PrinterSetting();
        printerSettings.PrinterName = _printJob.DeviceName;
        printerSettings.FileName = _printJob.Id;
        printerSettings.Duplex = _printJob.JobSetting.Duplex;
        printerSettings.Pages =
            string.IsNullOrEmpty(_printJob.JobSetting.PageRange) ? "" : _printJob.JobSetting.PageRange;
        printerSettings.Color = _printJob.JobSetting.OutputColor == "Color";
        printerSettings.PrintOrientation = false;
        printerSettings.IsContentCentered = true;
        printerSettings.IsAutoRotate = true;
        // 默认使用.net 内置api

        printerSettings.UseOldPrintingSystem = Properties.Settings.Default.UseOldPrintingSystem;
        //printerSettings.RbScaleShrink = true;
        printerSettings.RbScaleFit = true;

        printerSettings.Copies = GetCopies();
        return printerSettings;
    }

    private PrinterSetting GetPrinterSettings()
    {
        var printerSettings = new PrinterSetting();
        printerSettings.PrinterName = _printJob.DeviceName;
        printerSettings.FileName = _printJob.Id;
        printerSettings.PaperSource = _printJob.JobSetting.Bin;
        printerSettings.PaperSize = _printJob.JobSetting.Paper;
        printerSettings.Duplex = _printJob.JobSetting.Duplex;
        printerSettings.Pages =
            string.IsNullOrEmpty(_printJob.JobSetting.PageRange) ? "" : _printJob.JobSetting.PageRange;
        printerSettings.PrinterResolution = _printJob.JobSetting.MediaType;
        printerSettings.Color = _printJob.JobSetting.OutputColor == "Color";
        printerSettings.Copies = GetCopies();
        printerSettings.UseOldPrintingSystem = Properties.Settings.Default.UseOldPrintingSystem;
        printerSettings.PrintOrientation = false;
        printerSettings.IsContentCentered = true;
        printerSettings.IsAutoRotate = true;
        return printerSettings;
    }

    private short GetCopies()
    {
        if (!short.TryParse(_printJob.JobSetting.PrintCopiesNumber, out var result)) return result;
        if (result == 0)
            result = 1;
        return result;
    }

    //设置纸张类型
    private void SetPageMediaType(string printerName, string mediaTypeName)
    {
        try
        {
            using var ps = new PrintServer();
            using var queue = new PrintQueue(ps, printerName, PrintSystemDesiredAccess.AdministratePrinter);
            // 基于用户设置
            var printTicket = queue.UserPrintTicket;
            var printCapabilities = queue.GetPrintCapabilities();
            var mediaTypeKey = PaperTypes.FirstOrDefault(x => x.Value == mediaTypeName).Key;
            var mediaType = (PageMediaType)Enum.Parse(typeof(PageMediaType), mediaTypeKey);
            if (printCapabilities.PageMediaTypeCapability.Contains(mediaType))
            {
                Log.Info($"mediaType:{mediaType}");
                printTicket.PageMediaType = mediaType;
            }
            else
            {
                Log.Info($"mediaType:{PageMediaType.Plain}");
                printTicket.PageMediaType = PageMediaType.Plain;
            }

            queue.UserPrintTicket = printTicket;
            queue.Commit();
        }
        catch (Exception e)
        {
            Log.Error("SetPageMediaType", e);
        }
    }
}