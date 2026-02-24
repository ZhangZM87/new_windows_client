using System;
using System.Text.RegularExpressions;

namespace PrinterUtility.Util;

public class DomainUtil
{
    /// <summary>
    ///     移除 URL 中的协议头（http:// 或 https://）以及末尾的斜杠。
    /// </summary>
    /// <param name="url">完整的 URL。</param>
    /// <returns>去除协议头和末尾斜杠后的 URL。</returns>
    public static string RemoveProtocolAndTrailingSlash(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uriResult))
            throw new ArgumentException("Invalid URL", nameof(url));

        var host = uriResult.Host;
        var path = uriResult.PathAndQuery.TrimEnd('/');

        return host + path;
    }


    /// <summary>
    /// 是否是ip 192.168.xx.xx
    /// </summary>
    /// <param name="url"></param>
    /// <returns></returns>
    public static bool IsValidIp(string url)
    {
        //// ip 替换成域名
        Regex regex = new Regex(@"(\b(?:\d{1,3}\.){3}\d{1,3}\b)");
        Match match = regex.Match(url);
        return match.Success;
    }
}