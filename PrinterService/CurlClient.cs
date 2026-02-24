using Flurl.Http;
using log4net;
using Newtonsoft.Json;
using PrinterService.Listener;
using PrinterService.Properties;
using System;
using System.Threading.Tasks;
using Uh = PrinterUtility.Http;

namespace PrinterService;

internal class CurlClient
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(CurlClient));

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
            return await Uh.FlurlClient.PostAsync<T>(postUrl, param);
        }
        catch (FlurlHttpTimeoutException)
        {
            AppErrorListener.Error();
            Log.Error($"url={Settings.Default.API_URL + url} === param ={JsonConvert.SerializeObject(param)} 请求超时。。。");
        }
        catch (Exception ex)
        {
            Log.Error($"url={Settings.Default.API_URL + url} === param ={JsonConvert.SerializeObject(param)}");
            Log.Error("PostAsync", ex);
        }

        return default;
    }


    /// <summary>
    ///     下载文件
    /// </summary>
    /// <param name="url"></param>
    /// <param name="filePath">要保存到本地的路径全名 如：C://Download/close.png</param>
    /// <returns></returns>
    public static async Task<bool> DownloadFile(string url, string filePath)
    {
        await Uh.FlurlClient.DownloadFileAsync(url, filePath);

        return true;
    }
}