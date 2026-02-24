using log4net;
using PrinterService.Helper;
using System;
using System.Drawing;
using System.IO;

namespace PrinterService.Services
{
    [PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
    internal class FileValiderService
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(FileValiderService));

        public bool Valid(string filePath, out string message)
        {
            message = string.Empty;
            if (!File.Exists(filePath))
            {
                Log.Error($"{filePath} 文件不存在！");
                message = LangHelper.GetLocalizedString("FILE_DOESNT_EXIST");
                return false;
            }
            var ext = Path.GetExtension(filePath).ToLowerInvariant();

            switch (ext)
            {
                case ".png" or ".jpeg" or ".jpg" or ".bmp":
                    {
                        if (!IsImageValid(filePath))
                        {
                            message = LangHelper.GetLocalizedString("ImageFileCorruption");
                            return false;
                        }
                        break;
                    }
                case ".pdf":
                    {
                        if (!PdfValidator.IsPdfValid(filePath))
                        {
                            message = LangHelper.GetLocalizedString("PdfFileCorrupted");
                            return false;
                        }
                        break;
                    }
                default:
                    {
                        var localizedString = LangHelper.GetLocalizedString("UnsupportedFileFormat", formatArgs: ext);
                        message = localizedString;
                        return false;
                    }
            }
            return true;
        }


        /// <summary>
        /// 检测图片是否完整（未损坏）
        /// </summary>
        /// <param name="filePath">图片文件路径</param>
        /// <returns>如果图片完整返回 true，否则返回 false</returns>
        public static bool IsImageValid(string filePath)
        {
            try
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                using (var img = Image.FromStream(fs, useEmbeddedColorManagement: false, validateImageData: true))
                {
                    // 如果成功创建了 Image 对象，说明图片是完整的
                    return true;
                }
            }
            catch (Exception ex)
            {
                Log.Error($"图片损坏或格式错误: {ex.Message}");
                return false;
            }
        }
    }
}
