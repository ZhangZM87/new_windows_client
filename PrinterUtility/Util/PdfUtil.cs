using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using Ghostscript.NET;
using Ghostscript.NET.Rasterizer;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PrinterUtility.Enums;
using PrinterUtility.Extend;
using DImage = System.Drawing;

namespace PrinterUtility.Util;

public class PdfUtil
{
    private const int dpi = 300;

    private static readonly GhostscriptVersionInfo lastInstalledVersion =
        GhostscriptVersionInfo.GetLastInstalledVersion(
            GhostscriptLicense.GPL | GhostscriptLicense.AFPL,
            GhostscriptLicense.GPL
        );

    /// <summary>
    ///     pdf转图片文件
    /// </summary>
    /// <param name="pathToPdf"></param>
    /// <param name="savePath"></param>
    /// <param name="format"></param>
    /// <returns></returns>
    public static List<string> ConvertPdfToImageFile(
        string pathToPdf,
        string savePath = "",
        ImageFormatEnum format = ImageFormatEnum.Png
    )
    {
        if (!File.Exists(pathToPdf))
            // todo 文件不存在
            throw new FileNotFoundException(pathToPdf);
        var resultImages = new List<string>();

        const int desiredXDpi = dpi;
        var inputPdfPath = pathToPdf;
        var directoryInfo = new FileInfo(inputPdfPath).Directory;
        if (directoryInfo == null)
            return resultImages;

        if (string.IsNullOrEmpty(savePath))
        {
            savePath = Path.Combine(directoryInfo.FullName, "tempimages");
            Directory.CreateDirectory(savePath);
        }

        var lastInstalledVersion = GhostscriptVersionInfo.GetLastInstalledVersion(
            GhostscriptLicense.GPL | GhostscriptLicense.AFPL,
            GhostscriptLicense.GPL
        );

        using var rasterize = new GhostscriptRasterizer();

        using Stream inputStream = File.OpenRead(pathToPdf);
        rasterize.Open(inputStream, lastInstalledVersion, false);
        for (var pageNumber = 1; pageNumber <= rasterize.PageCount; pageNumber++)
        {
            var type = Enum.GetName(typeof(ImageFormatEnum), format);
            var pageFilePath = Path.Combine(savePath, $"Page_{pageNumber}.{type}");
            var img = rasterize.GetPage(desiredXDpi, pageNumber);
            img.Save(pageFilePath, format.ToImageFormat()); // 更正文件格式
            resultImages.Add(pageFilePath);
        }

        return resultImages;
    }

    /// <summary>
    ///     pdf 返回图片集合
    /// </summary>
    /// <param name="pathToPdf"></param>
    /// <returns></returns>
    public static List<DImage.Image> ConvertPdfToImage(string pathToPdf)
    {
        if (!File.Exists(pathToPdf))
            // todo 文件不存在
            throw new FileNotFoundException(pathToPdf);
        var resultImages = new List<DImage.Image>();

        const int desiredXDpi = dpi;
        var inputPdfPath = pathToPdf;
        var directoryInfo = new FileInfo(inputPdfPath).Directory;
        if (directoryInfo == null)
            return resultImages;
        var lastInstalledVersion = GhostscriptVersionInfo.GetLastInstalledVersion(
            GhostscriptLicense.GPL | GhostscriptLicense.AFPL,
            GhostscriptLicense.GPL
        );

        using var rasterize = new GhostscriptRasterizer();

        using Stream inputStream = File.OpenRead(pathToPdf);
        rasterize.Open(inputStream, lastInstalledVersion, false);

        for (var pageNumber = 1; pageNumber <= rasterize.PageCount; pageNumber++)
        {
            var img = rasterize.GetPage(desiredXDpi, pageNumber);
            resultImages.Add(img);
        }

        return resultImages;
    }

    /// <summary>
    ///     pdf 文件 经过转换成图片后再次转换成pdf 文件
    /// </summary>
    /// <param name="stream"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public static Stream Reset(Stream stream)
    {
        var images = new List<DImage.Image>();

        using var rasterize = new GhostscriptRasterizer();
        rasterize.Open(stream, lastInstalledVersion, false);
        for (var pageNumber = 1; pageNumber <= rasterize.PageCount; pageNumber++)
        {
            var img = rasterize.GetPage(dpi, pageNumber);
            images.Add(img);
        }

        var pdfStream = ImagesToPdf(images);
        return pdfStream;
    }

    public static Stream Reset(string pdfPath)
    {
        if (!File.Exists(pdfPath))
            // todo 文件不存在
            throw new FileNotFoundException(pdfPath);
        var images = new List<DImage.Image>();
        using Stream stream = File.OpenRead(pdfPath);
        return Reset(stream);
    }

    public static void ImagesToPdf(ICollection<BitmapImage> images, string pdfPath)
    {
        ImagesToPdfFile(images,pdfPath);
    }

    /// <summary>
    /// 从文件路径集合读取图片并生成 PDF。
    /// </summary>
    public static void ImagesToPdf(ICollection<string> imagePaths, string pdfPath)
    {
        var bitmapImages = imagePaths.Select(path =>
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad; // 确保文件可以释放
            image.EndInit();
            image.Freeze(); // 多线程安全
            return image;
        }).ToList();

        ImagesToPdf(bitmapImages, pdfPath);
    }


    public static void ImagesToPdfFile(ICollection<BitmapImage> images, string outputPath)
    {
        var document = new PdfDocument();

        foreach (var bitmapImage in images)
        {
            using var imageStream = new MemoryStream();
            BitmapEncoder encoder = GetEncoderForImage(bitmapImage);
            encoder.Frames.Add(BitmapFrame.Create(bitmapImage));
            encoder.Save(imageStream);
            imageStream.Position = 0;

            XImage xImage = XImage.FromStream(imageStream);
            var page = document.AddPage();
            page.Width = xImage.PointWidth;
            page.Height = xImage.PointHeight;

            using var gfx = XGraphics.FromPdfPage(page);
            gfx.DrawImage(xImage, 0, 0);
        }

        using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        document.Save(fs, false);
    }

    private static BitmapEncoder GetEncoderForImage(BitmapImage image)
    {
        // Default to JPEG encoder if format can't be determined
        if (image.Format == null)
            return new JpegBitmapEncoder();

        return image.Format.ToString() switch
        {
            "Jpeg" => new JpegBitmapEncoder(),
            "Png" => new PngBitmapEncoder(),
            "Bmp" => new BmpBitmapEncoder(),
            "Gif" => new GifBitmapEncoder(),
            "Tiff" => new TiffBitmapEncoder(),
            _ => new JpegBitmapEncoder() // Default fallback
        };
    }

    /// <summary>
    ///     pdf 多图片合并为pdf
    /// </summary>
    /// <param name="images"></param>
    /// <returns></returns>
    public static Stream ImagesToPdf(List<DImage.Image> images)
    {
        if (!images.Any()) throw new InvalidOperationException("图片数据为空");
        using var memoryStream = new MemoryStream();
        // 创建一个新的PDF文档
        var document = new PdfDocument();

        // 遍历每个Image对象并将其添加到PDF文档中
        foreach (var image in images)
        {
            // 创建新的PDF页面
            var page = document.AddPage();

            // 设置页面大小为图像大小
            using var ms1 = new MemoryStream();
            image.Save(ms1, ImageFormat.Png);
            // 设置读取位置
            ms1.Position = 0;
            using var img = XImage.FromStream(ms1);
            var xgr = XGraphics.FromPdfPage(page);
            //切记这里一定要指定宽高
            xgr.DrawImage(img, 0, 0, page.Width.Value, page.Height.Value);
        }

        // 创建一个新的MemoryStream来保存PDF文件
        var pdfStream = new MemoryStream();

        // 将PDF文档保存到MemoryStream中
        document.Save(pdfStream);

        // 重置流的位置到开始
        pdfStream.Position = 0;

        // 清理资源
        document.Close();

        // 返回包含PDF文件的MemoryStream
        return pdfStream;
    }


}