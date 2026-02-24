//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Drawing;
//using System.Drawing.Printing;
//using System.Threading.Tasks;
//using PdfSharpCore.Pdf;
//using PrinterCore.Core.PrinterConfig;
//using PrinterCore.Model;
//using PrinterUtility.Util;
//using Point = System.Drawing.Point;

namespace PrinterCore.Core.PrintJob;

//public class PdfPrintJob
//{
//    private int _currentPage = 1;
//    private List<Image>.Enumerator _images;
//    public event Action PrintStart;
//    public event Action PrintFail;
//    public event Action PrintComplete;
//    private readonly string _filePath;
//    private readonly string _printName;
//    private readonly PaperSize _paperSize;

//    public PdfPrintJob(string filePath, string printName = null, PaperSize paperSize = null)
//    {
//        _filePath = filePath;
//        _printName = printName;
//        _paperSize = paperSize ?? GetDefaultPaperSize();

//    }
//    private PdfDocument document;
//    private PaperSize GetDefaultPaperSize()
//    {
//        // Default to A4 (8.27" x 11.69") in hundredths of inches
//        return new PaperSize("A4", 827, 1169);
//    }

//    public Task<bool> Print()
//    {
//        var result = Task.FromResult(false);
//        try
//        {
//            var printerSettings = new PrinterSettings
//            {
//                PrinterName = _printName,
//                PrintFileName = _filePath,
//            };


//            int dpiX = 300;
//            int dpiY = 300;

//            var printDocument = new PrintDocument();
//            printDocument.PrintPage += OnPrintPage;
//            //printDocument.PrintPage += PrintDoc_PrintPage;
//            printDocument.BeginPrint += OnBeginPrint;
//            printDocument.EndPrint += OnEndPrint;

//            printDocument.PrintController = new StandardPrintController();
//            printDocument.PrinterSettings = printerSettings;

//            // Set paper size and orientation
//            printDocument.DefaultPageSettings.PaperSize = _paperSize;


//            try
//            {
//                //document = PdfDocument.Load(_filePath);
//                printDocument.DefaultPageSettings.Landscape = ShouldUseLandscape(printDocument);

//                _images = ConvertPdfToImages(_filePath, dpiX, dpiY).GetEnumerator();
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine($"Error converting PDF: {ex.Message}");
//                PrintFail?.Invoke();
//                Console.WriteLine(ex);
//                return Task.FromResult(false);
//            }

//            printDocument.Print();
//            return Task.FromResult(true);
//        }
//        catch (Exception ex)
//        {
//            Debug.WriteLine($"Error while printing PDF: {ex.Message}");
//            PrintFail?.Invoke();
//        }

//        return result;
//    }

//    private bool ShouldUseLandscape(PrintDocument printDocument)
//    {
//        using var pdf = PdfDocument.Load(_filePath);
//        if (pdf.PageCount == 0) return false;

//        var pageSize = pdf.PageSizes[0];
//        var paperSize = printDocument.DefaultPageSettings.PaperSize;

//        // Compare aspect ratios to determine orientation
//        float pdfAspect = pageSize.Width / pageSize.Height;
//        float paperAspect = paperSize.Width / (float)paperSize.Height;

//        return pdfAspect > paperAspect;
//    }

//    void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
//    {
//        if (_currentPage < document.PageCount)
//        {
//            e.Graphics.DrawImage(document.Render(_currentPage, 800, 1100, true),
//                                 0, 0, e.PageBounds.Width, e.PageBounds.Height);

//            _currentPage++; // 打印下一页
//            e.HasMorePages = _currentPage < document.PageCount; // 还有页的话继续打印
//        }
//        else
//        {
//            e.HasMorePages = false; // 结束打印
//        }
//    }

//    private void OnPrintPage(object sender, PrintPageEventArgs e)
//    {
//        try
//        {
//            if (!_images.MoveNext())
//            {
//                e.HasMorePages = false;
//                return;
//            }

//            var image = _images.Current;
//            e.Graphics.DrawImage(image, new Point(0, 0));
//            _currentPage++;
//            Console.WriteLine(_currentPage);
//            e.HasMorePages = _images.MoveNext();
//        }
//        catch (Exception ex)
//        {
//            Debug.WriteLine($"Error printing page: {ex.Message}");
//            e.HasMorePages = false;
//        }
//    }

//    private List<Image> ConvertPdfToImages(string pdfPath, int dpiX, int dpiY)
//    {
//        var images = new List<Image>();
//        using var pdf = PdfDocument.Load(pdfPath);

//        foreach (var pageSize in pdf.PageSizes)
//        {
//            // Convert PDF points to inches (1 point = 1/72 inch)
//            var pdfWidthInch = pageSize.Width / 72.0;
//            var pdfHeightInch = pageSize.Height / 72.0;

//            // Calculate render dimensions based on paper size and DPI
//            int renderWidth = (int)(_paperSize.Width / 100.0 * dpiX);
//            int renderHeight = (int)(_paperSize.Height / 100.0 * dpiY);

//            // Maintain aspect ratio
//            var aspectRatio = pageSize.Width / pageSize.Height;
//            if (renderHeight * aspectRatio > renderWidth)
//                renderHeight = (int)(renderWidth / aspectRatio);
//            else
//                renderWidth = (int)(renderHeight * aspectRatio);

//            var image = pdf.Render(
//                images.Count,
//                renderWidth,
//                renderHeight,
//                dpiX,
//                dpiY,
//                PdfRenderFlags.Annotations
//            );

//            images.Add(image);
//        }

//        return images;
//    }

//    private void OnBeginPrint(object sender, EventArgs e) => PrintStart?.Invoke();
//    private void OnEndPrint(object sender, EventArgs e) => PrintComplete?.Invoke();
//}