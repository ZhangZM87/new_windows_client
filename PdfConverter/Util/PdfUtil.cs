using System.Drawing.Imaging;
using Ghostscript.NET;
using Ghostscript.NET.Rasterizer;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PrinterConerver.Enums;
using PrinterConerver.Extend;
using DImage = System.Drawing;

namespace PrinterConerver.Util;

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

    /// <summary>
    ///     pdf 多图片合并为pdf
    /// </summary>
    /// <param name="images"></param>
    /// <returns></returns>
    public static Stream ImagesToPdf(List<DImage.Image> images)
    {
        if (images.Count == 0) throw new InvalidOperationException("图片数据为空");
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
            using var img = XImage.FromStream(() => { return ms1; });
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