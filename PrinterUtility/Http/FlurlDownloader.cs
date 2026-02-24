using Flurl.Http;
using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace PrinterUtility.Http
{
    public class FlurlDownloader : IDownLoader
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(FlurlDownloader));
        private static Flurl.Http.FlurlClient _client = FlurlClient._client;
        public event Action<string> DownFileSpeedEvent;
        public event Action<string> DownloadErrorEvent;
        public event Action<int> DownloadProgressEvent;
        public event Action<string, string> DownLoadCompleteEvent;
        public event Action<string> DownloadStarted;

        public async Task<bool> BatchDownloadFileAsync(List<string> fileUrls, string downloadDir)
        {
            foreach (var url in fileUrls)
            {
                DownloadFileByDirAsync(url, downloadDir);
            }
            return true;
        }

        public async Task<bool> DownloadFileAsync(string fileUrl, string filePath)
        {
            try
            {
                var path = Path.GetDirectoryName(filePath);
                var fileName = Path.GetFileName(filePath);
                DownloadStarted?.Invoke(filePath);
                await _client.Request(fileUrl)
                    .WithTimeout(TimeSpan.FromMinutes(5))
                    .WithHeader("Connection", "close")
                    .DownloadFileAsync(path, fileName);
                return true;
            }
            //catch (SocketException exception)
            //{


            //}
            //catch (WebException web)
            //{


            //}
            catch (Exception ex)
            {
                Log.Error($"DownloadFileAsync {ex}");
                DownloadErrorEvent?.Invoke(ex.Message);
            }

            return false;
        }

        public async Task<(bool, string)> DownloadFileByDirAsync(string fileUrl, string downloadDir)
        {
            // 获取URL中的文件名部分（包括扩展名）
            var uri = new Uri(fileUrl);
            var fileName = Path.GetFileName(uri.LocalPath);
            // 返回组合后的文件路径
            fileName = Path.Combine(downloadDir, fileName);
            if (await DownloadFileAsync(fileUrl, fileName))
            {
                return (true, fileName);
            }
            return (false, fileName);
        }
    }
}
