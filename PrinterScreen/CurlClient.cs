using System;
using System.Threading.Tasks;
using log4net;
using PrinterScreen.Properties;
using PrinterUtility.Http;

namespace PrinterScreen
{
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
                log.Error($"PostAsync{ex},url{url},param{param}");
            }

            return default;
        }
    }
}