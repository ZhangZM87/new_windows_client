using System;
using System.IO;

namespace PrinterUtility.Util;

public static class PathUtil
{
    /// <summary>
    ///     生成图片路径
    /// </summary>
    /// <returns></returns>
    public static string GetImageFilePath()
    {
        var todayFolder = GetFileDir();
        var now = DateTimeOffset.UtcNow;
        var filename = now.ToUnixTimeMilliseconds();
        return Path.Combine(todayFolder, filename + ".jpeg");
    }

    /// <summary>
    ///     生成文件夹路径
    /// </summary>
    /// <returns></returns>
    public static string GetFileDir()
    {
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory), "Downloads");
        var todayFolder = Path.Combine(rootFolder, DateTime.Now.ToString("yyyyMMdd"));
        if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
        return todayFolder;
    }
}