using System.IO;
using System;
using log4net;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PrinterClient
{
    internal static class Cleaner
    {
        private static readonly string ParentDirectory = MainWindow.GetParentDirectory();

        private static readonly ILog Log = LogManager.GetLogger(typeof(Cleaner));
        public static async Task StartClear()
        {
            Cleaner.ClearUserCache();
            DeleteDownloadFile();
            DeleteReCordFile();
            DeleteLocalReCordFile();
            await Task.Run(DeleteLogs);
        }

        private static void DeleteLocalReCordFile()
        {
            XmlConfig xmlConfig = new XmlConfig();
            var filePath = xmlConfig.Read("localRecordPath");
            var fileDirectory = "C:\\Temp";
            if (!string.IsNullOrEmpty(filePath))
            {
                fileDirectory = filePath;
            }
            Log.Info($"删除本地音视频文件目录{fileDirectory}");
            DeleteOldDirectories(fileDirectory, MainWindow.videoCacheDay);
        }

        private static void DeleteReCordFile()
        {
            var fileDirectory = Path.Combine(ParentDirectory, "Records");
            Log.Info($"删除音视频文件目录{fileDirectory}");
            DeleteOldDirectories(fileDirectory, MainWindow.catchDay);
        }

        private static void DeleteDownloadFile()
        {
            var fileDirectory = Path.Combine(ParentDirectory, "Downloads");
            Log.Info($"删除下载文件目录{fileDirectory}");
            DeleteOldDirectories(fileDirectory, MainWindow.catchDay);
        }

        /// <summary>
        /// 删除七天之外的日志
        /// </summary>
        private static void DeleteLogs()
        {

            var logsDirectory = Path.Combine(ParentDirectory, "logs");
            Log.Info($"删除日志文件目录{logsDirectory}");
            var logFiles = new List<string>();
            // 日志文件名数组
            var logFileNames = new[] { "app", "scan", "service", "client", "smart", "screen", "feeder" };

            // 检查文件并加入到列表
            foreach (var logFileName in logFileNames)
            {
                var logFilePath = Path.Combine(logsDirectory, logFileName);
                if (Directory.Exists(logFilePath))
                {
                    logFiles.Add(logFilePath);
                }
                else
                {
                    Log.Warn($"日志文件不存在: {logFilePath}");
                }
            }

            try
            {
                // 删除文件
                foreach (var logFile in logFiles)
                {
                    DeleteOldFiles(logFile, 3); // 确保DeleteOldFiles处理空指针或其他错误
                }
            }
            catch (Exception ex)
            {
                Log.Error($"DeleteLogs过程中出现错误: {ex.Message}", ex);
            }
        }


        /// <summary>
        /// 删除目录下所有旧文件
        /// </summary>
        /// <param name="directoryPath">天数以外</param>
        /// <param name="day"></param>
        public static void DeleteOldFiles(string directoryPath, int day)
        {
            Log.Info($"开始删除目录{directoryPath}{day}天前数据");
            if (!Directory.Exists(directoryPath))
            {
                return;
            }

            var files = Directory.GetFiles(directoryPath);
            var sevenDaysAgo = DateTime.Now.AddDays(-day);

            foreach (var file in files)
            {
                var fileInfo = new FileInfo(file);
                if (fileInfo.LastWriteTime >= sevenDaysAgo) continue;
                try
                {
                    fileInfo.Delete();
                }
                catch (Exception ex)
                {
                    Log.Error($"删除文件时出错: {file} - {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 删除目录下所有旧目录
        /// </summary>
        /// <param name="parentDirectory"></param>
        /// <param name="day"></param>
        public static void DeleteOldDirectories(string parentDirectory, int day)
        {
            if (!Directory.Exists(parentDirectory))
            {
                Log.Info("目录不存在。");
                return;
            }

            var directories = Directory.GetDirectories(parentDirectory);
            var sevenDaysAgo = DateTime.Now.AddDays(-day);

            foreach (var directory in directories)
            {
                var directoryName = Path.GetFileName(directory);

                // 检查目录名称是否符合 yyyyMMdd 格式
                if (!DateTime.TryParseExact(directoryName, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None,
                        out var directoryDate)) continue;
                if (directoryDate >= sevenDaysAgo) continue;
                try
                {
                    Directory.Delete(directory, true); // true 表示递归删除
                    Log.Info($"已删除目录: {directory}");
                }
                catch (Exception ex)
                {
                    Log.Error($"删除目录时出错: {directory} - {ex.Message}");
                }
            }
        }

        /// <summary>
        ///     删除用户数据缓存
        /// </summary>
        /// <param name="name"></param>
        public static void ClearUserCache(string name = "")
        {
            try
            {
                var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                var printerServicePath = Path.Combine(localAppData, @"PrinterService");
                if (Directory.Exists(printerServicePath) && (name == "" || name == "PrinterService"))
                    Directory.Delete(printerServicePath, true);
                var printerScanPath = Path.Combine(localAppData, @"PrinterScan");
                if (Directory.Exists(printerScanPath) && (name == "" || name == "PrinterScan"))
                    Directory.Delete(printerScanPath, true);
                var printerScreenPath = Path.Combine(localAppData, @"PrinterScreen");
                if (Directory.Exists(printerScreenPath) && (name == "" || name == "PrinterScreen"))
                    Directory.Delete(printerScreenPath, true);
                var printerSmartPath = Path.Combine(localAppData, @"PrinterSmart");
                if (Directory.Exists(printerSmartPath) && (name == "" || name == "PrinterSmart"))
                    Directory.Delete(printerSmartPath, true);
                var printerFeederPath = Path.Combine(localAppData, @"PrinterFeeder");
                if (Directory.Exists(printerFeederPath) && (name == "" || name == "PrinterFeeder"))
                    Directory.Delete(printerFeederPath, true);
            }
            catch (Exception ex)
            {
                Log.Info("ClearUserCache", ex);
            }
        }
    }
}
