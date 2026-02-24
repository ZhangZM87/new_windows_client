using System.Drawing.Printing;

namespace Test.Printer;

internal class PrinterPdf
{
    public void PrintPdf(string pdfFilePath)
    {
    }

    public bool DefaultPdfPrint(string pdfFilePath)
    {
        //string fullPath = System.IO.Path.GetFullPath(pdfFilePath);

        //var pdfPrint = new PdfPrint("", "");
        //pdfPrint.PrinterName = "Brother DCP-T820DW Printer";
        //PdfPrint.Status result = pdfPrint.Print(fullPath, "", "test");
        //if (result == PdfPrint.Status.const_0)
        //    return true;
        //else
        //    return false;
        return false;
    }

    public void ITextDefault(string pdfFilePath)
    {
    }

    internal void DefaultPdf(string pdfFilePath)
    {
        ////加载PDF文档
        //PrintDocument doc = new PrintDocument();


        ////打印PDF文档
        //doc.Print();
    }

    private PrinterSettings GetPrinterSettings()
    {
        var printerSettings = new PrinterSettings();
        // 设置打印机名称
        printerSettings.PrinterName = "Brother DCP-T820DW Printer";

        //{ "Bin":"自动选择","Paper":"A4 (210 x 297 毫米)","Duplex":"OneSided","LayoutType":"Normal","Source":"","media_type":"普通纸","default_setting":false,"page_range":"1-3","OutputColor":"Grayscale","IsSound":"","print_copies_number":"1","Type":"net"}
        // 设置打印机纸张来源
        foreach (PaperSource paperSource in printerSettings.PaperSources)
            if (paperSource.SourceName.ToLower() == "自动选择")
            {
                printerSettings.DefaultPageSettings.PaperSource = paperSource;
                break;
            }

        // 设置纸张
        // 宽度和高度以百分之一英寸为单位
        var paperSize = new PaperSize("A4", 1169, 827);
        foreach (PaperSize ps in printerSettings.PaperSizes)
            if (ps.PaperName == "A4 (210 x 297 毫米)")
                paperSize = ps;

        printerSettings.DefaultPageSettings.PaperSize = paperSize;
        // 设置双面打印
        // 根据打印机设置使用默认值，也可以使用 Duplex.Horizontal 或 Duplex.Vertical
        printerSettings.Duplex = Duplex.Horizontal;
        // 设置打印范围
        var parts = "1-3".Split('-');
        if (parts.Length >= 2)
            if (
                int.TryParse(parts[0], out var fromPage)
                && int.TryParse(parts[1], out var toPage)
            )
            {
                // 现在，fromPage 和 toPage 包含从字符串转换而来的整数值
                printerSettings.FromPage = fromPage;
                printerSettings.ToPage = toPage;
                printerSettings.PrintRange = PrintRange.SomePages;
            }

        printerSettings.DefaultPageSettings.Color = false;
        printerSettings.Copies = 1;

        return printerSettings;
    }

    private PrinterSetting GetDefaultPrinterSetting()
    {
        var printerSettings = new PrinterSetting();
        printerSettings.PrinterName = "Brother DCP-T820DW Printer";
        printerSettings.FileName = "test";
        printerSettings.Duplex = "test";
        printerSettings.Pages = string.IsNullOrEmpty("1-3") ? "1" : "1-3";
        printerSettings.Color = true;
        printerSettings.PrintOrientation = false;
        printerSettings.IsContentCentered = true;
        printerSettings.IsAutoRotate = true;
        //printerSettings.RbScaleShrink = true;
        printerSettings.RbScaleFit = true;

        printerSettings.Copies = 1;
        return printerSettings;
    }
}