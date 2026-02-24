using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using TRTCCSharpDemo.Common;

namespace PrinterMonitor.Common
{
    internal class HttpHelper
    {
        private static readonly System.Net.Http.HttpClient _httpClient = new System.Net.Http.HttpClient();

        /// <summary>
        /// 发送 GET 请求并返回反序列化的对象
        /// </summary>
        /// <typeparam name="T">返回类型</typeparam>
        /// <param name="url">请求地址</param>
        /// <returns></returns>
        public static async Task<T> GetAsync<T>(string url)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode(); // 确保响应成功（2xx）

                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(json); // 反序列化为泛型类型
            }
            catch (HttpRequestException ex)
            {
                Log.E(ex.Message);
            }
            catch (JsonException ex)
            {
                Log.E(ex.Message);
            }
            return default(T);
        }
    }
}
