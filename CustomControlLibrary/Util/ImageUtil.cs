using CustomControlLibrary.ViewModel;
using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace CustomControlLibrary.Util
{
    internal class ImageUtil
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
        private static void DrawImage(Graphics g, string imagePath, float width, float height, int x, int y)
        {
            // 加载图片
            var image = Image.FromFile(imagePath);
            g.DrawImage(image, x, y, width, height); // 绘制图片，使用给定的大小
        }

    }
}

