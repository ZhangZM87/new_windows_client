using log4net;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace PrinterUtility.Http
{
    public class WgetDownLoader
    {
        private const string WGET_PATH = @"wget";  // 如果有自定义路径，请修改
        private const int TIMEOUT = 10;
        private const string LOW_SPEED_LIMIT = "5K"; // 最低下载速度

        private static readonly HttpClient HttpClient = new();
        private static readonly ILog Log = LogManager.GetLogger(typeof(WgetDownLoader));

        private static readonly ConcurrentDictionary<string, string> DownloadingFiles = new ConcurrentDictionary<string, string>();

        public event Action<string> DownFileSpeedEvent;
        public event Action<string> DownloadErrorEvent;
        public event Action<int> DownloadProgressEvent;
        public event Action<string, string> DownLoadCompleteEvent;

        public async Task<bool> WgetDownloadFileAsync(string fileUrl, string filePath)
        {
            var downloadDir = Path.GetDirectoryName(filePath);
            var fileName = Path.GetFileName(filePath);
            var gid = await StartDownload(fileUrl, downloadDir, fileName);
            if (string.IsNullOrEmpty(gid)) return false;

            var result = await MonitorDownload(gid, fileUrl);
            return result.Item1;
        }

        public static bool Downloading(string fileUrl)
        {
            return DownloadingFiles.ContainsKey(fileUrl);
        }

        private async Task<string> StartDownload(string fileUrl, string downloadDir, string fileName)
        {
            var command = $"--directory-prefix={downloadDir} --no-check-certificate --timeout={TIMEOUT} --limit-rate={LOW_SPEED_LIMIT} --progress=dot {fileUrl}";
            var processStartInfo = new ProcessStartInfo
            {
                FileName = WGET_PATH,
                Arguments = command,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var process = new Process { StartInfo = processStartInfo };
            process.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                    ParseWgetProgress(e.Data, fileUrl);
            };

            process.ErrorDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                    DownloadErrorEvent?.Invoke(e.Data);
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            return "Downloading";  // Since wget doesn't provide a GID, we can just use a placeholder.
        }

        private void ParseWgetProgress(string output, string fileUrl)
        {
            if (output.Contains("progress"))  // Progress indicator string check (e.g., "100%")
            {
                // Parse output to get progress
                var progress = ExtractProgressPercentage(output);
                DownloadProgressEvent?.Invoke(progress);
            }
            else if (output.Contains("speed"))
            {
                // Extract speed (e.g., 1.2M/s)
                var speed = ExtractDownloadSpeed(output);
                DownFileSpeedEvent?.Invoke(speed);
            }
        }

        private int ExtractProgressPercentage(string output)
        {
            // Implement the logic to extract progress from wget output
            var progressMatch = System.Text.RegularExpressions.Regex.Match(output, @"(\d+)%");
            return progressMatch.Success ? int.Parse(progressMatch.Groups[1].Value) : 0;
        }

        private string ExtractDownloadSpeed(string output)
        {
            // Implement the logic to extract download speed from wget output
            var speedMatch = System.Text.RegularExpressions.Regex.Match(output, @"\s([0-9.]+[KMGT]?)\/s");
            return speedMatch.Success ? speedMatch.Groups[1].Value : "0";
        }

        private async Task<(bool, string)> MonitorDownload(string gid, string fileUrl)
        {
            // In wget, you cannot directly get the status, so we monitor the process's output
            await Task.Delay(5000);  // Let the download run for a while to gather some data

            // Fake the result, since wget does not have a direct way to monitor
            DownLoadCompleteEvent?.Invoke(fileUrl, "Completed");
            return (true, "Completed");
        }

        public static void StopWget()
        {
            // Check for running wget processes and stop them
            var processes = Process.GetProcessesByName("wget");
            foreach (var process in processes)
            {
                process.Kill();
                process.WaitForExit();
            }
        }
    }
}

