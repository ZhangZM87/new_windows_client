using PrinterCommon.Models.DbModel;
using PrinterCore.Model;

namespace PrinterCore.Core.PrinterConfig;

public class PrinterSettingFactory
{
    /// <summary>
    ///     获取默认打印机设置
    /// </summary>
    /// <returns></returns>
    public static PrinterSetting GetDefaultPrinterSetting(PrintJobs printJob)
    {
        var printerSettings = new PrinterSetting
        {
            PrinterName = printJob.DeviceName,
            FileName = printJob.Id,
            Duplex = printJob.JobSetting.Duplex,
            Pages = string.IsNullOrEmpty(printJob.JobSetting.PageRange) ? "1" : printJob.JobSetting.PageRange,
            Color = printJob.JobSetting.OutputColor == "Color",
            PrintOrientation = false,
            IsContentCentered = true,
            IsAutoRotate = true,
            //printerSettings.RbScaleShrink = true;
            RbScaleFit = true,
            Copies = GetCopies(printJob.JobSetting.PrintCopiesNumber)
        };

        return printerSettings;
    }

    /// <summary>
    ///     获取打印机设置
    /// </summary>
    /// <param name="printJob"></param>
    /// <returns></returns>
    public static PrinterSetting GetPrinterSettings(PrintJobs printJob)
    {
        var printerSettings = new PrinterSetting
        {
            PrinterName = printJob.DeviceName,
            FileName = printJob.Id,
            PaperSource = printJob.JobSetting.Bin,
            PaperSize = printJob.JobSetting.Paper,
            Duplex = printJob.JobSetting.Duplex,
            Pages = string.IsNullOrEmpty(printJob.JobSetting.PageRange) ? "1" : printJob.JobSetting.PageRange,
            PrinterResolution = printJob.JobSetting.MediaType,
            Color = printJob.JobSetting.OutputColor == "Color",
            Copies = GetCopies(printJob.JobSetting.PrintCopiesNumber),
            PrintOrientation = false,
            IsContentCentered = true,
            IsAutoRotate = true
        };
        return printerSettings;
    }


    private static short GetCopies(string printCopiesNumber)
    {
        if (!short.TryParse(printCopiesNumber, out var copies)) return copies;
        if (copies == 0)
            copies = 1;
        return copies;
    }
}