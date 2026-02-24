using log4net;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace PrinterUtility.Http
{
    public class DownloaderManager : IDownLoader
    {
        private List<Type> downLoaderTypes = new List<Type>();
        public event Action<string> DownFileSpeedEvent;
        public event Action<string> DownloadErrorEvent;
        public event Action<int> DownloadProgressEvent;
        public event Action<string, string> DownLoadCompleteEvent;
        public event Action<string> DownloadStarted;

        private static readonly ILog Log = LogManager.GetLogger(typeof(DownloaderManager));

        public DownloaderManager()
        {
            downLoaderTypes.Add(typeof(Downloader));
            downLoaderTypes.Add(typeof(Aria2DownLoader));
            downLoaderTypes.Add(typeof(FlurlDownloader));
            downLoaderTypes.Add(typeof(FileDownloader));
        }

        private IDownLoader Init(IDownLoader downLoader)
        {
            downLoader.DownloadProgressEvent += DownLoader_DownloadProgressEvent;
            downLoader.DownloadErrorEvent += DownLoader_DownloadErrorEvent;
            downLoader.DownLoadCompleteEvent += DownLoader_DownLoadCompleteEvent;
            downLoader.DownFileSpeedEvent += DownLoader_DownFileSpeedEvent;
            downLoader.DownloadStarted += DownLoader_DownloadStarted;
            return downLoader;
        }

        private void DownLoader_DownloadStarted(string fileName)
        {
            DownloadStarted?.Invoke(fileName);
        }

        public async Task<bool> BatchDownloadFileAsync(List<string> fileUrls, string downloadDir)
        {
            foreach (var downLoaderType in downLoaderTypes)
            {
                try
                {
                    object instance = Activator.CreateInstance(downLoaderType);
                    if (instance is IDownLoader downLoader)
                    {
                        Init(downLoader);
                        await downLoader.BatchDownloadFileAsync(fileUrls, downloadDir);
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex);
                }

            }
            return false;
        }

        private void DownLoader_DownFileSpeedEvent(string obj)
        {
            DownFileSpeedEvent?.Invoke(obj);
        }

        private void DownLoader_DownLoadCompleteEvent(string arg1, string arg2)
        {
            DownLoadCompleteEvent?.Invoke(arg1, arg2);
        }

        private void DownLoader_DownloadErrorEvent(string obj)
        {
            Debug.WriteLine(obj);
            DownloadErrorEvent?.Invoke(obj);
        }

        private void DownLoader_DownloadProgressEvent(int obj)
        {
            DownloadProgressEvent?.Invoke(obj);
        }

        public async Task<bool> DownloadFileAsync(string fileUrl, string filePath)
        {
            foreach (var downLoaderType in downLoaderTypes)
            {
                try
                {
                    object instance = Activator.CreateInstance(downLoaderType);
                    if (instance is IDownLoader downLoader)
                    {
                        Init(downLoader);
                        if (await downLoader.DownloadFileAsync(fileUrl, filePath))
                        {
                            return true;
                        }
                    }
                    FileDownloadErr(filePath);
                }
                catch (Exception ex)
                {
                    FileDownloadErr(filePath, ex);
                }

            }
            return false;
        }

        private void FileDownloadErr(string filePath, Exception ex = null)
        {
            if (ex != null)
            {
                Log.Error(ex);
            }
            else
            {
                Log.Error($"文件{filePath}下载不完成，切换下载器");
            }
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        public async Task<(bool, string)> DownloadFileByDirAsync(string fileUrl, string downloadDir)
        {
            foreach (var downLoaderType in downLoaderTypes)
            {
                try
                {
                    object instance = Activator.CreateInstance(downLoaderType);
                    if (instance is IDownLoader downLoader)
                    {
                        Init(downLoader);
                        var result = await downLoader.DownloadFileByDirAsync(fileUrl, downloadDir);
                        if (result.Item1)
                        {
                            return result;
                        }
                    }

                }
                catch (Exception ex)
                {
                    Log.Error(ex);
                }

            }
            return (false, "");
        }
    }
}
