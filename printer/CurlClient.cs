using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using Printer.Library;
using Printer.Properties;
using PrinterUtility.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using File = System.IO.File;

namespace Printer;

internal class CurlClient
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(CurlClient));

    public static Action<double> ProgressBarSetter;

    /// <summary>
    ///     GET请求无参数--异步方法
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static async Task<T> GetAsync<T>(string url)
    {
        try
        {
            var apiUrl = Settings.Default.API_URL;
            var getUrl = apiUrl + url;
            return await FlurlClient.GetAsync<T>(getUrl);
        }
        catch (Exception ex)
        {
            Log.Error("GetAsync", ex);
        }

        return default;
    }

    /// <summary>
    ///     GET请求--异步方法
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="url"></param>
    /// <param name="param">参数</param>
    /// <returns></returns>
    public static async Task<T> GetAsync<T>(string url, Dictionary<string, string> param)
    {
        try
        {
            var apiUrl = Settings.Default.API_URL;
            var getUrl = apiUrl + url;
            return await FlurlClient.GetAsync<T>(getUrl, param);
        }
        catch (Exception ex)
        {
            Log.Error("GetAsync", ex);
        }

        return default;
    }

    /// <summary>
    ///     POST请求--异步方法
    /// </summary>
    /// <typeparam name="T"></typeparam>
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
            Log.Error($"PostAsync:{url} param:{JsonConvert.SerializeObject(param)}");
            Log.Error("PostAsync", ex);
        }

        return default;
    }

}