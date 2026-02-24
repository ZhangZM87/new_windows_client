using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Handlers;
using System.Threading.Tasks;
using log4net;
using PrinterSmart.Properties;
using PrinterUtility.Http;

namespace PrinterSmart;

internal class CurlClient
{
    private static readonly ILog log = LogManager.GetLogger(typeof(CurlClient));

    /// <summary>
    ///     POST请求--异步方法
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="url"></param>
    /// <param name="param">参数</param>
    /// <returns></returns>
    public static async Task<T> PostAsync<T>(string url, object param)
    {
        try
        {
            var apiUrl = Settings.Default.API_URL;
            var postUrl = apiUrl + url;
            return await FlurlClient.PostAsync<T>(postUrl, param);
        }
        catch (Exception ex)
        {
            log.Error($"PostAsync Error Response: url{url} ex{ex}");
        }

        return default;
    }



    /// <summary>
    ///     下载网络文件 带进度条 显示当前进度
    /// </summary>
    /// <param name="url"></param>
    /// <param name="filePath">下载完成后的文件名</param>
    /// <param name="httpReceiveProgress"></param>
    /// <returns></returns>
    public static async Task<bool> DownloadFile(string url, string filePath,
        EventHandler<HttpProgressEventArgs> httpReceiveProgress)
    {
        try
        {
            if (File.Exists(filePath)) return false;
            var progressMessageHandler = new ProgressMessageHandler(new HttpClientHandler());
            progressMessageHandler.HttpReceiveProgress += httpReceiveProgress;
            using var client = new HttpClient(progressMessageHandler);
            client.Timeout = TimeSpan.FromMinutes(5);
            using (var filestream = new FileStream(filePath, FileMode.Create))
            {
                var netstream = await client.GetStreamAsync(url);
                await netstream.CopyToAsync(filestream); //写入文件
            }

            // 下载完成后验证文件完整性
            var remoteFileSize = await GetRemoteFileSizeAsync(client, url);
            var localFileSize = new FileInfo(filePath).Length;
            if (localFileSize == remoteFileSize) return true;

            File.Delete(filePath);
            return false;
        }
        catch (Exception ex)
        {
            log.Error("DownloadFile", ex);
        }

        return false;
    }

    private static async Task<long> GetRemoteFileSizeAsync(HttpClient client, string url)
    {
        using var request = new HttpRequestMessage(HttpMethod.Head, url);
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        if (response.Content.Headers.ContentLength.HasValue) return response.Content.Headers.ContentLength.Value;

        return (long)0f;
    }
}