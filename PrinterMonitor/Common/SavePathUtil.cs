using System;
using System.IO;

namespace MonitorFromClient.Common
{
    internal class SavePathUtil
    {
        public static string GetFileName(string path, string id = "")
        {
            var todayFolder = Path.Combine(path, DateTime.Now.ToString("yyyyMMdd"));
            if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
            if (string.IsNullOrEmpty(id))
            {
                return Path.Combine(todayFolder, DateTime.Now.ToString("HH_mm_ss") + ".mp4"); ;
            }
            return Path.Combine(todayFolder,$"{id}.mp4");
        }
    }
}
