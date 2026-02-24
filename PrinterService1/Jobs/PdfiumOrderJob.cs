//using Autofac;
//using log4net;
//using Newtonsoft.Json;
//using PdfiumViewer;
//using PrinterCommon.Models.DbModel;
//using PrinterCommon.Models.Vo;
//using PrinterService.Config;
//using PrinterService.Services;
//using PrinterUtility.Print;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Drawing.Printing;
//using System.IO;
//using System.Linq;
//using System.Printing;
//using System.Threading.Tasks;
//using PrinterService.Interfaces;
//using Settings = PrinterService.Properties.Settings;

//namespace PrinterService.Jobs;

//public class PdfiumOrderJob : IPrintJobLogInterface
//{
//    private static readonly ILog Log = LogManager.GetLogger(typeof(PdfiumOrderJob));
//    private static readonly PrinterJobService PrinterJobService = AutofacConfig.Container?.Resolve<PrinterJobService>();

//    private static readonly Dictionary<string, string> PaperTypes = new()
//    {
//        { "AutoSelect", "自动选择" },
//        { "Archival", "存档" },
//        { "BackPrintFilm", "背面印刷薄膜" },
//        { "Bond", "书写纸" },
//        { "CardStock", "卡纸" },
//        { "Continuous", "连续纸" },
//        { "EnvelopePlain", "普通信封" },
//        { "EnvelopeWindow", "透明窗口信封" },
//        { "Fabric", "布料" },
//        { "HighResolution", "高分辨率" },
//        { "Label", "标签" },
//        { "MultiLayerForm", "多层表格" },
//        { "MultiPartForm", "多部分表格" },
//        { "Photographic", "照片纸" },
//        { "PhotographicFilm", "照片胶片" },
//        { "PhotographicGlossy", "光面照片纸" },
//        { "PhotographicHighGloss", "高光面照片纸" },
//        { "PhotographicMatte", "哑光照片纸" },
//        { "PhotographicSatin", "缎面照片纸" },
//        { "PhotographicSemiGloss", "半光面照片纸" },
//        { "Plain", "普通纸" },
//        { "Screen", "屏幕" },
//        { "ScreenPaged", "分页屏幕" },
//        { "Stationery", "文具" },
//        { "TabStockFull", "全尺寸标签纸" },
//        { "TabStockPreCut", "预切标签纸" },
//        { "Transparency", "透明胶片" },
//        { "TShirtTransfer", "T恤转印纸" },
//        { "Default", "默认纸张" }
//    };

//    private readonly PrintJobs printJob;

//    public PdfiumOrderJob(PrintJobs job)
//    {
//        printJob = null;
//        printJob = job;
//        StatPrint();
//    }

//    private void StatPrint()
//    {
//        try
//        {
//            Log.Info("StatPrint:" + JsonConvert.SerializeObject(printJob));
//            Log.Info($"printJob.JobSetting.DefaultSetting:{printJob.JobSetting.DefaultSetting}");
//            if (printJob.JobSetting.DefaultSetting == false)
//                StartCustom();
//            else
//                StartDefault();
//            Log.Info("endPrint");
//        }
//        catch (Exception ex)
//        {
//            Log.Error("StatPrint:Fail" + JsonConvert.SerializeObject(printJob));
//            Log.Error("StatPrint:Fail", ex);
//            printJob.Status = 0;
//            _ = PrinterJobService.Update(printJob);
//            UpdateOrderStatus();
//        }
//    }

//    //自定义
//    private void StartCustom()
//    {
//        var ext = printJob.FileUrl.Substring(printJob.FileUrl.LastIndexOf("."));
//        if (!string.IsNullOrEmpty(printJob.JobSetting.MediaType) && printJob.JobSetting.MediaType != "默认纸张")
//            SetPageMediaType(printJob.DeviceName, printJob.JobSetting.MediaType);
//        if (ext == ".png" || ext == ".jpeg" || ext == ".jpg")
//        {
//            PrintPhoto();
//            Task.Run(() =>
//            {
//                try
//                {
//                    Log.Info($"=====write StartCustom PrintPhoto error start===={ext}");
//                    PrinterErrorRepository.AddPrinterErrorQueue(printJob.DeviceName, "PrinterService", printJob.Id);
//                    Log.Info($"=====write StartCustom PrintPhoto error end==== {ext}");
//                }
//                catch (Exception ex)
//                {
//                    Log.Error(ex);
//                }
//            });
//        }
//        else
//        {
//            PrintPdf();
//            //Task.Run(() =>
//            //{
//            //    try
//            //    {
//            //        log.Info($"=====write StartCustom PrintPdf error start===={ext}");
//            //        PrinterErrorRepository.AddPrinterErrorQueue(printJob.DeviceName, "PrinterService", printJob.Id);
//            //        log.Info($"=====write StartCustom PrintPdf error end==== {ext}");
//            //    }
//            //    catch (Exception ex)
//            //    {
//            //        log.Error(ex);
//            //    }
//            //});
//        }
//    }

//    //默认
//    private void StartDefault()
//    {
//        var ext = printJob.FileUrl.Substring(printJob.FileUrl.LastIndexOf("."));
//        if (ext == ".png" || ext == ".jpeg" || ext == ".jpg")
//            PrintPhotoWithPdf();
//        //Task.Run(() =>
//        //{
//        //    try
//        //    {
//        //        log.Info($"=====write StartDefault PrintPhotoWithPdf error start===={ext}");
//        //        PrinterErrorRepository.AddPrinterErrorQueue(printJob.DeviceName, "PrinterService", printJob.Id);
//        //        log.Info($"=====write StartCustom PrintPhotoWithPdf error end==== {ext}");
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        log.Error(ex);
//        //    }
//        //});
//        else
//            PrintPdf();
//        //Task.Run(() =>
//        //{
//        //    try
//        //    {
//        //        log.Info($"=====write StartDefault PrintPdf error start===={ext}");
//        //        PrinterErrorRepository.AddPrinterErrorQueue(printJob.DeviceName, "PrinterService", printJob.Id);
//        //        log.Info($"=====write StartCustom PrintPdf error end==== {ext}");
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        log.Error(ex);
//        //    }
//        //});
//    }

//    //更新状态
//    private async void UpdateOrderStatus()
//    {
//        try
//        {
//            var url = "/api/cloud/win/confirmPrintJob";
//            var postData = new
//                { sn = Settings.Default.DeviceSn, job_id = printJob.Id, status = printJob.Status, msg = "提交打印机失败" };
//            await CurlClient.PostAsync<ResultSuccess>(url, postData);
//        }
//        catch (Exception exception)
//        {
//            // ignored
//            Log.Error($"UpdateOrderStatus ex{exception}");
//        }
//    }

//    // 打印图片
//    private bool PrintPhoto()
//    {
//        var printDocument = new PrintDocument();
//        // 设置打印机名称
//        printDocument.PrinterSettings.PrinterName = printJob.DeviceName;
//        printDocument.OriginAtMargins = true;
//        printDocument.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
//        printDocument.PrintController = new StandardPrintController();
//        // 设置打印机纸张类型为照片纸
//        foreach (PaperSize paperSize in printDocument.PrinterSettings.PaperSizes)
//            if (paperSize.PaperName == printJob.JobSetting.Paper)
//            {
//                Log.Info("纸张类型：" + paperSize);
//                printDocument.DefaultPageSettings.PaperSize = paperSize;
//                break;
//            }

//        // 设置打印机纸张来源
//        foreach (PaperSource paperSource in printDocument.PrinterSettings.PaperSources)
//            if (paperSource.SourceName.ToLower() == printJob.JobSetting.Bin)
//            {
//                printDocument.DefaultPageSettings.PaperSource = paperSource;
//                break;
//            }

//        printDocument.DefaultPageSettings.Color = printJob.JobSetting.OutputColor == "Color";
//        //if(printJob.JobSetting.MediaType != "默认设置" && printJob.JobSetting.MediaType != "")
//        //{
//        //    foreach (PrinterResolution resolution in printDocument.PrinterSettings.PrinterResolutions)
//        //    {
//        //        if(resolution.Kind.ToString() == printJob.JobSetting.MediaType)
//        //        {
//        //            printDocument.DefaultPageSettings.PrinterResolution = resolution;
//        //        }
//        //    }
//        //}
//        printDocument.PrinterSettings.Copies = getCopies();
//        printDocument.DocumentName = printJob.Id;
//        printDocument.BeginPrint += BeginPrintHandler;
//        printDocument.PrintPage += PrintPhotoPage;
//        printDocument.EndPrint += EndPrintHandler;
//        // 执行打印操作
//        printDocument.Print();
//        return true;
//    }

//    private void BeginPrintHandler(object sender, PrintEventArgs e)
//    {
//        Log.Info("BeginPrintHandler：" + printJob.Id);
//    }

//    private void EndPrintHandler(object sender, PrintEventArgs e)
//    {
//        //PrintJobs.UpdateStatusById(printJob.Id);
//        Log.Info("EndPrintHandler：" + printJob.Id);
//    }

//    private void PrintPhotoPage(object sender, PrintPageEventArgs e)
//    {
//        // 加载照片
//        using (var image = Image.FromFile(printJob.LocalPath))
//        {
//            // 获取打印纸的大小
//            var paperRect = e.PageSettings.PrintableArea;
//            // 计算图像在纸上的缩放比例，以确保完整打印在纸上
//            var widthRatio = paperRect.Width / image.Width;
//            var heightRatio = paperRect.Height / image.Height;
//            var scaleFactor = Math.Min(widthRatio, heightRatio);
//            // 计算打印图像的位置和大小
//            var scaledWidth = (int)(image.Width * scaleFactor);
//            var scaledHeight = (int)(image.Height * scaleFactor);
//            var x = (int)((paperRect.Width - scaledWidth) / 2);
//            var y = (int)((paperRect.Height - scaledHeight) / 2);
//            var destRect = new Rectangle(x, y, scaledWidth, scaledHeight);
//            // 绘制缩放后的图像
//            using (var graphics = e.Graphics)
//            {
//                graphics.DrawImage(image, destRect);
//            }
//        }
//    }

//    private string SetRotate(string filePath, int pageWidth, int pageHeight)
//    {
//        // 加载图像
//        using (var image = new Bitmap(filePath))
//        {
//            var imageWidth = image.Width;
//            var imageHeight = image.Height;
//            // 计算图像和页面的长宽比
//            var imageAspectRatio = (double)imageWidth / imageHeight;
//            var pageAspectRatio = (double)pageWidth / pageHeight;
//            // 如果图像的长宽比大于页面的长宽比，旋转图像90度
//            if (imageWidth > imageHeight)
//            {
//                var path = filePath.Replace(".png", "_1.png").Replace(".jpg", "_1.jpg").Replace(".jpeg", "_1.jpeg");
//                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
//                // 保存旋转后的图像
//                image.Save(path);
//                return path;
//            }

//            return filePath;
//        }
//    }

//    // 打印pdf
//    private bool PrintPdf()
//    {
//        var pdfFilePath = printJob.LocalPath;
//        var fullPath = Path.GetFullPath(pdfFilePath);
//        using (var document = PdfDocument.Load(fullPath))
//        {
//            var printDocument = document.CreatePrintDocument();
//            printDocument.PrinterSettings = GetPrinterSettings();
//            printDocument.DocumentName = printJob.Id;
//            printDocument.PrintController = new StandardPrintController();
//            printDocument.BeginPrint += BeginPrintHandler;
//            printDocument.EndPrint += EndPrintHandler;

//            // 添加打印事件处理程序
//            printDocument.PrintPage += PrintPageHandler;
//            printDocument.Print();
//        }

//        return true;

//        void PrintPageHandler(object sender, PrintPageEventArgs e)
//        {
//            // 将PDF文件的内容发送给打印机
//            var pdfBytes = File.ReadAllBytes(pdfFilePath);
//            var memoryStream = new MemoryStream(pdfBytes);
//            e.Graphics.DrawImage(Image.FromStream(memoryStream), 0, 0);
//        }
//    }


//    private PrinterSettings GetPrinterSettings()
//    {
//        var printerSettings = new PrinterSettings();
//        // 设置打印机名称
//        printerSettings.PrinterName = printJob.DeviceName;
//        // 设置打印机纸张来源
//        foreach (PaperSource paperSource in printerSettings.PaperSources)
//            if (paperSource.SourceName.ToLower() == printJob.JobSetting.Bin)
//            {
//                printerSettings.DefaultPageSettings.PaperSource = paperSource;
//                break;
//            }

//        // 设置纸张
//        // 宽度和高度以百分之一英寸为单位
//        var paperSize = new PaperSize("A4", 1169, 827);
//        foreach (PaperSize ps in printerSettings.PaperSizes)
//            if (ps.PaperName == printJob.JobSetting.Paper)
//                paperSize = ps;
//        Log.Info("paperSize.PaperName" + paperSize.PaperName);
//        printerSettings.DefaultPageSettings.PaperSize = paperSize;
//        // 设置双面打印
//        // 根据打印机设置使用默认值，也可以使用 Duplex.Horizontal 或 Duplex.Vertical
//        if (printJob.JobSetting.Duplex == "TwoSidedLongEdge")
//            printerSettings.Duplex = Duplex.Vertical;
//        else if (printJob.JobSetting.Duplex == "TwoSidedShortEdge")
//            printerSettings.Duplex = Duplex.Horizontal;
//        else if (printJob.JobSetting.Duplex != "OneSided")
//            printerSettings.Duplex = Duplex.Horizontal;
//        else
//            printerSettings.Duplex = Duplex.Simplex;
//        // 设置打印范围
//        if (printJob.JobSetting.PageRange != "")
//        {
//            var parts = printJob.JobSetting.PageRange.Split('-');
//            if (parts.Length >= 2)
//                if (int.TryParse(parts[0], out var fromPage) && int.TryParse(parts[1], out var toPage))
//                {
//                    // 现在，fromPage 和 toPage 包含从字符串转换而来的整数值
//                    printerSettings.FromPage = fromPage;
//                    printerSettings.ToPage = toPage;
//                    printerSettings.PrintRange = PrintRange.SomePages;
//                }
//        }

//        if (printJob.JobSetting.OutputColor == "Color")
//            printerSettings.DefaultPageSettings.Color = true;
//        else
//            printerSettings.DefaultPageSettings.Color = false;
//        printerSettings.Copies = getCopies();
//        //打印分辨率
//        //if (printJob.JobSetting.MediaType != "默认设置" && printJob.JobSetting.MediaType != "")
//        //{
//        //    foreach (PrinterResolution resolution in printerSettings.PrinterResolutions)
//        //    {
//        //        if (resolution.Kind.ToString() == printJob.JobSetting.MediaType)
//        //        {
//        //            printerSettings.DefaultPageSettings.PrinterResolution = resolution;
//        //        }
//        //    }
//        //}
//        return printerSettings;
//    }

//    private short getCopies()
//    {
//        short Copies = 1;
//        if (short.TryParse(printJob.JobSetting.PrintCopiesNumber, out Copies))
//            if (Copies == 0)
//                Copies = 1;
//        return Copies;
//    }

//    //打印队列
//    private void SetPageMediaType(string printerName, string mediaTypeName)
//    {
//        try
//        {
//            using (var ps = new PrintServer())
//            {
//                using (var queue = new PrintQueue(ps, printerName, PrintSystemDesiredAccess.AdministratePrinter))
//                {
//                    var printTicket = queue.UserPrintTicket;
//                    var printCapabilites = queue.GetPrintCapabilities();
//                    var mediaTypeKey = PaperTypes.FirstOrDefault(x => x.Value == mediaTypeName).Key;
//                    var mediaType = (PageMediaType)Enum.Parse(typeof(PageMediaType), mediaTypeKey);
//                    if (printCapabilites.PageMediaTypeCapability.Contains(mediaType))
//                    {
//                        Log.Info($"mediaType:{mediaType}");
//                        printTicket.PageMediaType = mediaType;
//                    }
//                    else
//                    {
//                        Log.Info($"mediaType:{PageMediaType.Plain}");
//                        printTicket.PageMediaType = PageMediaType.Plain;
//                    }

//                    queue.UserPrintTicket = printTicket;
//                    queue.Commit();
//                }
//            }
//        }
//        catch (Exception e)
//        {
//            Log.Error("SetPageMediaType", e);
//        }
//    }

//    private void PrintPhotoWithPdf()
//    {
//        var res = PrintImageJob.Start(printJob.DeviceName, printJob.LocalPath, getCopies());
//        if (res == false) PrintPhoto();
//    }
//}