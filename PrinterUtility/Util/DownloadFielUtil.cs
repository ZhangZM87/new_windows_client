using System.IO;
using System;

namespace PrinterUtility.Util;

public class DownloadFileUtil
{

    // 获取文件目录，按日期创建文件夹
    public static string GetFileDir()
    {
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory), "Downloads");
        var todayFolder = Path.Combine(rootFolder, DateTime.Now.ToString("yyyyMMdd"));

        // 如果目录不存在，则创建它
        if (!Directory.Exists(todayFolder))
            Directory.CreateDirectory(todayFolder);

        return todayFolder;
    }


    /// <summary>
    /// 获取URL名称本地文件名，自动根据URL的扩展名生成文件名
    /// </summary>
    /// <param name="url">文件的URL</param>
    /// <returns>生成的本地文件路径</returns>

    public static string GetUrlFileName(string url)
    {
        // 获取文件存储路径
        var todayFolder = GetFileDir();

        // 获取URL中的文件名部分（包括扩展名）
        var uri = new Uri(url);
        var fileName = Path.GetFileName(uri.LocalPath);

        // 如果URL没有文件名部分，使用默认文件名
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpeg"; // 默认文件名
        }

        // 返回组合后的文件路径
        return Path.Combine(todayFolder, fileName);
    }
}