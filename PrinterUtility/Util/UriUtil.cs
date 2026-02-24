using System.IO;
using System.Reflection;

namespace PrinterUtility.Util;

public class UriUtil
{
    public static string UriToLocalPath(string voiceSource)
    {
        var rootFolder = Assembly.GetEntryAssembly()?.Location;
        var basePath = Path.GetDirectoryName(rootFolder);
        var path = Path.Combine(voiceSource.Replace("pack://siteoforigin:,,,/", basePath + "\\")).Replace("/", "\\");
        return path;
    }
}