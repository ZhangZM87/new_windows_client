using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace PrinterFeeder.Library;

public class DrawingImage : IDisposable
{
    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    /// <summary>
    ///     图像合成到a4 纸上
    /// </summary>
    /// <param name="fileList"></param>
    /// <param name="w"></param>
    /// <param name="h"></param>
    /// <returns></returns>
    public static string CreateA4Composition(string[] fileList, float w, float h)
    {
        var canvasWidth = (int)(210 * 180 / 25.4); // A4 宽度
        var canvasHeight = (int)(297 * 180 / 25.4); // A4 高度

        var resultBitmap = new Bitmap(canvasWidth, canvasHeight);

        using (var g = Graphics.FromImage(resultBitmap))
        {
            g.FillRectangle(Brushes.White, 0, 0, canvasWidth, canvasHeight); // 设置底色为白色
            // 第一张图片在上半部分中间
            DrawImage(g, fileList[0], w, h, (canvasWidth - (int)(w * 180 / 25.4)) / 2,
                (canvasHeight / 2 - (int)(h * 180 / 25.4)) / 2);
            // 第二张图片在下半部分中间
            if (fileList.Length > 1 && fileList[1] != null)
                DrawImage(g, fileList[1], w, h, (canvasWidth - (int)(w * 180 / 25.4)) / 2,
                    canvasHeight / 2 + (canvasHeight / 2 - (int)(h * 180 / 25.4)) / 2);
        }

        // 保存为图像文件
        var filepath = GetFilePath();
        resultBitmap.Save(filepath, ImageFormat.Png);
        resultBitmap = null;
        return filepath;
    }

    private static void DrawImage(Graphics g, string imagePath, float width, float height, int x, int y)
    {
        // 以实际大小绘制图片
        var image = Image.FromFile(imagePath);
        g.DrawImage(image, x, y, width * 180 / 25.4f, height * 180 / 25.4f);
    }

    public static string GetFilePath()
    {
        var todayFolder = GetFileDir();
        var now = DateTimeOffset.UtcNow;
        var filename = now.ToUnixTimeMilliseconds();
        return Path.Combine(todayFolder, filename + ".jpeg");
    }

    /// <summary>
    ///     生成图片名称
    /// </summary>
    /// <returns></returns>
    public static string GetImageFileName()
    {
        var todayFolder = GetFileDir();
        var now = DateTimeOffset.UtcNow;
        var filename = now.ToUnixTimeMilliseconds();
        return Path.Combine(todayFolder, filename + ".jpeg");
    }

    public static string GetFileDir()
    {
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory), "Downloads");
        var todayFolder = Path.Combine(rootFolder, DateTime.Now.ToString("yyyyMMdd"));
        if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
        return todayFolder;
    }

    ~DrawingImage()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}