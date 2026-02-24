using System;

namespace PrinterUtility.Util;

public class FormatsUtil
{
    /// <summary>
    ///     下载速度格式化
    /// </summary>
    /// <param name="speedInBytes"></param>
    /// <returns></returns>
    public static string FormatSpeed(double speedInBytes)
    {
        return speedInBytes switch
        {
            // 小于 1 KB/s
            < 1024 => $"{speedInBytes} B/s",
            // 小于 1 MB/s
            < 1024 * 1024 => $"{speedInBytes / 1024.0:F2} KB/s",
            _ => $"{speedInBytes / (1024.0 * 1024.0):F2} MB/s"
        };
    }

    /// <summary>
    ///     格式化 int
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static int FormatInt(object obj)
    {
        if (obj != DBNull.Value && int.TryParse(obj.ToString(), out var result)) return result;
        return 0;
    }

    /// <summary>
    ///     格式化时间
    /// </summary>
    /// <param name="inputString"></param>
    /// <returns></returns>
    public static DateTime FormatDatetime(string inputString)
    {
        if (string.IsNullOrEmpty(inputString)) return DateTime.Now;
        try
        {
            // 去除多余的空格，并尝试解析日期
            var cleanedString = inputString.Replace(" - ", "-").Trim();
            return DateTime.Parse(cleanedString);
        }
        catch (FormatException ex) // 捕获特定的解析异常
        {
        }
        catch (Exception ex) // 捕获其他异常
        {
            // ignored
        }

        // 如果解析失败，返回当前时间或者 DateTime.MinValue
        return DateTime.Now;
    }
}