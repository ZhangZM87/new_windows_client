//using NAPS2.Images;
//using NAPS2.Images.Gdi;
//using NAPS2.Pdf;
//using NAPS2.Scan;
//using PdfSharpCore.Drawing;
//using PdfSharpCore.Pdf;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;

//namespace PrinterCore.Utils
//{
//    public class PdfUtil
//    {
//        public static async Task ResetPdf(string file, string newFile)
//        {
//            // Create PDF file path
//            var targetFilePath = newFile;

//            // 设置扫描上下文
//            using var scanningContext = new ScanningContext(new GdiImageContext()); // 根据需要调整
//            // 导入原始PDF
//            var pdfImporter = new PdfImporter(scanningContext);
//            int i = 1;
//            var asyncEnumerable = pdfImporter.Import(file);
//            List<string> lines = new List<string> { };
//            try
//            {
//                await foreach (var image in asyncEnumerable)
//                {
//                    var fileName = Path.Combine(file, $"page{i++}.jpg");
//                    lines.Add(fileName);
//                    image.Save(fileName);
//                }
//            }
//            catch (Exception ex)
//            {

//            }
            
//            // 导出所有图像为新的PDF文件
//            //var pdfExporter = new PdfExporter(scanningContext);
//            //await pdfExporter.Export(targetFilePath, images);
//            //
//            ImagesToPdf(lines, targetFilePath);



//        }


//        /// <summary>
//        ///     将多个图片合并为 PDF，并保存到指定目标路径
//        /// </summary>
//        /// <param name="imagePaths">图片文件路径列表</param>
//        /// <param name="targetPath">目标PDF文件路径</param>
//        private static void ImagesToPdf(List<string> imagePaths, string targetPath)
//        {
//            if (imagePaths == null || !imagePaths.Any())
//                throw new InvalidOperationException("图片路径数据为空");

//            // 创建一个新的PDF文档
//            using var document = new PdfDocument();

//            // 遍历每个图片路径并将其添加到PDF文档中
//            foreach (var imagePath in imagePaths)
//            {
//                // 检查文件是否存在
//                if (!File.Exists(imagePath))
//                    throw new FileNotFoundException($"找不到图片文件: {imagePath}");

//                // 创建新的PDF页面
//                var page = document.AddPage();

//                // 读取图像文件并设置页面大小
//                using var img = XImage.FromFile(imagePath);
//                var xgr = XGraphics.FromPdfPage(page);
//                // 切记这里一定要指定宽高
//                xgr.DrawImage(img, 0, 0, page.Width.Value, page.Height.Value);
//            }

//            // 保存PDF文档到目标路径
//            document.Save(targetPath);
//        }
//    }
//}
