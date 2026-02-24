using System.Collections.Generic;
using System.IO;

namespace PrinterUtility.Util;

public class FileIconUtil
{

    public static string GetIcon(string filepath)
    {
        var ext = Path.GetExtension(filepath).ToLower();
        var iconList = new Dictionary<string, string>
        {
            { ".pdf", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/pdf.png" },
            { ".doc", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/word.png" },
            { ".ppt", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/ppt.png" },
            { ".docx", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/word.png" },
            { ".xls", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/xlx.png" },
            { ".xlsx", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/xlx.png" },
            { ".png", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/png.png" },
            { ".jpeg", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/jpg.png" },
            { ".jpg", "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/jpg.png" }
        };
        return iconList.TryGetValue(ext, out var icon) ? icon : "";
    }
}