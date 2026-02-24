using log4net;
using PdfSharp.Pdf.IO;
using System.IO;

namespace PrinterService.Helper
{
    public class PdfValidator
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PdfValidator));
        public static bool IsPdfValid(string filePath)
        {
            // 先快速检查 PDF 头部，减少加载时间
            if (!HasValidPdfHeader(filePath))
            {
                Log.Error($"PDF{filePath} 头部损坏");
                return false;
            }


            try
            {
                //using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                //using var pdf = PdfDocument.Load(stream);
                //using var page = pdf.Render(0, 1, 1, true); // 仅渲染第一页，避免加载整个文档
                //return page != null;
                using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var pdf = PdfReader.Open(stream, PdfDocumentOpenMode.Import);
                return pdf.PageCount > 0;
            }
            catch
            {
                Log.Error($"解析失败，PDF{filePath} 损坏");
                return false; // 解析失败，PDF 损坏
            }
            //return true;
        }

        private static bool HasValidPdfHeader(string filePath)
        {
            try
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[5];
                    fs.Read(buffer, 0, 5);
                    string header = System.Text.Encoding.ASCII.GetString(buffer);
                    return header.StartsWith("%PDF-"); // PDF 文件应以 "%PDF-" 开头
                }
            }
            catch
            {
                Log.Error($"读取PDF{filePath} 文件失败");
                return false;
            }
        }
    }
}
