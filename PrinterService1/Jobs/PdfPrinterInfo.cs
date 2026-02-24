using log4net;
using PdfPrintingNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Printing;
using System.Runtime.InteropServices;

namespace PrinterService.Jobs;

internal class PdfPrinterInfo
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrintOrderJob));
    private static PageOrder pageOrder = PageOrder.Unknown;
    private static bool ininOrder = false;
    public static bool Is64 => IntPtr.Size == 8;

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern bool SetDefaultPrinter(string Name);

    public static PdfPrint SetPrinterSetting(PdfPrint printLibrary, PrinterSetting printerSetting)
    {

        var printerSettings = new PrinterSettings();
        var defaultPrinter = printerSettings.PrinterName;

        SetDefaultPrinter(printerSetting.PrinterName);
        var newPrinterSettings = new PrinterSettings();

        try
        {
            using var ps = new PrintServer();
            using var queue = new PrintQueue(ps, defaultPrinter, PrintSystemDesiredAccess.AdministratePrinter);
            // 基于用户设置
            var printTicket = queue.UserPrintTicket;
            var capabilities = queue.GetPrintCapabilities();
            bool changed = false;
            // ✅ 设置双面打印
            if (!string.IsNullOrEmpty(printerSetting.Duplex))
            {
                Duplexing desiredDuplex = printerSetting.Duplex switch
                {
                    "TwoSidedLongEdge" => Duplexing.TwoSidedLongEdge,
                    "TwoSidedShortEdge" => Duplexing.TwoSidedShortEdge,
                    "OneSided" => Duplexing.OneSided,
                    _ => Duplexing.Unknown
                };

                if (capabilities.DuplexingCapability.Contains(desiredDuplex) && printTicket.Duplexing != desiredDuplex)
                {
                    changed = true;
                    printTicket.Duplexing = desiredDuplex;
                }

            }

            if (capabilities.PageOrderCapability.Contains(PageOrder.Standard)
                && printTicket.PageOrder.HasValue
                && printTicket.PageOrder.Value != pageOrder)
            {
                if (!ininOrder)
                {
                    ininOrder = true;
                    pageOrder = printTicket.PageOrder.Value;
                }
                var order = printTicket.PageOrder == PageOrder.Reverse ? "倒叙" : "顺序";
                Debug.WriteLine($"打印顺序 {order}");
                printTicket.PageOrder = pageOrder;
            }

            // ✅ 设置颜色
            if (capabilities.OutputColorCapability.Contains(OutputColor.Color) || !printerSetting.Color)
            {
                var color = printerSetting.Color ? OutputColor.Color : OutputColor.Monochrome;
                if (printTicket.OutputColor != color)
                {
                    changed = true;
                    printTicket.OutputColor = color;
                }
            }

            // ✅ 设置方向
            if (printerSetting.PrintOrientation)
            {
                var orientation = printerSetting.RbLandscape ? PageOrientation.Landscape : PageOrientation.Portrait;
                if (capabilities.PageOrientationCapability.Contains(orientation) && printTicket.PageOrientation != orientation)
                {
                    printTicket.PageOrientation = orientation;
                    changed = true;
                }

            }
            if (changed)
            {
                // 设置回队列并提交修改
                queue.UserPrintTicket = printTicket;
                queue.Commit();
            }
        }
        catch (Exception e)
        {
            log.Error("SetPrinterSetting", e);
        }

        printLibrary.PrintInColor = printerSetting.Color;
        //if (printerSetting.Collate)
        //    printLibrary.Collate = printerSetting.Collate;
        if (printerSetting.PrintOrientation)
        {
            if (printerSetting.RbLandscape)
                printLibrary.IsLandscape = true;
            if (printerSetting.RbPortrait)
                printLibrary.IsLandscape = false;
        }

        printLibrary.DuplexType = printerSetting.Duplex switch
        {
            "TwoSidedLongEdge" => Duplex.Vertical,
            "TwoSidedShortEdge" => Duplex.Horizontal,
            _ => printerSetting.Duplex != "OneSided" ? Duplex.Horizontal : Duplex.Simplex
        };

        printLibrary.Copies = (short)printerSetting.Copies;

        printLibrary.PageAutoSize = false;
        if (printerSetting.AutoPaperSize)
        {
            //printLibrary.PageAutoSize = true;
            //printLibrary.AllowCustomSize = cbAllowCustomSize.Checked;
        }

        if (!string.IsNullOrEmpty(printerSetting.PaperSize))
        {
            foreach (PaperSize size in newPrinterSettings.PaperSizes)
            {
                if (string.Equals(size.PaperName, printerSetting.PaperSize, StringComparison.OrdinalIgnoreCase))
                {
                    printLibrary.PaperSize = size;
                    break;
                }
            }
        }

        if (!string.IsNullOrEmpty(printerSetting.PaperSource))
        {
            foreach (PaperSource paperSource in newPrinterSettings.PaperSources)
            {
                if (string.Equals(paperSource.SourceName, printerSetting.PaperSource, StringComparison.OrdinalIgnoreCase))
                {
                    printLibrary.PaperSource = paperSource;
                    break;
                }
            }
        }

        if (!string.IsNullOrEmpty(printerSetting.PrinterResolution))
        {
            foreach (PrinterResolution printerResolution in newPrinterSettings.PrinterResolutions)
            {
                if (string.Equals(printerResolution.Kind.ToString(), printerSetting.PrinterResolution, StringComparison.OrdinalIgnoreCase))
                {
                    printLibrary.PrinterResolution = printerResolution;
                    break;
                }
            }
        }


        if (!string.IsNullOrEmpty(printerSetting.PrinterName))
            printLibrary.PrinterName = printerSetting.PrinterName;

        SetDefaultPrinter(defaultPrinter);

        printLibrary.UseOldPrintingSystem = printerSetting.UseOldPrintingSystem;
        printLibrary.IsContentCentered = printerSetting.IsContentCentered;
        printLibrary.IsAutoRotate = printerSetting.IsAutoRotate;

        //if (printerSetting.RbScaleActualSize)
        //    printLibrary.Scale = PdfPrint.ScaleTypes.None;
        //if (printerSetting.RbScaleFit)
        printLibrary.Scale = PdfPrint.ScaleTypes.FitToMargins;

        //if (printerSetting.RbScaleShrink)
        //    printLibrary.Scale = PdfPrint.ScaleTypes.Shrink;
        //if (rbScaleCustom.Checked)
        //{
        //    printLibrary.Scale = PdfPrint.ScaleTypes.CustomScale;
        //    printLibrary.CustomScale = (int)numCustomScale.Value;
        //}

        printLibrary.Pages = printerSetting.Pages;

        //if (printerSetting.RbPrintEvenOdd)
        //    printLibrary.RangeType = PdfPrint.RangeTypes.EvenAndOdd;
        //if (printerSetting.RbPrintEven)
        //    printLibrary.RangeType = PdfPrint.RangeTypes.JustEven;
        //if (printerSetting.RbPrintOdd)
        //    printLibrary.RangeType = PdfPrint.RangeTypes.JustOdd;

        //bool passwordFail = false;
        //if (!string.IsNullOrEmpty(printerSetting.Password) && !CanPrintEvenPages(printLibrary, printerSetting.FileName, printerSetting.Password, printLibrary.RangeType, ref passwordFail))
        //{
        //    return null;
        //}
        printLibrary.InverseForm = Properties.Settings.Default.InverseForm;
        log.Info($"纸张大小{printLibrary.PaperSize} 纸张来源{printLibrary.PaperSource} 打印范围{printLibrary.Pages} 打印类型 {printerSetting.Duplex} printLibrary.IsLandscape {printLibrary.IsLandscape}");
        return printLibrary;
    }

    public static byte[] GetStream(string fileName)
    {
        return File.ReadAllBytes(fileName);
    }

    public static string DecodeStatusCode(PdfPrint.Status status)
    {
        switch (status)
        {
            case PdfPrint.Status.OK:
                return "OK";
            case PdfPrint.Status.FILE_DOESNT_EXIST:
                return "Filename doesn't exist";
            case PdfPrint.Status.CANNOT_PRINT_FILE:
                return "Cannot print file";
            case PdfPrint.Status.PRINTER_DOESNT_EXIST:
                return "Printer doesn't exist";
            case PdfPrint.Status.INVALID_DEVMOD:
                return "Invalid printer properties structure.";
            case PdfPrint.Status.NOT_AVAILABLE_PRINTER_PROPERTIES:
                return "Not available printer properties";
            case PdfPrint.Status.CANT_INITIALIZE_PRINTER:
                return "Can't initialize printer";
            case PdfPrint.Status.PASSWORD_INVALID:
                return "Invalid password";
            case PdfPrint.Status.INVALID_PDF:
                return "Invalid pdf";
            case PdfPrint.Status.FILENAME_NOT_SET:
                return "File name not set";
            case PdfPrint.Status.PASSWORD_NOT_PROVIDED:
                return "PDF is password protected and password isn't provided.";
            case PdfPrint.Status.UNKNOWN_ERROR:
                return "Unknown error";
            case PdfPrint.Status.INVALID_PRINT_RANGE:
                return "Invalid print range";
            case PdfPrint.Status.INVALID_ADOBE_PRINT_RANGE:
                return "Invalid print range for adobe. It could be from-to, single page or empty.";
            case PdfPrint.Status.PAGE_NUMBER_DOESNT_EXIST:
                return "Page number doesn't exist";
            case PdfPrint.Status.PRINTING_CANCELLED:
                return "Printing cancelled";
            case PdfPrint.Status.INVALID_IMAGE_TYPE:
                return "Invalid image type.";
            case PdfPrint.Status.NOT_32_BIT:
                return "Printing with Adobe is supported only in 32 bit application.";
                //case PdfPrint.Status.NOT_ENOUGH_MEMORY:
                //return "Not enough memory for printing. Try smaller printer resolution or smaller paper size.";
        }

        return "Unknown error.";
    }

    public static PrinterInfo GetPrinterInfo(string printerName)
    {
        var printerSettings = new PrinterSettings();
        printerSettings.PrinterName = printerName;
        var printerInfo = new PrinterInfo();
        printerInfo.PrinterName = printerName;
        printerInfo.Collate = printerSettings.Collate;
        printerInfo.Color = printerSettings.DefaultPageSettings.Color;
        printerInfo.Copies = printerSettings.Copies;
        printerInfo.Duplex = printerSettings.Duplex;
        printerInfo.Landscape = printerSettings.DefaultPageSettings.Landscape;
        try // sometimes some properties aren't present so they raise an exception (ex. for virtual printers)
        {
            printerInfo.PaperSize = printerSettings.DefaultPageSettings.PaperSize.ToString();
            printerInfo.PaperSource = printerSettings.DefaultPageSettings.PaperSource.ToString();
            printerInfo.PrinterResolution =
                printerSettings.DefaultPageSettings.PrinterResolution.ToString();
        }
        catch { }

        foreach (PaperSize paperSize in printerSettings.PaperSizes)
            printerInfo.PaperSizes.Add(paperSize.ToString());
        foreach (PaperSource paperSource in printerSettings.PaperSources)
            printerInfo.PaperSources.Add(paperSource.ToString());
        foreach (PrinterResolution printerResolution in printerSettings.PrinterResolutions)
            printerInfo.PrinterResolutions.Add(printerResolution.ToString());
        return printerInfo;
    }

    public static bool IsFileNameCorrect(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return false;

        if (!File.Exists(fileName))
            return false;

        return true;
    }

    public static bool CanPrintEvenPages(
        PdfPrint pdfPrint,
        string fileName,
        string password,
        PdfPrint.RangeTypes rangeType,
        ref bool passwordFail
    )
    {
        try
        {
            var pageCount = pdfPrint.GetNumberOfPages(fileName, password);
            if (rangeType == PdfPrint.RangeTypes.JustEven && pageCount <= 1)
                return false;
            return true;
        }
        catch (Exception ex)
        {
            passwordFail = true;
            return false;
        }
    }
}

public class PrinterSetting
{
    public PrinterSetting()
    {
        PrinterName = "";
        Collate = false;
        Copies = 1;
        Duplex = "TwoSidedLongEdge";
        Landscape = false;
        Color = false;
        PrintOrientation = false;
        RbLandscape = false;
        RbPortrait = false;
        AutoPaperSize = false;
        UseOldPrintingSystem = false;
        IsContentCentered = true;
        IsAutoRotate = true;
        RbScaleActualSize = true;
        RbScaleFit = false;
        RbScaleShrink = false;
        PrinterResolution = "";
        PaperSize = "";
        PaperSource = "";
        Pages = "1";
        RbPrintEvenOdd = true;
        RbPrintEven = false;
        RbPrintOdd = false;
        FileName = "";
        Password = "";
    }

    /// <summary>
    ///     打印机名称
    /// </summary>
    public string PrinterName { get; set; }

    /// <summary>
    ///     文件名称
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    ///     顺序打印 分页打印
    /// </summary>
    public bool Collate { get; set; }

    /// <summary>
    ///     份数
    /// </summary>
    public int Copies { get; set; }

    /// <summary>
    ///     双面打印
    /// </summary>
    public string Duplex { get; set; }

    /// <summary>
    ///     用于控制页面在打印时是横向（landscape）打印还是纵向（portrait）打印。
    ///     如果将其设置为 true，则表示页面应以横向方式打印，即页面的宽度较长，高度较短。
    ///     如果将其设置为 false，则表示页面应以纵向方式打印，即页面的高度较长，宽度较短。
    /// </summary>
    public bool Landscape { get; set; }

    /// <summary>
    ///     是否彩色
    /// </summary>
    public bool Color { get; set; }

    /// <summary>
    ///     控制打印页面的方向，具体取决于另一个设置的值（IsAutoRotate），并提供了不设置时使用打印机默认设置的选项。
    ///     如果将其设置为 true，且 IsAutoRotate 设置为 false，则表示打印页面将以横向方式打印（landscape）。
    ///     如果将其设置为 false，且 IsAutoRotate 设置为 false，则表示打印页面将以纵向方式打印（portrait）。
    ///     如果不进行设置，则会使用打印机的默认设置。
    /// </summary>
    public bool PrintOrientation { get; set; }

    public bool RbLandscape { get; set; }
    public bool RbPortrait { get; set; }

    /// <summary>
    ///     该设置控制打印机纸张大小是否根据 PDF 中每页的页面大小自动调整。如果打印机支持该纸张大小，则会设置纸张大小。如果成功设置，将覆盖 PaperSize 属性的值。默认值为 false。在使用 PrintWithAdobe
    ///     时，此设置无效。
    ///     将其设置为 true，则打印机的纸张大小将根据 PDF 中每页的页面大小自动调整。
    ///     设置为 false，则不会自动调整纸张大小。
    ///     设置的目的是根据 PDF 页面的大小自动调整打印机的纸张大小，以确保打印效果最佳。
    /// </summary>
    public bool AutoPaperSize { get; set; }

    /// <summary>
    ///     打印时所使用的纸张来源
    /// </summary>
    public string PaperSource { get; set; }

    /// <summary>
    ///     打印时所使用的纸张大小
    /// </summary>
    public string PaperSize { get; set; }

    /// <summary>
    ///     打印机分辨率
    /// </summary>
    public string PrinterResolution { get; set; }

    /// <summary>
    ///     使用.NET内置的打印API来进行打印。对于某些打印机，这种方式可能会比较慢，但对于某些打印机而言，
    ///     这可能是唯一可行的方式。默认情况下，该设置的值为 false
    /// </summary>
    public bool UseOldPrintingSystem { get; set; }

    /// <summary>
    ///     当设置为 true 时，在标准的打印方法中，打印的内容将被居中显示，即水平和垂直方向上都会居中对齐
    /// </summary>
    public bool IsContentCentered { get; set; }

    /// <summary>
    ///     当设置为 true 时，程序将根据内容的宽度和高度自动选择页面的方向，以确保内容的最佳呈现效果。如果内容更适合横向显示，则页面方向将被设置为横向（landscape），否则将设置为纵向（portrait）。
    ///     如果未设置此选项，则会使用先前选择的 IsLandscape 值，即手动选择的页面方向。
    ///     在使用 PrintWithAdobe 方法时，此设置不会生效，即使设置为 true，也不会改变页面的方向。
    /// </summary>
    public bool IsAutoRotate { get; set; }

    /// <summary>
    ///     打印时不进行缩放，并且由于打印机的硬页边距限制，位于硬页边距内的内容将无法被打印
    /// </summary>
    public bool RbScaleActualSize { get; set; }

    /// <summary>
    ///     这两个描述表明内容将按比例缩放以适应打印机的硬页边距内，以确保内容被完整地打印，而不会被裁剪或超出边距
    /// </summary>
    public bool RbScaleFit { get; set; }

    /// <summary>
    ///     内容在打印时会被缩放以适应页面边距，但在第一个描述中只有当内容过大时才会进行缩小，
    ///     而在第二个描述中则无论内容大小都会进行缩放以适应打印机的硬页边距内。
    /// </summary>
    public bool RbScaleShrink { get; set; }

    /// <summary>
    ///     这段描述指定了要打印的页面范围。可以通过以下方式指定页面和页面间隔：
    ///     明确指定页面（例如：1,2,3,4）、
    ///     使用范围（例如：1-4）、
    ///     以及前向顺序（例如：1-4,5,6）、
    ///     反向顺序（例如：6,5,4-1）
    ///     或混合顺序（例如：5,1-4,6）。
    ///     如果未设置，则会打印所有页面
    /// </summary>
    public string Pages { get; set; }

    /// <summary>
    ///     所选范围内打印偶数页和奇数页。
    /// </summary>
    public bool RbPrintEvenOdd { get; set; }

    /// <summary>
    ///     所选范围内仅打印偶数页
    /// </summary>
    public bool RbPrintEven { get; set; }

    /// <summary>
    ///     所选范围内仅打印奇数页
    /// </summary>
    public bool RbPrintOdd { get; set; }

    public string Password { get; set; }
}

public class PrinterInfo
{
    public PrinterInfo()
    {
        PrinterName = "";
        Collate = false;
        Copies = 1;
        Duplex = Duplex.Default;
        Landscape = false;
        Color = false;
        PrinterResolutions = new List<string>();
        PaperSources = new List<string>();
        PaperSizes = new List<string>();
        PrinterResolution = "";
        PaperSize = "";
        PaperSource = "";
    }

    public string PrinterName { get; set; }
    public bool Collate { get; set; }
    public int Copies { get; set; }
    public Duplex Duplex { get; set; }
    public bool Landscape { get; set; }
    public bool Color { get; set; }
    public List<string> PrinterResolutions { get; set; }
    public List<string> PaperSources { get; set; }
    public List<string> PaperSizes { get; set; }
    public string PaperSource { get; set; }
    public string PaperSize { get; set; }
    public string PrinterResolution { get; set; }
}
