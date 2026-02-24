using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Threading;
using CustomControlLibrary.ViewModel;
using NAPS2.Images.Gdi;
using NAPS2.Pdf;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Test;

public class ImageTest
{
    public static string CreateA4Composition(PhotoItemVo[] fileList, string mergePath)
    {
        // A4纸张大小，单位是毫米，转换为像素（假设分辨率是180dpi）
        var canvasWidth = (int)(210 * 180 / 25.4); // A4 宽度
        var canvasHeight = (int)(297 * 180 / 25.4); // A4 高度

        // 创建一个新的位图作为输出
        var resultBitmap = new Bitmap(canvasWidth, canvasHeight);

        // 设置图形对象，用于在位图上绘制
        using (var g = Graphics.FromImage(resultBitmap))
        {
            // 设置背景颜色为白色
            g.FillRectangle(Brushes.White, 0, 0, canvasWidth, canvasHeight);


            for (global::System.Int32 i = 0; i < fileList.Length; i++)
            {
                var item = fileList[i];
                var w = (int)item.Width;
                var h = (int)item.Heigth;
                var imagesCount = fileList.Length;
                float scaledWidth = w * 180 / 25.4f; // 图片宽度（转换为像素）
                float scaledHeight = h * 180 / 25.4f; // 图片高度（转换为像素）

                // 计算图片之间的间距
                int totalHeight = (int)(scaledHeight * imagesCount); // 所有图片的总高度
                int marginY = (canvasHeight - totalHeight) / (imagesCount + 1); // 图片间距（上下间距）

                // 绘制每张图片
                int yOffset = marginY; // Y偏移量，用于绘制每张图片的位置

                int x = (canvasWidth - (int)scaledWidth) / 2; // 计算X坐标，使图片居中
                int y = yOffset + i * (int)(scaledHeight + marginY); // 计算Y坐标

                // 绘制图片
                DrawImage(g, item.ImagePath, scaledWidth, scaledHeight, x, y);
            }


        }

        // 保存生成的图像
        resultBitmap.Save(mergePath, ImageFormat.Png);

        return mergePath;
    }

    public static void CreateIDCardSizeImage(string inputPath, string outputPath)
    {
        // 身份证尺寸（毫米）
        var idCardWidthMM = 85.6f; // 身份证宽度
        var idCardHeightMM = 54f; // 身份证高度

        // 计算新的高度（两个身份证高度加上60mm）
        var totalHeightMM = 2 * idCardHeightMM + 60f; // 总高度

        // A4尺寸（毫米）
        var a4WidthMM = 210f; // A4宽度
        var a4HeightMM = 297f; // A4高度

        // 假设打印分辨率为300 DPI
        var dpi = 300f;

        // 转换为像素
        var idCardWidthPx = (int)(idCardWidthMM / 25.4f * dpi);
        var totalHeightPx = (int)(totalHeightMM / 25.4f * dpi);
        var a4WidthPx = (int)(a4WidthMM / 25.4f * dpi);
        var a4HeightPx = (int)(a4HeightMM / 25.4f * dpi);

        // 创建A4大小的位图
        using (var a4Image = new Bitmap(a4WidthPx, a4HeightPx))
        {
            using (var graphicsA4 = Graphics.FromImage(a4Image))
            {
                // 设置背景为白色
                graphicsA4.Clear(Color.White);

                // 加载原始图片
                using (var originalImage = new Bitmap(inputPath))
                {
                    // 计算缩放比例以确保宽度等于身份证宽度
                    var scale = (float)idCardWidthPx / originalImage.Width;

                    // 计算缩放后的尺寸
                    var newWidth = (int)(originalImage.Width * scale);
                    var newHeight = (int)(originalImage.Height * scale);

                    // 如果缩放后的高度超过指定高度，则按高度缩放
                    if (newHeight > totalHeightPx)
                    {
                        scale = (float)totalHeightPx / originalImage.Height;
                        newWidth = (int)(originalImage.Width * scale);
                        newHeight = totalHeightPx; // 保持总高度
                    }

                    // 计算偏移量以居中
                    var offsetX = (a4WidthPx - newWidth) / 2;
                    var offsetY = (a4HeightPx - newHeight) / 2;

                    // 绘制缩放后的原始图片
                    graphicsA4.DrawImage(originalImage, offsetX, offsetY, newWidth, newHeight);
                }
            }

            // 保存输出的图片
            a4Image.Save(outputPath, ImageFormat.Jpeg);
        }
    }


    private static void DrawImage(Graphics g, string imagePath, float width, float height, int x, int y)
    {
        // 以实际大小绘制图片
        var image = Image.FromFile(imagePath);
        g.DrawImage(image, x, y, width * 180 / 25.4f, height * 180 / 25.4f);
    }

    /// <summary>
    ///     重新绘制一张图，将图片从上下分开，为内部填充间距
    /// </summary>
    public static void InertLine(string originalImagePath = "", string newImagePath = "", int blankRowHeight = 20)
    {
        // 指定原始图片的路径
        originalImagePath = @"C:\Users\MC\Desktop\1724043957191.bmp";
        // 指定新图片的保存路径
        newImagePath = @"C:\Users\MC\Desktop\1724043957191Test.bmp";


        // 加载原始图片
        var originalImage = Image.FromFile(originalImagePath);

        // 获取原始图片的宽度和高度
        var width = originalImage.Width;
        var height = originalImage.Height;

        // 计算新图片的高度
        var newHeight = height + blankRowHeight;

        // 创建新的图片，其高度为原始图片高度加上空白区域的高度
        var newImage = new Bitmap(width, newHeight);

        // 创建 Graphics 对象用于绘制
        using (var g = Graphics.FromImage(newImage))
        {
            // 计算下方图片内容的新高度
            var half = height / 2;
            var newTopHeight = height - half;

            var sourceTopRect = new Rectangle(0, 0, width, half);
            // 目标矩形定义：从新图片的中间偏下的位置开始，向下绘制
            var destTopRect = new Rectangle(0, 0, width, newTopHeight);
            // 将原始图片的上半部分绘制到新图片上
            g.DrawImage(originalImage, sourceTopRect, destTopRect, GraphicsUnit.Pixel);

            // 计算下方图片内容的新高度
            var newBottomHeight = height - half;

            // 源矩形定义：从原始图片的中心点开始，向下绘制
            var sourceRect = new Rectangle(0, half, width, half);

            // 目标矩形定义：从新图片的中间偏下的位置开始，向下绘制
            var rowHeight = half + blankRowHeight;
            var destRect = new Rectangle(0, rowHeight, width, newBottomHeight);

            // 将原始图片的下半部分绘制到新图片上，并适当压缩
            g.DrawImage(originalImage, destRect, sourceRect, GraphicsUnit.Pixel);


            g.FillRectangle(Brushes.White, 0, half, width, blankRowHeight);
        }

        // 保存新的图片
        newImage.Save(newImagePath, ImageFormat.Bmp);

        // 清理资源
        originalImage.Dispose();
        newImage.Dispose();
    }

    public static string ConvertPdf(string imagePath)
    {
        var doc = new PdfDocument();
        try
        {
            // Read the original image and get its DPI
            using (var bitmap = new Bitmap(imagePath))
            {
                var dpiX = bitmap.HorizontalResolution;
                var dpiY = bitmap.VerticalResolution;

                // Calculate the actual size of the image in millimeters
                var imgWidthMm = bitmap.Width / dpiX * 25.4;
                var imgHeightMm = bitmap.Height / dpiY * 25.4;

                // Convert image dimensions to points
                var imgWidthPt = imgWidthMm * 72 / 25.4;
                var imgHeightPt = imgHeightMm * 72 / 25.4;

                // Read the image bytes for PdfSharp
                var b = File.ReadAllBytes(imagePath);


                using (var ms1 = new MemoryStream(b))
                {
                    var img = XImage.FromStream(ms1);
                    var page = doc.AddPage();

                    // Set the page size to match the image size
                    page.Width = imgWidthPt;
                    page.Height = imgHeightPt;

                    var xgr = XGraphics.FromPdfPage(page);

                    // Calculate the position to center the image on the page
                    var posX = (imgWidthPt - imgWidthPt) / 2;
                    var posY = (imgHeightPt - imgHeightPt) / 2;

                    // Draw the image on the page at its original size
                    xgr.DrawImage(img, posX, posY, imgWidthPt, imgHeightPt);

                    img.Dispose();
                }

                var pdfPath = imagePath.Substring(0, imagePath.LastIndexOf(".")) + ".pdf";

                doc.Save(pdfPath);
                return pdfPath;
            }
        }
        catch (Exception ex)
        {
            return "";
        }
        finally
        {
            doc.Dispose();
        }
    }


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
            printerSettings.PrinterName = "Canon GX4000 series";
            // 获取打印机的水平和垂直分辨率
            var widthDPI = printerSettings.DefaultPageSettings.PrinterResolution.X;
            var heightDPI = printerSettings.DefaultPageSettings.PrinterResolution.Y;
            widthDPI = 100;
            heightDPI = 100;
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
            var pdfPath = imagePath.Substring(0, imagePath.LastIndexOf(".")) + "test.pdf";
            document.Save(pdfPath);
            return pdfPath;
        }
        catch (Exception ex)
        {
            return "";
        }
    }

    public static string ConvertPdf1(string imagePath)
    {
        var i = 0;
        while (!File.Exists(imagePath) && i < 5)
        {
            i++;
            Thread.Sleep(1000);
        }

        var b = File.ReadAllBytes(imagePath);

        var doc = new PdfDocument();
        try
        {
            using (var ms1 = new MemoryStream(b))
            {
                var img = XImage.FromStream(ms1);
                var page = doc.AddPage();
                var xgr = XGraphics.FromPdfPage(page);
                xgr.DrawImage(img, 0, 0, page.Width.Value, page.Height.Value); //切记这里一定要指定宽高

                img.Dispose();
            }

            var pdfPath = imagePath.Substring(0, imagePath.LastIndexOf(".")) + "ConvertPdf1.pdf";


            doc.Save(pdfPath);
            return pdfPath;
        }
        catch (Exception ex)
        {
            return "";
        }
        finally
        {
            doc.Dispose();
        }
    }

    public static void PdFToImage(string pdfPath)
    {
        new GdiImageContext();
        var pdf = new PdfExporter(null);
        var arams = new PdfExportParams();
    }
}