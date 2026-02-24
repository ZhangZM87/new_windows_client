using log4net;
using PrinterUtility.Http;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace PrinterUtility.Util;

public class FileDownloader() : IDownLoader
{
    private static readonly HttpClient httpClient = new HttpClient();
    private static readonly ILog Log = LogManager.GetLogger(typeof(FileDownloader));
    private const int ChunkSize = 1024 * 1024; // 每个分片1MB

    private int _chunksCount;

    /// <summary>
    ///     文件下载大小
    /// </summary>
    private long _downloadedSize;

    private DateTime _downLoadTime = DateTime.Now;

    private int _percent;

    /// <summary>
    ///     需要声明一个变量来保存上一次检查时的下载量
    /// </summary>
    private long _previousDownloadedSize;

    /// <summary>
    ///     文件总大小
    /// </summary>
    private long _totalFileSize;

    /// <summary>
    ///     文件下载完成事件
    /// </summary>
    public event Action<string, string> DownLoadCompleteEvent;


    public event Action<string> DownloadErrorEvent;

    /// <summary>
    ///     进度汇报事件
    /// </summary>
    public event Action<int> DownloadProgressEvent;

    /// <summary>
    ///     下载速度汇报事件
    /// </summary>
    public event Action<string> DownFileSpeedEvent;
    public event Action<string> DownloadStarted;

    public async Task<bool> DownloadFileAsync(string url, string filePath)
    {
        try
        {
            var hasError = false;
            _totalFileSize = await GetFileSize(url);
            _chunksCount = (int)Math.Ceiling((double)_totalFileSize / ChunkSize);
            DownloadStarted?.Invoke(filePath);

            var downloadTasks = new List<Task>(_chunksCount);


            for (var i = 0; i < _chunksCount; i++)
            {
                var index = i;
                downloadTasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        await DownloadChunk(url, filePath, index);
                    }
                    catch (Exception ex)
                    {
                        hasError = true;
                        Log.Error($"分块下载异常 {ex}");
                        DownloadErrorEvent?.Invoke($"下载过程中发生异常: {ex.Message}");
                    }
                }));
            }

            downloadTasks.Add(CalculateDownloadTime());
            await Task.WhenAll(downloadTasks);
            if (hasError)
            {
                return false;
            }
            DownLoadCompleteEvent?.Invoke(url, filePath);
            return true;
        }
        catch (Exception ex)
        {
            Log.Error($"DownloadFileAsync {ex}");
            DownloadErrorEvent?.Invoke($"下载过程中发生异常: {ex.Message}");
            return false;
        }
    }

    private async Task CalculateDownloadTime()
    {
        while (_downloadedSize < _totalFileSize)
        {
            await Task.Delay(1000);
            // 每隔一秒钟检查一次下载速度
            if (!((DateTime.Now - _downLoadTime).TotalSeconds >= 1))
                continue;
            var elapsedSeconds = (DateTime.Now - _downLoadTime).TotalSeconds;
            double downloadedData = _downloadedSize - _previousDownloadedSize;
            _previousDownloadedSize = _downloadedSize;

            var speedKBps = downloadedData / elapsedSeconds / 1024; // KB/s
            var unit = "KB/s";
            var speed = speedKBps;

            if (speedKBps > 1024)
            {
                speed = speedKBps / 1024; // MB/s
                unit = "MB/s";
            }

            // 触发事件，报告下载速度
            DownFileSpeedEvent?.Invoke($"{speed:F2} {unit}");

            // 更新下载时间
            _downLoadTime = DateTime.Now;
        }
    }

    private async Task<long> GetFileSize(string url)
    {
        var response = await httpClient.SendAsync(
            new HttpRequestMessage(HttpMethod.Head, url)
        );
        if (!response.IsSuccessStatusCode) throw new Exception($"Failed to get file size from URL: {url}");

        if (
            !response.Content.Headers.TryGetValues(
                "Content-Length",
                out var contentLengthValues
            )
        )
            throw new Exception("Content-Length header not found in the response.");

        return long.Parse(contentLengthValues.First());
    }

    private async Task DownloadChunk(string url, string filePath, int chunkIndex)
    {
        long startByte = chunkIndex * ChunkSize;
        var endByte = Math.Min(startByte + ChunkSize - 1, _totalFileSize - 1);

        using var fileStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Write);
        fileStream.Seek(startByte, SeekOrigin.Begin);
        var request = new HttpRequestMessage(HttpMethod.Get, url)
        {
            Headers = { { "Range", $"bytes={startByte}-{endByte}" } }
        };

        using var response = await httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Failed to download chunk {chunkIndex} from URL: {url}");
        // 64KB buffer
        var buffer = new byte[4096];
        using var stream = await response.Content.ReadAsStreamAsync();
        int bytesRead;

        while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            await fileStream.WriteAsync(buffer, 0, bytesRead);
            Interlocked.Add(ref _downloadedSize, bytesRead);
            ReportProgress();
        }
    }

    private void ReportProgress()
    {
        var current = Math.Floor((double)_downloadedSize / _totalFileSize * 100);
        if (!(_percent < current))
            return;
        //进度 1---100
        _percent = (int)current;
        Debug.WriteLine($"FileDownloader 下载进度{_percent}");
        DownloadProgressEvent?.Invoke(_percent);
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

    public async Task<bool> BatchDownloadFileAsync(List<string> fileUrls, string downloadDir)
    {
        foreach (var url in fileUrls)
        {
            DownloadFileByDirAsync(url, downloadDir);
        }
        return true;
    }
}