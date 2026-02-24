using System;
using System.IO;
using System.Threading.Tasks;
using log4net;

namespace Printer.Tools;

internal class LogCleaner
{
    private static readonly ILog log = LogManager.GetLogger(typeof(LogCleaner));

    public static void ClearStart()
    {
        // 定义日志目录
        string[] logDirectories =
        {
            @"logs\app",
            @"logs\client",
            @"logs\scan",
            @"logs\service",
            @"logs\smart",
            @"logs\feeder"
        };

        Task.Run(async () =>
        {
            while (true)
            {
                // 调用清理日志方法
                CleanOldLogs(logDirectories, 2);
                await Task.Delay(1000 * 60 * 60 * 12); // 每24小时执行一次
            }
        });
    }

    /// <summary>
    ///     清理指定目录下超过指定天数的日志文件
    /// </summary>
    /// <param name="directories">日志目录数组</param>
    /// <param name="days">保留的天数</param>
    private static void CleanOldLogs(string[] directories, int days)
    {
        foreach (var dir in directories)
            // 如果目录存在
            if (Directory.Exists(dir))
                try
                {
                    // 获取目录下所有日志文件
                    var logFiles = Directory.GetFiles(dir, "*.log");

                    foreach (var file in logFiles)
                    {
                        // 获取文件的最后写入时间
                        var lastWriteTime = File.GetLastWriteTime(file);

                        // 如果文件超过指定的天数
                        if ((DateTime.Now - lastWriteTime).TotalDays > days)
                        {
                            // 删除文件
                            File.Delete(file);
                            log.Info($"Deleted log file: {file}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Info($"An error occurred while cleaning logs in directory {dir}: {ex.Message}");
                }
            else
                log.Info($"Directory does not exist: {dir}");
    }
}