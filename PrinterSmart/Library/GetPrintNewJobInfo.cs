using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using Newtonsoft.Json;
using PrinterCore.Library;
using PrinterCore.Model.WinModel;
using PrinterSmart.Message;
using PrinterSmart.Models;
using PrinterSmart.Properties;
using PrinterSmart.Services;
using PrinterUtility.Util;

namespace PrinterSmart.Library;

internal class GetPrintNewJobInfo
{
    // Constants
    public const int PRINTER_ALL_ACCESS = 0x000F003F;
    public const int IDOK = 1;
    public const int DM_ORIENTATION = 0x00000001;
    public const int DM_IN_BUFFER = 0x00000001;
    public const int DM_OUT_BUFFER = 0x00000002;
    public const int HWND_BROADCAST = 0xFFFF;
    public const int WM_DEVMODECHANGE = 0x0018;
    public const uint SMTO_NORMAL = 0x0000;
    public const int WM_USER = 0x0400;
    private const int ERROR_INSUFFICIENT_BUFFER = 122;
    private static readonly ILog log = LogManager.GetLogger(typeof(GetPrintNewJobInfo));
    private static readonly IMessenger messenger = App.Container?.Resolve<IMessenger>();


    public static int GetPrintJob(string szPrinterName, uint jobId, int type, ManagementObject printJob, ref bool init)
    {
        var hPrinter = PrinterIntptrs.GetOrOpenPrinter(szPrinterName);
        if (hPrinter != IntPtr.Zero)
            return EnumerateJobs(hPrinter, jobId, type, printJob, ref init);
        var error = Marshal.GetLastWin32Error();
        Debug.WriteLine($"Failed to open printer. Error code: {error}");
        log.Error($"Failed to open printer. Error code: {error}");
        return 0;
    }

    public static string[] DeviceCapabilities(IntPtr hPrinter, string printerName)
    {
        int nValue;
        var result = Win32Api.DeviceCapabilities(hPrinter, printerName, "DC_PAPERNAMES", 0, out nValue);
        if (result == 0)
        {
            log.Error("Failed to query paper names.");
            return null;
        }

        // Get the number of supported paper types
        var paperCount = nValue;

        // Allocate a buffer for the paper names
        var sbPaperNames = new StringBuilder(1024);
        result = Win32Api.DeviceCapabilities(hPrinter, printerName, "DC_PAPERNAMES", paperCount, out nValue);
        if (result == 0)
        {
            log.Error("Failed to get paper names.");
            return null;
        }

        // Get the paper names from the buffer
        var paperNames = sbPaperNames.ToString().Split(new[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
        return paperNames;
    }

    /// <summary>
    ///     获取打印队列任务添加到 WinJobs任务池中
    /// </summary>
    /// <param name="hPrinter"></param>
    /// <param name="jobId"></param>
    /// <param name="type"></param>
    /// <param name="printJob"></param>
    /// <returns></returns>
    private static int EnumerateJobs(IntPtr hPrinter, uint jobId, int type, ManagementObject printJob, ref bool init)
    {
        uint cbNeeded = 0;
        var success = Win32Api.GetJob(hPrinter, jobId, 2, IntPtr.Zero, 0, out cbNeeded);
        if (!success && Marshal.GetLastWin32Error() == ERROR_INSUFFICIENT_BUFFER)
        {
            // 将IntPtr转换为JOB_INFO_2结构
            var pBuffer = Marshal.AllocHGlobal((int)cbNeeded);
            try
            {
                success = Win32Api.GetJob(hPrinter, jobId, 2, pBuffer, cbNeeded, out cbNeeded);
                if (success)
                {
                    var jobInfo = (JOB_INFO_2)Marshal.PtrToStructure(pBuffer, typeof(JOB_INFO_2));
                    var devMode = new DEVMODE();
                    devMode = (DEVMODE)Marshal.PtrToStructure(jobInfo.pDevMode, typeof(DEVMODE));
                    var paperLength = devMode.dmPaperLength;
                    var paperWidth = devMode.dmPaperWidth;
                    if (short.TryParse(printJob["PaperLength"].ToString(), out var result) && result > 0)
                    {
                        paperLength = devMode.dmPaperLength = result;
                    }
                    if (short.TryParse(printJob["PaperWidth"].ToString(), out var resultWidth) && resultWidth > 0)
                    {
                        paperWidth = devMode.dmPaperWidth = resultWidth;
                    }



                    // 将打印纸张大小修改为和打印队列中设置的一样
                    Marshal.StructureToPtr(devMode, jobInfo.pDevMode, false);


                    var winJobs = WinjobService.FormatJobInfo(jobInfo, devMode);

                    if (jobInfo.Size <= 1 && Settings.Default.CancelPauseByOneSize)
                    {
                        init = true;
                        WinjobService.ResumeByJobId(winJobs.JobId, winJobs.pPrinterName);
                        log.Info($"打印机 {jobInfo.pPrinterName} 文档{jobInfo.pDocument} jobId{jobId} pNotifyName名称{jobInfo.pNotifyName} 颜色{devMode.dmColor} dmFormName{devMode.dmFormName} 副本恢复");
                        return -1;
                    }


                    if (int.Parse(winJobs.dmCopies) < 0)
                    {
                        log.Info($"打印机 {jobInfo.pPrinterName} 文档{jobInfo.pDocument} jobId{jobId} pNotifyName名称{jobInfo.pNotifyName} 颜色{devMode.dmColor} dmFormName{devMode.dmFormName} 总页数 {winJobs.TotalPages} 份数 {winJobs.dmCopies}");
                        return -1;
                    }

                    if (int.Parse(winJobs.dmSize) == 0 && winJobs.pDocument.StartsWith("_PreparatoryJob_")) return -1;

                    log.Info($"打印机 {jobInfo.pPrinterName} 文档{jobInfo.pDocument} jobId{jobId} pNotifyName名称{jobInfo.pNotifyName} 颜色{devMode.dmColor} dmFormName{devMode.dmFormName}");

                    var priceConfig = Settings.Default.PriceConfig;
                    if (string.IsNullOrEmpty(priceConfig))
                    {
                        _ = DeviceInfo.GetDeviceInfo();
                    }
                    else
                    {
                        var price = JsonConvert.DeserializeObject<Price>(priceConfig);
                        //var size = GetSize(winJobs.dmPaperWidth, winJobs.dmPaperLength);
                        var size = GetSize(paperWidth.ToString(), paperLength.ToString());
                        winJobs.TotalPages = winJobs.TotalPages == 0 ? 1 : winJobs.TotalPages;
                        var pageCount = int.Parse(winJobs.dmCopies) * winJobs.TotalPages;
                        switch (size)
                        {
                            case PaperSpecificationEnum.A3:
                                {
                                    var printSetting = CopyPaper.GetOrderPrice(price.copy_paper, "A3", winJobs.dmColor,
                                    winJobs.dmDuplex, pageCount);
                                    winJobs.Price = printSetting.Price.ToString();
                                    winJobs.UnitPrice = printSetting.UnitPrice.ToString();
                                    printSetting.Number = winJobs.TotalPages;
                                    printSetting.Copies = int.Parse(winJobs.dmCopies);
                                    winJobs.item2 = JsonConvert.SerializeObject(printSetting);
                                }
                                break;
                            case PaperSpecificationEnum.A4:
                                {
                                    var printSetting = CopyPaper.GetOrderPrice(price.copy_paper, "A4", winJobs.dmColor,
                                    winJobs.dmDuplex, pageCount);
                                    winJobs.Price = printSetting.Price.ToString();
                                    winJobs.UnitPrice = printSetting.UnitPrice.ToString();
                                    printSetting.Number = winJobs.TotalPages;
                                    printSetting.Copies = int.Parse(winJobs.dmCopies);
                                    winJobs.item2 = JsonConvert.SerializeObject(printSetting);
                                }
                                break;
                            case PaperSpecificationEnum.Photo6x8:
                            case PaperSpecificationEnum.Photo7x10:
                            case PaperSpecificationEnum.Photo8x10:
                            case PaperSpecificationEnum.Photo10x12:
                            case PaperSpecificationEnum.Photo12x18:
                            case PaperSpecificationEnum.Image:
                                {
                                    winJobs.Price =
                                    (price.photo.FiveInches.FirstOrDefault().price * pageCount).ToString(CultureInfo
                                   .InvariantCulture);
                                    winJobs.UnitPrice = price.photo.FiveInches.FirstOrDefault().price
                                        .ToString(CultureInfo.InvariantCulture);
                                    var printSetting = new PrintSetting
                                    {
                                        Price = price.photo.FiveInches.FirstOrDefault().price * pageCount,
                                        UnitPrice = price.photo.FiveInches.FirstOrDefault().price,
                                        Number = winJobs.TotalPages,
                                        ProductKey = price.photo.GetType().Name.ToLower(),
                                        ProductId = price.photo.FiveInches.FirstOrDefault()?.product_id,
                                        Copies = int.Parse(winJobs.dmCopies)
                                    };
                                    winJobs.item2 += JsonConvert.SerializeObject(printSetting);
                                }
                                break;
                            case PaperSpecificationEnum.Photo4x6:
                                {
                                    winJobs.Price =
                                   (price.photo.SixInches.FirstOrDefault().price * pageCount).ToString(CultureInfo
                                  .InvariantCulture);
                                    winJobs.UnitPrice = price.photo.SixInches.FirstOrDefault().price
                                        .ToString(CultureInfo.InvariantCulture);
                                    var printSetting = new PrintSetting
                                    {
                                        Price = price.photo.SixInches.FirstOrDefault().price * pageCount,
                                        UnitPrice = price.photo.SixInches.FirstOrDefault().price,
                                        Number = winJobs.TotalPages,
                                        ProductKey = price.photo.GetType().Name.ToLower(),
                                        ProductId = price.photo.SixInches.FirstOrDefault()?.product_id,
                                        Copies = int.Parse(winJobs.dmCopies)
                                    };
                                    winJobs.item2 += JsonConvert.SerializeObject(printSetting);
                                }
                                break;
                            case PaperSpecificationEnum.Photo5x7:
                                {
                                    winJobs.Price =
                                  (price.photo.SevenInChes.FirstOrDefault().price * pageCount).ToString(CultureInfo
                                 .InvariantCulture);
                                    winJobs.UnitPrice = price.photo.SevenInChes.FirstOrDefault().price
                                        .ToString(CultureInfo.InvariantCulture);
                                    var printSetting = new PrintSetting
                                    {
                                        Price = price.photo.SevenInChes.FirstOrDefault().price * pageCount,
                                        UnitPrice = price.photo.SevenInChes.FirstOrDefault().price,
                                        Number = winJobs.TotalPages,
                                        ProductKey = price.photo.GetType().Name.ToLower(),
                                        ProductId = price.photo.SevenInChes.FirstOrDefault()?.product_id,
                                        Copies = int.Parse(winJobs.dmCopies)
                                    };
                                    winJobs.item2 += JsonConvert.SerializeObject(printSetting);
                                }
                                break;
                            case PaperSpecificationEnum.None:
                            default:
                                var message = "打印机暂不支持当前纸张尺寸，请调整文档纸张大小后重新打印或联系店员处理！";
                                log.Error($"纸张大小 高{paperWidth} 宽 {paperLength}");
                                messenger?.Send(new SizeNotSupportedMessage(message));
                                WinjobService.DeleteJob(winJobs.JobId);
                                //WinjobService.ResumeByJobId(winJobs.JobId, winJobs.pPrinterName);
                                return -1;
                        }

                    }

                    if (WinjobService.AddWinJob(winJobs) > 0)
                    {
                        if (type == 2) WinjobService.UpdateTypeWinJob(winJobs.JobId, winJobs.Submitted, type);
                        return 1;
                    }
                    else
                    {
                        if (type == 2) WinjobService.UpdateTypeWinJob(winJobs.JobId, winJobs.Submitted, type);
                        return WinjobService.UpdateWinJob(winJobs);
                    }
                }
                else
                {
                    var error = Marshal.GetLastWin32Error();
                    log.Error($"EnumJobs failed. Error code: {error}");
                }
            }
            finally
            {
                Marshal.FreeHGlobal(pBuffer);
            }
        }
        else
        {
            var error = Marshal.GetLastWin32Error();
            log.Error($"EnumJobs failed. Error code: {error}  hPrinter {hPrinter} jobId {jobId} type {type}");
        }

        return -1;
    }


    public static PaperSpecificationEnum GetSize(string dmPaperWidth, string dmPaperLength)
    {
        return PaperSpecificationUtil.ParseSizeByMillimeterString(dmPaperWidth, dmPaperLength);
        //switch (specificationEnum)
        //{
        //    case PaperSpecificationEnum.None:
        //        break;
        //    case PaperSpecificationEnum.A3:
        //        return "A3";
        //    case PaperSpecificationEnum.A4:
        //        return "A4";
        //    case PaperSpecificationEnum.Image:
        //        return "图片";
        //    case PaperSpecificationEnum.Photo4x6:
        //        break;
        //    case PaperSpecificationEnum.Photo5x7:
        //        break;
        //    case PaperSpecificationEnum.Photo6x8:
        //        break;
        //    case PaperSpecificationEnum.Photo7x10:
        //        break;
        //    case PaperSpecificationEnum.Photo8x10:
        //        break;
        //    case PaperSpecificationEnum.Photo10x12:
        //        break;
        //    case PaperSpecificationEnum.Photo12x18:
        //        break;
        //}

        //return string.Empty;
    }
}