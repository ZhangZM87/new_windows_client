using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PrinterUtility.Http
{
    public interface IDownLoader
    {
        event Action<string> DownFileSpeedEvent;
        event Action<string> DownloadErrorEvent;
        event Action<int> DownloadProgressEvent;
        event Action<string> DownloadStarted;

        /// <summary>
        ///  fileUrl filePath
        /// </summary>
        event Action<string, string> DownLoadCompleteEvent;

        Task<bool> DownloadFileAsync(string fileUrl, string filePath);
        Task<(bool, string)> DownloadFileByDirAsync(string fileUrl, string downloadDir);

        Task<bool> BatchDownloadFileAsync(List<string> fileUrls, string downloadDir);
    }
}
