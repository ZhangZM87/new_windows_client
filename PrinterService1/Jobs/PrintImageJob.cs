using log4net;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace PrinterService.Jobs;

internal class PrintImageJob
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrintImageJob));


    public static bool Start(string PrinterName, string imagePath, short Copies = 1)
    {
        imagePath = Path.GetFullPath(imagePath);
        Log.Info($"imagePath:{imagePath}");
        if (!File.Exists(imagePath)) return false;

        var filePath = ConverPdf(PrinterName, imagePath);
        return !string.IsNullOrEmpty(filePath) && PrintPdf(PrinterName, filePath, Copies);
    }

    /// <summary>
    /// </summary>
    /// <param name="PrinterName"></param>
    /// <param name="imagePath"></param>
    /// <returns></returns>
    [Obsolete("此方法会压缩图片尺寸，推荐使用 ConvertPdf")]
    public static string ConverPdf(string PrinterName, string imagePath)
    {
        try
        {
            var i = 0;
            while (!File.Exists(imagePath) && i < 5)
            {
                i++;
                Thread.Sleep(1000);
            }

            // 获取默认打印机
            var printerSettings = new PrinterSettings();
            printerSettings.PrinterName = PrinterName;
            // 获取打印机的水平和垂直分辨率
            var widthDPI = printerSettings.DefaultPageSettings.PrinterResolution.X;
            var heightDPI = printerSettings.DefaultPageSettings.PrinterResolution.Y;
            widthDPI = widthDPI < 100 ? 600 : widthDPI;
            heightDPI = heightDPI < 100 ? 600 : heightDPI;
            // 读取图片文件
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            //string imagePath = Path.Combine(baseDirectory, "test_00.jpg");
            var bitmap = (Bitmap)Image.FromFile(imagePath);
            //log.Info($"bitmap.Width:{bitmap.Width};bitmap.Height:{bitmap.Height}");
            // 判断图片长宽比例
            if (bitmap.Width > bitmap.Height)
            {
                bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                bitmap.Save(imagePath);
            }

            //log.Info($"bitmap.Width:{bitmap.Width};bitmap.Height:{bitmap.Height}");
            var actualWidth = bitmap.Width * widthDPI / 100 * 2;
            var actualHeight = bitmap.Height * heightDPI / 100 * 2;

            // 创建 PDF 文档
            var document = new PdfDocument();
            var page = document.AddPage();
            // 设置页面大小为图片大小
            //log.Info($"actualWidth:{actualWidth};actualHeight:{actualHeight}");
            page.Width = XUnit.FromMillimeter(actualWidth);
            page.Height = XUnit.FromMillimeter(actualHeight);
            bitmap = null;
            // 在页面上绘制图片
            var gfx = XGraphics.FromPdfPage(page);
            var image = XImage.FromFile(imagePath);
            //log.Info($" page.Width.Value:{page.Width.Value};page.Height.Value:{page.Height.Value}");
            gfx.DrawImage(image, 0, 0, page.Width.Value, page.Height.Value);
            // 保存 PDF 文件
            var pdfPath = imagePath.Substring(0, imagePath.LastIndexOf(".")) + ".pdf";
            document.Save(pdfPath);
            Log.Info($"ConverPdf: {imagePath}=>{pdfPath}");
            return pdfPath;
        }
        catch (Exception ex)
        {
            Log.Error("ConverPdf", ex);
            return "";
        }
    }

    public static async Task<string> ConvertToA4Pdf(string printerName, string imagePath, double scaleFactorX = 1.0, double scaleFactorY = 1.0)
    {
        try
        {
            int i = 0;
            while (!File.Exists(imagePath) && i < 5)
            {
                i++;
                await Task.Delay(1000);
            }

            //var printerSettings = new PrinterSettings { PrinterName = printerName };
            //var widthDPI = printerSettings.DefaultPageSettings.PrinterResolution.X;
            //var heightDPI = printerSettings.DefaultPageSettings.PrinterResolution.Y;
            //widthDPI = widthDPI < 100 ? 600 : widthDPI;
            //heightDPI = heightDPI < 100 ? 600 : heightDPI;

            using var bitmap = (Bitmap)Image.FromFile(imagePath);

            // 获取图片自身的 DPI
            float widthDPI = bitmap.HorizontalResolution;
            float heightDPI = bitmap.VerticalResolution;

            widthDPI = widthDPI < 10 ? 600 : widthDPI;  // 极端情况防护
            heightDPI = heightDPI < 10 ? 600 : heightDPI;
            // 横图旋转为竖图
            if (bitmap.Width > bitmap.Height)
            {
                bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                bitmap.Save(imagePath);
            }

            // 计算图片实际物理尺寸（单位：mm）
            double imgWidthMM = bitmap.Width * 25.4 / widthDPI * scaleFactorX;
            double imgHeightMM = bitmap.Height * 25.4 / heightDPI * scaleFactorY;

            // 创建 PDF 页面
            using var document = new PdfDocument();
            var page = document.AddPage();
            page.Width = XUnit.FromMillimeter(imgWidthMM);
            page.Height = XUnit.FromMillimeter(imgHeightMM);

            using var gfx = XGraphics.FromPdfPage(page);
            using var image = XImage.FromFile(imagePath);

            // 等比例绘制图片
            gfx.DrawImage(image, 0, 0, page.Width.Point, page.Height.Point);

            string pdfPath = Path.ChangeExtension(imagePath, ".pdf");
            document.Save(pdfPath);

            Log.Info($"ConverPdf: {imagePath} => {pdfPath}");
            return pdfPath;
        }
        catch (Exception ex)
        {
            Log.Error("ConverPdf", ex);
            return "";
        }
    }


    public static async Task<string> ConvertToPdf(string printerName, string imagePath,
        float scaleFactorX = 1f,
        float scaleFactorY = 1f)
    {
        try
        {
            int i = 0;
            while (!File.Exists(imagePath) && i < 5)
            {
                i++;
                await Task.Delay(1000);
            }

            // 读取图片
            using var bitmap = (Bitmap)Image.FromFile(imagePath);

            // 如果是横向图片，旋转为竖向
            if (bitmap.Width > bitmap.Height)
            {
                bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                bitmap.Save(imagePath);
            }

            // 创建 PDF 文档
            using var document = new PdfDocument();
            var page = document.AddPage();

            // 固定 PDF 页面为 A4 大小
            page.Width = XUnit.FromMillimeter(210);
            page.Height = XUnit.FromMillimeter(297);

            // 加载图片
            using var gfx = XGraphics.FromPdfPage(page);
            using var image = XImage.FromFile(imagePath);

            // A4 页面大小（单位：点）
            double pageWidth = XUnit.FromMillimeter(210).Point;
            double pageHeight = XUnit.FromMillimeter(297).Point;
            double imageWidth = image.PixelWidth * 72.0 / image.HorizontalResolution;
            double imageHeight = image.PixelHeight * 72.0 / image.VerticalResolution;

            // **计算X轴和Y轴不同的缩放比例**
            var min = Math.Min(pageWidth / imageWidth, pageHeight / imageHeight);
            double scaleX = min * scaleFactorX;
            double scaleY = min * scaleFactorY;

            double scaledWidth = imageWidth * scaleX;
            double scaledHeight = imageHeight * scaleY;

            // 让图片居中
            double x = (pageWidth - scaledWidth) / 2;
            double y = (pageHeight - scaledHeight) / 2;

            gfx.DrawImage(image, x, y, scaledWidth, scaledHeight);

            // 保存 PDF 文件
            string pdfPath = Path.ChangeExtension(imagePath, ".pdf");
            document.Save(pdfPath);
            return pdfPath;
        }
        catch (Exception ex)
        {
            Log.Error("ConvertToPdf", ex);
            return "";
        }
    }
    // 打印pdf
    private static bool PrintPdf(string printerName, string pdfFile, short copies)
    {
        try
        {
            var fullPath = Path.GetFullPath(pdfFile);
            Log.Info($"fullPath:{fullPath}");
            //using var document = PdfiumPrinter.PdfDocument.Load(fullPath);
            //var printDocument = document.CreatePrintDocument();
            //printDocument.PrintController = new StandardPrintController();
            //printDocument.PrinterSettings = GetPrinterSettings(printerName, copies);
            //printDocument.Print();

            return true;
        }
        catch (Exception ex)
        {
            Log.Error("PrintPdf", ex);
            return false;
        }
    }

    private static PrinterSettings GetPrinterSettings(string printerName, short copies)
    {
        var printerSettings = new PrinterSettings();
        printerSettings.PrinterName = printerName;
        printerSettings.Duplex = Duplex.Simplex;
        printerSettings.FromPage = 1;
        printerSettings.ToPage = 1;
        printerSettings.Copies = copies;
        printerSettings.Collate = true;
        return printerSettings;
    }

}