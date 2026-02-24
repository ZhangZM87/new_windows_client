using Downloader;
using log4net;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PrinterUtility.Http
{
    public class Downloader : IDownLoader
    {
        private double perSecondSpeed;
        private int perProgress;
        private static readonly ILog Log = LogManager.GetLogger(typeof(Downloader));
        private static DownloadConfiguration DefaultDownloadOpt = new DownloadConfiguration()
        {
            ChunkCount = 4,
            ParallelCount = 4,
            ClearPackageOnCompletionWithFailure = true,
            MaxTryAgainOnFailover = 3,
            Timeout = 1000
        };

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
            var path = Path.GetDirectoryName(filePath);
            var fileName = Path.GetFileName(filePath);
            IDownload download = DownloadBuilder.New()
                .WithUrl(fileUrl)
                .WithFileName(fileName)
                .WithDirectory(path)
                .WithConfiguration(DefaultDownloadOpt)
                .Build();

            download.DownloadProgressChanged += DownloadProgressChanged;
            download.DownloadFileCompleted += DownloadFileCompleted;
            download.DownloadStarted += Download_DownloadStarted;
            await download.StartAsync();
            var result = download.Package.Status == DownloadStatus.Completed && download.Package.SaveProgress == 100 && download.Package.IsSaveComplete && File.Exists(filePath);
            return result;
        }

        private void Download_DownloadStarted(object sender, DownloadStartedEventArgs e)
        {
            DownloadStarted?.Invoke(e.FileName);
        }

        public async Task<(bool, string)> DownloadFileByDirAsync(string fileUrl, string downloadDir)
        {
            IDownload download = DownloadBuilder.New()
            .WithUrl(fileUrl)
              .WithDirectory(downloadDir)
              .WithConfiguration(DefaultDownloadOpt)
              .Build();
            download.DownloadProgressChanged += DownloadProgressChanged;
            download.DownloadFileCompleted += DownloadFileCompleted;
            download.DownloadStarted += Download_DownloadStarted; ;
            await download.StartAsync();
            var fileName = download.Package.FileName;
            if (File.Exists(fileName) && download.Package?.Status == DownloadStatus.Completed && download.Package.SaveProgress == 100 && download.Package.IsSaveComplete)
            {
                return (true, fileName);
            }
            return (false, fileName);
        }

        private void DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                Log.Error($"{e.Error}");
                Debug.Write(e.Error.Message);
                DownloadErrorEvent?.Invoke(e.Error.Message);
            }
            else
            {
                if (e.Cancelled)
                {
                    // 任务被取消
                }
                if (e.UserState is DownloadPackage package)
                {
                    DownLoadCompleteEvent?.Invoke(package.Urls.First(), package.FileName);
                }

            }
        }

        private void DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            //下载进度
            var progress = (int)e.ProgressPercentage;
            if (perProgress != progress)
            {
                perProgress = progress;
                Debug.WriteLine($"DownloadProgressChanged{progress}");
                DownloadProgressEvent?.Invoke(progress);
            }
            var bytesPerSecondSpeed = e.BytesPerSecondSpeed;
            if (perSecondSpeed == bytesPerSecondSpeed)
            {
                return;
            }
            perSecondSpeed = bytesPerSecondSpeed;
            var s = FormatsUtil.FormatSpeed(e.BytesPerSecondSpeed);
            Debug.WriteLine($" Downloader {s}");
            DownFileSpeedEvent?.Invoke(s);
        }


    }
}
