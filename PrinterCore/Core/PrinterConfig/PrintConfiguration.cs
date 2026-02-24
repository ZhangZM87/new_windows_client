using System;
using System.Printing;

namespace PrinterCore.Core.PrinterConfig;

public class PrintConfiguration
{
    /// <summary>
    ///     配置打印机参数
    /// </summary>
    /// <param name="printerSetting"></param>
    public static void ConfigurePrinter(PrinterSetting printerSetting)
    {
        try
        {
            using var ps = new PrintServer();
            using var queue = new PrintQueue(ps, printerSetting.PrinterName,
                PrintSystemDesiredAccess.AdministratePrinter);
            var printTicket = queue.UserPrintTicket;
            var printCapabilities = queue.GetPrintCapabilities();
            //printCapabilites.PageMediaTypeCapability;
            // 设置颜色模式
            printTicket.OutputColor = printerSetting.Color ? OutputColor.Color : OutputColor.Monochrome;

            // 设置纸张方向
            if (printerSetting.PrintOrientation)
            {
                if (printerSetting.RbLandscape)
                    printTicket.PageOrientation = PageOrientation.Landscape;
                else if (printerSetting.RbPortrait) printTicket.PageOrientation = PageOrientation.Portrait;
            }

            switch (printerSetting.Duplex)
            {
                // 设置双面打印
                case "TwoSidedLongEdge":
                case "TwoSidedShortEdge":
                    printTicket.Duplexing = Duplexing.TwoSidedLongEdge;
                    break;
                default:
                {
                    if (printerSetting.Duplex != "OneSided") printTicket.Duplexing = Duplexing.OneSided;

                    break;
                }
            }

            // 设置打印份数
            printTicket.CopyCount = printerSetting.Copies;

            // 设置纸张类型
            //string mediaTypeKey = printerSetting.PaperTypes.FirstOrDefault(x => x.Value == printerSetting.MediaTypeName).Key;
            //PageMediaType mediaType = (PageMediaType)Enum.Parse(typeof(PageMediaType), mediaTypeKey);
            //if (printCapabilites.PageMediaTypeCapability.Contains(mediaType))
            //{
            //    printTicket.PageMediaType = mediaType;
            //}
            //else
            //{
            //    printTicket.PageMediaType = PageMediaType.Plain;
            //}


            // 设置纸张来源
            if (!string.IsNullOrEmpty(printerSetting.PaperSource))
            {
                //var paperSource = printCapabilites.StaplingCapability.FirstOrDefault(x => x.Name == printerSetting.PaperSource);
                //if (paperSource != null)
                //{
                //    printTicket.PaperSource = paperSource;
                //}
            }

            // 设置纸张大小
            if (!string.IsNullOrEmpty(printerSetting.PaperSize))
            {
                //printTicket.PageMediaSize = 
                //var paperSize = printCapabilites.PageMediaSizeCapability.FirstOrDefault(x => x.PageMediaSizeName == printerSetting.PaperSize);
                //if (paperSize != null)
                //{
                //    printTicket.PageMediaSize = paperSize;
                //}
            }

            // 设置打印分辨率
            if (!string.IsNullOrEmpty(printerSetting.PrinterResolution))
            {
                //var resolution = printCapabilites.PageResolutionCapability.FirstOrDefault(x => x.Name == printerSetting.PrinterResolution);
                //if (resolution != null)
                //{
                //    printTicket.PrinterResolution = resolution;
                //}
            }

            // 应用更改
            queue.UserPrintTicket = printTicket;
            queue.Commit();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error setting printer settings: {e.Message}");
        }
    }
}