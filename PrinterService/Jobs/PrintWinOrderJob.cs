using Autofac;
using log4net;
using MediatR;
using PdfPrintingNet;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Listener;
using PrinterService.MediatR.Notification;
using PrinterService.MediatR.Request;
using PrinterService.Services;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Printing;
using System.Threading.Tasks;
using static PdfPrintingNet.PdfPrint;
using Settings = PrinterService.Properties.Settings;
using TaskStatus = PrinterCommon.Models.DbModel.TaskStatus;
namespace PrinterService.Jobs
{
    internal class PrintWinOrderJob
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrintWinOrderJob));
        private static IMediator mediator = ServiceLocator.GetService<IMediator>();
        private static readonly PrinterJobService JobService = AutofacConfig.Container.Resolve<PrinterJobService>();
        private static readonly NewPrintJobRemoveListener RemoveListener = AutofacConfig.Container.Resolve<NewPrintJobRemoveListener>();
        private static readonly PrinterJobsSyncListener SyncListener = AutofacConfig.Container.Resolve<PrinterJobsSyncListener>();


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

        private readonly PrintWinJob _printWinJob;
        private readonly PrintJobs _printJob;

        public PrintWinOrderJob(PrintWinJob printWinJob, PrintJobs printJobs)
        {
            _printWinJob = printWinJob;
            _printJob = printJobs;
        }

        public static bool CanAdobe(JobSetting jobSetting)
        {
            try
            {
                return string.IsNullOrEmpty(jobSetting.MediaType) || jobSetting.MediaType.Contains(LangHelper.GetLocalizedString("Plain", "MediaType"))
                    || jobSetting.MediaType.Contains(LangHelper.GetLocalizedString("AutoSelect", "MediaType"))
                    || jobSetting.MediaType.Contains(LangHelper.GetLocalizedString("Default", "MediaType"))
                    ;
                //var ext = Path.GetExtension(localPath);
                //if (string.Equals(ext, ".pdf", StringComparison.OrdinalIgnoreCase))
                //{

                //    //using var pdf = PdfReader.Open(localPath);
                //    //int totalPages = pdf.PageCount; // 获取 PDF 总页数
                //    ////// 校验 Duplex、OutputColor 和 LayoutType
                //    ////bool isDuplexValid = string.IsNullOrEmpty(jobSetting.Duplex) || jobSetting.Duplex == "OneSided";
                //    ////bool isColorValid = string.IsNullOrEmpty(jobSetting.OutputColor) || jobSetting.OutputColor == "Color";
                //    ////bool isLayoutValid = string.IsNullOrEmpty(jobSetting.LayoutType) || jobSetting.LayoutType == "Normal";

                //    //// 校验 PageRange
                //    //bool isPageRangeValid = string.IsNullOrEmpty(jobSetting.PageRange) || IsValidPageRange(jobSetting.PageRange, totalPages);
                //    //return true;
                //}
            }
            catch (Exception ex)
            {
                Log.Error($"CanAdobe {ex}");
                return false;
            }

            //return false;
        }

        public async Task<bool> StatPrint()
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
                }
                if (!string.IsNullOrEmpty(_printJob.JobSetting.MediaType) && _printJob.JobSetting.MediaType != LangHelper.GetLocalizedString("Default", "MediaType"))
                    SetPageMediaType(_printWinJob.PrinterName, _printJob.JobSetting.MediaType);

                #region 图片文件转成pdf 两台打印机的打印出的大小不一致

                var ext = Path.GetExtension(_printJob.LocalPath).ToLowerInvariant();
                switch (ext)
                {
                    // 热升华 证件照 1寸 0.9375
                    // 热升华 证件照 小寸 0.9375
                    // 热升华 证件照 大1寸 0.9375
                    // 热升华 证件照 2寸 0.9375
                    // 热升华 证件照 小2寸 0.9375
                    // 热升华 证件照 大2寸 0.9375
                    // 热升华 证件照 3寸 0.9375
                    // 热升华 证件照 4寸 0.9375
                    // 热升华 证件照 5寸 0.95

                    // 热升华 证件照 5寸 0.9378
                    case ".png" or ".jpeg" or ".jpg" or ".bmp":
                        float scaleX = Settings.Default.ScaleFactorX;
                        float scaleY = Settings.Default.ScaleFactorY;
                        if (_printJob.JobSetting.Extend is { FineTuningIdPhoto: "1" })
                        {
                            scaleX = 0.937f;
                            scaleY = 0.942f;
                            _printJob.LocalPath = await PrintImageJob.ConvertToPdf(_printJob.DeviceName, _printJob.LocalPath, scaleX, scaleY);
                        }
                        else
                        {
                            _printJob.LocalPath = await PrintImageJob.ConvertToA4Pdf(_printJob.DeviceName, _printJob.LocalPath, scaleX, scaleY);
                        }
                        //File.ReadAllBytes(_printJob.LocalPath);
                        Log.Info($"转换结果：{_printJob.LocalPath}");
                        break;
                }

                #endregion
                if (PrintJobCancelService.IsCanceled(_printJob.Id))
                {
                    // 打印任务取消
                    Log.Info($"PrintWinOrderJob 打印任务取消{_printJob.Id}");
                    return true;
                }
                var res = await PrintPdf(printerSetting);
                Log.Info($"打印结束=={res}");
                return res;
            }
            catch (Exception ex) when (ex.Message == "StartDoc call failed. Error 1905: 已删除指定的打印机。")
            {
                PrintFailure(LangHelper.GetLocalizedString("PrinterNotFound", formatArgs: _printWinJob.PrinterName));
            }
            catch (Exception ex)
            {
                Log.Error($"StatPrint:Fail {ex} ");
                PrintFailure(ex.Message);
            }
            return false;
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

        private async Task BeginPrint(int jobId)
        {
            await mediator.Publish(new JobAddedNotification { WinJobId = _printWinJob.Id, Id = _printJob.Id, JobId = jobId, PrinterName = _printWinJob.PrinterName });
            #region 
            // 打印机添加新任务
            NamedPipeService.SendQueueNewJob(_printWinJob.PrinterName);
            #endregion
            // 部分打印机打印完成过快，放在这里执行已发送打印机
            #region 已发送至打印机
            _printJob.TaskStatus = TaskStatus.SendToPrinter;
            _printJob.Information = LangHelper.GetLocalizedString("TaskStatus_SendToPrinter");
            NamedPipeService.UpdatePendingPrintTask(_printJob);
            #endregion
            Log.Info("BeginPrintHandler：" + _printJob.Id);
            await JobService.UpdateStatusBeginPrint(_printJob.Id);

            RemoveListener.RegisterHandler(_printJob.Id, SuccessAction, TimeoutAction);
            if (!string.IsNullOrEmpty(_printJob.JobSetting.Extend?.OrderNumber))
            {
                _ = mediator.Send(new StartRecordOrderRequest() { OrderJobId = _printJob.JobSetting.Extend?.OrderNumber });
            }
        }

        private async void BeginPrintHandler(object sender, DocumentPrintBeginEventArgs e)
        {
            await BeginPrint(e.JobId);
        }

        private void TimeoutAction(string jobId)
        {
            #region 打印超时
            _printJob.TaskStatus = TaskStatus.Timeout;
            //printJob.Information = LangHelper.GetLocalizedString("PrintTimeout");
            NamedPipeService.UpdatePendingPrintTask(_printJob);
            #endregion
        }

        private void SuccessAction(string jobId)
        {
            #region 打印份数更新
            _printJob.TaskStatus = TaskStatus.Printing;
            _printJob.PrintedCopies = _printJob.PrintedCopies + 1;
            NamedPipeService.UpdatePendingPrintTask(_printJob);
            #endregion
        }


        // 打印pdf
        private async Task<bool> PrintPdf(PrinterSetting printerSetting)
        {
            var pdfFilePath = _printJob.LocalPath;
            var fullPath = Path.GetFullPath(pdfFilePath);

            var pdfPrint = new PdfPrint("93701560", "g/4JFMjn6Kv2jmBSKcuys7sS36TlrC4cL9ns1Nr3ATRC5sf7uKioYeCwdq/YtQSPSaPx2LVZrnnhpgtFPMk7c0i9pUuAjMYYuC7PQ5p2Mc0=");
            pdfPrint.DocumentPrintBegin += BeginPrintHandler;
            PdfPrinterInfo.SetPrinterSetting(pdfPrint, printerSetting);
            // 部分打印机打印多份不生效，这里将多份打印任务逐次发送至打印机
            pdfPrint.Copies = 1;
            Status result;
            if (Settings.Default.UseAdobe && AdobeAcrobatPrintJob.HasAdobe && CanAdobe(_printJob.JobSetting))
            {
                var resultMessage = "";
                result = pdfPrint.PrintWithAdobe(fullPath, ref resultMessage);
                if (resultMessage.Contains("Finished"))
                {
                    var removeListener = AutofacConfig.Container.Resolve<NewPrintJobRemoveListener>();
                    var jobId = removeListener.GetLastJobIdByPrinterName(_printWinJob.PrinterName);
                    if (jobId > 0)
                    {
                        await BeginPrint(jobId);
                    }
                    else
                    {
                        await mediator.Publish(new PrintedNotification { Document = _printWinJob.OrderJobId, JobId = jobId, PrinterName = _printWinJob.PrinterName });
                    }
                }
                Debug.WriteLine($"PrintWithAdobe {resultMessage}");
            }
            else
            {

                result = pdfPrint.Print(fullPath, "", _printJob.Id);
            }
            if (result == Status.OK)
            {
                return true;
            }
            else
            {
                #region 打印失败
                _printJob.TaskStatus = TaskStatus.PrintFail;
                var message = GetChineseTranslation(result);
                _printJob.Information = message;
                NamedPipeService.UpdatePendingPrintTask(_printJob);
                #endregion
            }
            return false;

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
            printerSettings.PrinterName = _printWinJob.PrinterName;
            printerSettings.FileName = _printJob.Id;
            printerSettings.Duplex = _printJob.JobSetting.Duplex;
            printerSettings.Pages =
                string.IsNullOrEmpty(_printWinJob.PageRange) ? "" : _printWinJob.PageRange;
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
            printerSettings.PrinterName = _printWinJob.PrinterName;
            printerSettings.FileName = _printJob.Id;
            printerSettings.PaperSource = _printJob.JobSetting.Bin;
            printerSettings.PaperSize = _printJob.JobSetting.Paper;
            printerSettings.Duplex = _printJob.JobSetting.Duplex;
            printerSettings.Pages =
                string.IsNullOrEmpty(_printWinJob.PageRange) ? "" : _printWinJob.PageRange;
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

                //var mediaType = (PageMediaType)Enum.Parse(typeof(PageMediaType), mediaTypeKey);

                if (!Enum.TryParse(mediaTypeKey, out PageMediaType mediaType))
                {
                    Log.Warn($"无法解析 PageMediaType 枚举: {mediaTypeKey}");
                    return;
                }
                if (printCapabilities.PageMediaTypeCapability.Contains(mediaType))
                {
                    if (printTicket.PageMediaType != mediaType)
                    {
                        printTicket.PageMediaType = mediaType;
                        queue.UserPrintTicket = printTicket;
                        queue.Commit();
                        Log.Info($"已设置纸张类型为: {mediaType}");
                    }
                }
                //else
                //{
                //    Log.Info($"mediaType:{PageMediaType.Plain}");
                //    printTicket.PageMediaType = PageMediaType.Plain;
                //}
            }
            catch (Exception e)
            {
                Log.Error("SetPageMediaType", e);
            }
        }


    }
}
