using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Brush = System.Drawing.Brush;
using Brushes = System.Drawing.Brushes;

namespace PrinterUtility.Util;

public class ImageUtil
{


    public static string CreateA4Composition(string[] fileList, float w, float h, string mergePath)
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

            // 计算每张图片的宽高和位置
            int imagesCount = fileList.Length;
            float scaledWidth = w * 180 / 25.4f; // 图片宽度（转换为像素）
            float scaledHeight = h * 180 / 25.4f; // 图片高度（转换为像素）

            // 计算图片之间的间距
            int totalHeight = (int)(scaledHeight * imagesCount); // 所有图片的总高度
            int marginY = (canvasHeight - totalHeight) / (imagesCount + 1); // 图片间距（上下间距）

            // 绘制每张图片
            int yOffset = marginY; // Y偏移量，用于绘制每张图片的位置
            for (int i = 0; i < imagesCount; i++)
            {
                int x = (canvasWidth - (int)scaledWidth) / 2; // 计算X坐标，使图片居中
                int y = yOffset + i * (int)(scaledHeight + marginY); // 计算Y坐标

                // 绘制图片
                DrawImage(g, fileList[i], scaledWidth, scaledHeight, x, y);
            }
        }

        // 保存生成的图像
        resultBitmap.Save(mergePath, ImageFormat.Png);

        return mergePath;
    }

    private static void DrawImage(Graphics g, string imagePath, float width, float height, int x, int y)
    {
        // 加载图片
        var image = Image.FromFile(imagePath);
        g.DrawImage(image, x, y, width, height); // 绘制图片，使用给定的大小
    }
    /// <summary>
    ///     将文件从中间分割，在中间填充颜色
    /// </summary>
    /// <param name="originalImagePath"></param>
    /// <param name="newImagePath"></param>
    /// <param name="blankRowHeight">填充高度</param>
    /// <param name="brush"></param>
    /// <exception cref="FileNotFoundException"></exception>
    public static void InertLine(string originalImagePath, string newImagePath, int blankRowHeight = 20,
        Brush brush = null)
    {
        if (!File.Exists(originalImagePath)) throw new FileNotFoundException($"文件{originalImagePath} 未找到");

        brush ??= Brushes.White;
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
        using var g = Graphics.FromImage(newImage);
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


        g.FillRectangle(brush, 0, half, width, blankRowHeight);
        // 保存新的图片
        newImage.Save(newImagePath, ImageFormat.Bmp);
        // 清理资源
        originalImage.Dispose();
        newImage.Dispose();
    }

    /// <summary>
    ///     包含身份证正反面的图片转为a4大小图片
    /// </summary>
    /// <param name="inputPath"></param>
    /// <param name="outputPath"></param>
    public static void CreateIDCardSizeImage(string inputPath, string outputPath, float scaleFactor = 1.04f)
    {
        // 身份证尺寸（毫米）
        var idCardWidthMM = 85.6f; // 身份证宽度
        var idCardHeightMM = 54f; // 身份证高度

        // 计算新的高度（两个身份证高度加上60mm）
        var totalHeightMM = 2 * idCardHeightMM * scaleFactor + 80f; // 总高度根据比例调整

        // A4尺寸（毫米）
        var a4WidthMM = 210f; // A4宽度
        var a4HeightMM = 297f; // A4高度

        // 假设打印分辨率为300 DPI
        var dpi = 350f;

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
                    var scale = idCardWidthPx * scaleFactor / originalImage.Width;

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

    /// <summary>
    ///     旋转图片
    /// </summary>
    /// <param name="inputPath"></param>
    /// <param name="outputPath"></param>
    /// <param name="numberDegrees">旋转度数</param>
    public static void RotateImage(string inputPath, string outputPath, int numberDegrees = 180)
    {
        // 加载图片
        using var originalImage = Image.FromFile(inputPath);
        // 创建旋转的矩阵
        using var rotatedBitmap = new Bitmap(originalImage.Width, originalImage.Height);
        rotatedBitmap.SetResolution(originalImage.HorizontalResolution, originalImage.VerticalResolution);
        using var g = Graphics.FromImage(rotatedBitmap);
        g.TranslateTransform((float)originalImage.Width / 2, (float)originalImage.Height / 2);
        g.RotateTransform(numberDegrees); // 旋转 180 度
        g.TranslateTransform(-(float)originalImage.Width / 2, -(float)originalImage.Height / 2);

        // 使用高质量的插值方式
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(originalImage, new Point(0, 0));
        // 保存旋转后的图片
        rotatedBitmap.Save(outputPath);
    }


    /// <summary>
    ///     判断后缀名是否是图片
    /// </summary>
    /// <param name="Ext"></param>
    /// <returns></returns>
    public static bool IsImage(string ext)
    {
        // 获取文件扩展名并将其转换为小写
        var extension = ext.ToLower();
        // 定义常见图片文件扩展名的数组
        string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".ico" };

        // 判断文件扩展名是否在图片扩展名数组中
        return Array.Exists(imageExtensions, ext => ext == extension);
    }

    #region 身份证复印转a4

    /// <summary>
    ///     合成阴影图片
    /// </summary>
    /// <param name="baseImage"></param>
    /// <param name="overlayImagePath"></param>
    /// <param name="offsetX"></param>
    /// <param name="offsetY"></param>
    /// <returns></returns>
    public static Bitmap OverlayImages(Bitmap baseImage, string overlayImagePath, int offsetX, int offsetY)
    {
        // 加载基础图片
        using (var overlayImage = new Bitmap(overlayImagePath))
        {
            // 计算合成图像的大小
            var combinedWidth = Math.Max(baseImage.Width, offsetX + overlayImage.Width);
            var combinedHeight = Math.Max(baseImage.Height, offsetY + overlayImage.Height);

            // 创建一个新的位图用于合成两张图片
            var combinedImage = new Bitmap(combinedWidth, combinedHeight);

            using (var g = Graphics.FromImage(combinedImage))
            {
                g.DrawImage(overlayImage, offsetX, offsetY);
                // 先绘制基础图片
                g.DrawImage(baseImage, 0, 0);

                // 设置要填充的颜色为黑色
                //using (SolidBrush brush = new SolidBrush(Color.Black))
                //{
                //    // 绘制右下角的 5x5 区域
                //    g.FillRectangle(brush, baseImage.Width - 10, baseImage.Height - 10, 10, 10);
                //}

                return combinedImage; // 返回合成后的图像
            }
        }
    }


    /// <summary>
    ///     为两张身份证大小的图片添加右下角的椭圆阴影，并将它们放在一张A4大小的图片上，支持自定义中间间距
    /// </summary>
    /// <param name="imagePath1">第一张图片的路径</param>
    /// <param name="imagePath2">第二张图片的路径</param>
    /// <param name="outputPath">输出A4图片的路径</param>
    /// <param name="spacing">两张图片之间的间距（像素）</param>
    /// <param name="shadowOffset">阴影的偏移量</param>
    /// <param name="blurRadius">阴影的模糊半径</param>
    public static void AddShadowAndCombineOnA4(string imagePath1, string imagePath2,
        string backGroundImage,
        string outputPath, int spacing, float scaleFactor = 1.05f)
    {
        // 打开两张身份证图片
        using (var image1 = Image.FromFile(imagePath1))
        using (var image2 = Image.FromFile(imagePath2))
        {
            // 裁剪为身份证大小，并添加圆角
            var croppedImage1 = CropImageWithRoundedCorners(image1);
            var croppedImage2 = CropImageWithRoundedCorners(image2);

            // 为每张图片添加右下角的椭圆阴影
            var imageWithShadow1 = OverlayImages(croppedImage1, backGroundImage, 3, 3);
            var imageWithShadow2 = OverlayImages(croppedImage2, backGroundImage, 3, 3);


            // 身份证尺寸（毫米）
            var idCardWidthMM = 85.6f; // 身份证宽度
            var idCardHeightMM = 54f; // 身份证高度

            // 计算新的高度（两个身份证高度加上60mm）
            var totalHeightMM = 2 * idCardHeightMM * scaleFactor + 80f; // 总高度根据比例调整

            // A4尺寸（毫米）
            var a4WidthMM = 210f; // A4宽度
            var a4HeightMM = 297f; // A4高度

            // 假设打印分辨率为300 DPI
            var dpi = 350f;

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

                    // 加载两张原始图片
                    var originalImage1 = imageWithShadow1;
                    var originalImage2 = imageWithShadow2;

                    // 计算第一个图片的缩放比例，以确保宽度等于身份证宽度
                    var scale1 = idCardWidthPx * scaleFactor / originalImage1.Width;

                    // 计算第一个图片缩放后的尺寸
                    var newWidth1 = (int)(originalImage1.Width * scale1);
                    var newHeight1 = (int)(originalImage1.Height * scale1);

                    // 如果第一个图片缩放后的高度超过指定高度，则按高度缩放
                    if (newHeight1 > totalHeightPx)
                    {
                        scale1 = (float)totalHeightPx / originalImage1.Height;
                        newWidth1 = (int)(originalImage1.Width * scale1);
                        newHeight1 = totalHeightPx; // 保持总高度
                    }

                    // 计算第二个图片的缩放比例
                    var scale2 = idCardWidthPx * scaleFactor / originalImage2.Width;

                    // 计算第二个图片缩放后的尺寸
                    var newWidth2 = (int)(originalImage2.Width * scale2);
                    var newHeight2 = (int)(originalImage2.Height * scale2);

                    // 如果第二个图片缩放后的高度超过指定高度，则按高度缩放
                    if (newHeight2 > totalHeightPx)
                    {
                        scale2 = (float)totalHeightPx / originalImage2.Height;
                        newWidth2 = (int)(originalImage2.Width * scale2);
                        newHeight2 = totalHeightPx; // 保持总高度
                    }

                    // 计算两个图片总高度，考虑间隔
                    var totalHeightWithSpacing = newHeight1 + spacing + newHeight2;

                    // 计算两个图片的居中偏移量（整体垂直居中）
                    var offsetY1 = (a4HeightPx - totalHeightWithSpacing) / 2;
                    var offsetX1 = (a4WidthPx - newWidth1) / 2; // 第一个图水平居中

                    // 绘制第一个图片
                    graphicsA4.DrawImage(originalImage1, offsetX1, offsetY1, newWidth1, newHeight1);

                    // 计算第二个图片的偏移量
                    var offsetY2 = offsetY1 + newHeight1 + spacing; // 第二个图位于第一个图下方，间隔80像素
                    var offsetX2 = (a4WidthPx - newWidth2) / 2; // 第二个图水平居中

                    // 绘制第二个图片
                    graphicsA4.DrawImage(originalImage2, offsetX2, offsetY2, newWidth2, newHeight2);
                }

                // 保存输出的图片
                a4Image.Save(outputPath, ImageFormat.Jpeg);
            }
        }
    }

    private static Bitmap CropImageWithRoundedCorners(Image image)
    {
        // 定义身份证的像素大小
        var IdCardWidthPixels = 430; // 具体像素根据实际需求调整
        var IdCardHeightPixels = 270; // 具体像素根据实际需求调整
        var CornerRadius = 40; // 圆角半径，可根据需求调整

        // 创建新的位图，大小为身份证大小
        var roundedImage = new Bitmap(IdCardWidthPixels, IdCardHeightPixels);

        using (var g = Graphics.FromImage(roundedImage))
        {
            g.Clear(Color.Transparent); // 确保背景透明
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 创建圆角矩形路径
            using (var path = new GraphicsPath())
            {
                AddRoundedRectangle(path, new Rectangle(0, 0, IdCardWidthPixels, IdCardHeightPixels), CornerRadius);
                g.SetClip(path);

                // 将原始图片缩放并绘制到身份证大小
                var scaleX = (float)IdCardWidthPixels / image.Width;
                var scaleY = (float)IdCardHeightPixels / image.Height;
                var scale = Math.Min(scaleX, scaleY); // 保持比例

                // 计算绘制位置以居中
                var destWidth = (int)(image.Width * scale);
                var destHeight = (int)(image.Height * scale);
                var offsetX = (IdCardWidthPixels - destWidth) / 2;
                var offsetY = (IdCardHeightPixels - destHeight) / 2;

                // 先绘制原始图像
                g.DrawImage(image, new Rectangle(offsetX, offsetY, destWidth, destHeight));
            }
        }

        return roundedImage;
    }

    // 辅助方法：向路径中添加圆角矩形
    private static void AddRoundedRectangle(GraphicsPath path, Rectangle rectangle, int cornerRadius)
    {
        path.AddArc(rectangle.X, rectangle.Y, cornerRadius, cornerRadius, 180, 90); // 左上角
        path.AddArc(rectangle.X + rectangle.Width - cornerRadius, rectangle.Y, cornerRadius, cornerRadius, 270,
            90); // 右上角
        path.AddArc(rectangle.X + rectangle.Width - cornerRadius, rectangle.Y + rectangle.Height - cornerRadius,
            cornerRadius, cornerRadius, 0, 90); // 右下角
        path.AddArc(rectangle.X, rectangle.Y + rectangle.Height - cornerRadius, cornerRadius, cornerRadius, 90,
            90); // 左下角
        path.CloseFigure();
    }

    #endregion
}