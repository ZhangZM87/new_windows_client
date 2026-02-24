using Flurl;
using Flurl.Http;
using log4net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace PrinterUtility.Http
{
    public class FlurlExampleClient
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(FlurlExampleClient));

        private string _baseUrl;
        public Flurl.Http.FlurlClient _client;
        // 不要删除，初始化配置
        public FlurlExampleClient(string baseUrl)
        {
            // 设置全局 TLS 版本
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
            if (string.IsNullOrEmpty(baseUrl))
            {
                Log.Error("FlurlConfiguration 配置url 为空");
                return;
            }
            ConfigureClient(baseUrl);
        }


        private void ConfigureClient(string baseUrl)
        {
            if (string.IsNullOrEmpty(baseUrl))
            {
                return;
            }
            _baseUrl = baseUrl;
            _client = new Flurl.Http.FlurlClient(baseUrl)
                .WithAutoRedirect(true)
                //.WithTimeout(TimeSpan.FromSeconds(30))
                .WithHeader("Connection", "close")
                .WithHeader("Content-Type", "application/json");
        }

        /// <summary>
        ///     GET请求无参数--异步方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public async Task<T> GetAsync<T>(string url)
        {
            try
            {
                var result = await _client.WithHeader(
                        "Authorization",
                        "Bearer eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJqdGkiOiJkZWZhdWx0XzY2YTk4ZWIyNDJjMWU4LjYyMjM0NzEwIiwiaWF0IjoxNzIyMzg4MTQ2LjI3MzQ1MSwibmJmIjoxNzIyMzg4MTQ2LjI3MzQ1MSwiZXhwIjoxNzIyMzk1MzQ2LjI3MzQ1MSwiaWQiOjkwNywidXNlcm5hbWUiOiJvZ3pMRDVyQVhORkF0VU5xOG5zbklKLVladk8wIiwicGFzc3dvcmQiOiIkMnkkMTAkaHo2dDJJT2VIQ0RWZVJ0NU9XV1NRLnFaQk9ZaW1WTUlqNFdQeDJnbDlFMGsvNXdudTFVa3UiLCJ1c2VyX3R5cGUiOiIyMDAiLCJuaWNrbmFtZSI6bnVsbCwicGhvbmUiOm51bGwsImVtYWlsIjpudWxsLCJ1bmlvbmlkIjoib2d6TEQ1ckFYTkZBdFVOcThuc25JSi1ZWnZPMCIsImF2YXRhciI6bnVsbCwic2lnbmVkIjpudWxsLCJkYXNoYm9hcmQiOm51bGwsInN0YXR1cyI6MSwibG9naW5faXAiOiIxMTQuMjE4LjEzNi4xMjUiLCJsb2dpbl90aW1lIjoiMjAyNC0wNy0zMSAwOTowOTowNCIsImJhY2tlbmRfc2V0dGluZyI6bnVsbCwiY3JlYXRlZF9ieSI6OTA3LCJ1cGRhdGVkX2J5Ijo5MDcsImNyZWF0ZWRfYXQiOiIyMDI0LTA3LTA4IDE1OjM2OjM5IiwidXBkYXRlZF9hdCI6IjIwMjQtMDctMzEgMDk6MDk6MDQiLCJyZW1hcmsiOm51bGwsImFwcF9pZCI6IjQ5ODEzODY2ODYzMjE2NjQwMCIsImFjY2Vzc190b2tlbiI6IiIsInJvbGVMaXN0IjpbXSwicG9zdExpc3QiOltdLCJkZXB0TGlzdCI6W10sInJvbGUiOiJhZ2VuY3kiLCJzaG9wIjoiNjcwMzI4MDEzMzE5NzA0NTc2IiwiYWdlbmN5IjoiNjcwMzI2NjIzOTE4NzU1ODQwIiwidXNlcl9zaG9wIjpudWxsLCJ1c2VyX2FnZW5jeSI6bnVsbCwiZGV2aWNlX2lkcyI6bnVsbCwiand0X3NjZW5lIjoiZGVmYXVsdCJ9.fHlgMLlXSJCekcbxj5a5snEgbAAbC5o0kwCBfb0lGS4"
                    ).Request(url)
                    .GetStringAsync();
                return JsonConvert.DeserializeObject<T>(result);
            }
            catch (SocketException exception)
            {
                Log.Error($"GetAsync SocketException  GET请求无参数--异步方法 Error Response: url{url} message {exception}");
                ConfigureClient(_baseUrl);
            }
            catch (WebException web)
            {
                Log.Error($"GetAsync WebException  GET请求无参数--异步方法 Error Response: url{url} message {web}");
                ConfigureClient(_baseUrl);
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
        public async Task<T> GetAsync<T>(string url, Dictionary<string, string> param)
        {
            try
            {
                //var strUri = new StringBuilder();

                ////方法
                //strUri.AppendFormat("{0}?", url);
                ////参数
                //if (param.Count > 0)
                //{
                //    foreach (var pair in param) strUri.AppendFormat("{0}={1}&&", pair.Key, pair.Value);
                //    strUri.Remove(strUri.Length - 2, 2); //去掉'&&'
                //}
                //else
                //{
                //    strUri.Remove(strUri.Length - 1, 1); //去掉'？'
                //}
                var queryParams = url.SetQueryParams(param);

                var response = await _client.Request(queryParams).GetStringAsync();
                return JsonConvert.DeserializeObject<T>(response);
            }
            catch (SocketException exception)
            {
                Log.Error($"GetAsync Error Response: url{url} message {exception}");
                ConfigureClient(_baseUrl);
            }
            catch (WebException web)
            {
                Log.Error($"GetAsync WebException Error Response: url{url} message {web}");
                ConfigureClient(_baseUrl);
            }

            return default;
        }

        /// <summary>
        ///     POST请求--异步方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <param name="param">参数</param>
        /// <returns></returns>
        public  async Task<T> PostAsync<T>(string url, object param)
        {
            try
            {
                var sendData = JsonConvert.SerializeObject(param);
                var result = await _client.Request(url).SendStringAsync(HttpMethod.Post, sendData);

                if (result.StatusCode == 200)
                {
                    var data = await result.GetStringAsync();
                    return JsonConvert.DeserializeObject<T>(data);
                }

                Log.Error($"PostAsync Error Response: url{url} result.StatusCode {result.StatusCode}");

            }
            catch (SocketException exception)
            {
                Log.Error($"PostAsync SocketException Response: url{url} message {exception}");
                ConfigureClient(_baseUrl);
            }
            catch (WebException web)
            {
                Log.Error($"PostAsync WebException Error Response: url{url} message {web}");
                ConfigureClient(_baseUrl);
            }

            return default;
        }

        public async Task<T> Upload<T>(string url, string key, string filePath, Dictionary<string, string> param = null)
        {
            try
            {
                var fileName = Path.GetFileName(filePath);
                var encodedFileName = Uri.EscapeDataString(fileName);
                // 构造请求
                var result = await url
                    .PostMultipartAsync(mp =>
                    {
                        mp.AddFile(key, filePath, fileName: encodedFileName);
                        if (param != null)
                        {
                            mp.AddStringParts(param);
                        }
                    });

                if (result.StatusCode == 200)
                {
                    var data = await result.GetStringAsync();
                    return JsonConvert.DeserializeObject<T>(data);
                }
            }
            catch (SocketException exception)
            {
                Log.Error($"PostAsync SocketException Response: url{url} message {exception}");
                ConfigureClient(_baseUrl);
            }
            catch (WebException web)
            {
                Log.Error($"PostAsync WebException Error Response: url{url} message {web}");
                ConfigureClient(_baseUrl);
            }
            catch (Exception ex)
            {
                Log.Error($"PostAsync WebException Error Response: url{url} ex");
            }

            return default;
        }


        public async Task<T> UploadWithProgress<T>(
            string url,
            string key,
            string filePath,
            Dictionary<string, string> param = null,
            IProgress<double> progress = null)
        {
            try
            {
                var fileInfo = new FileInfo(filePath);
                if (!fileInfo.Exists)
                    throw new FileNotFoundException("上传文件不存在", filePath);

                var fileStream = fileInfo.OpenRead();
                var streamContent = new StreamContentWithProgress(fileStream, fileInfo.Length, progress);
                streamContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = $"{key}",
                    FileName = $"{fileInfo.Name}"
                };
                streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                var multi = new MultipartFormDataContent
            {
                { streamContent, key, fileInfo.Name }
            };

                if (param != null)
                {
                    foreach (var kv in param)
                        multi.Add(new StringContent(kv.Value), kv.Key);
                }

                var response = await url
                    .PostAsync(multi);

                if (response.StatusCode == 200)
                {
                    var json = await response.GetStringAsync();
                    return JsonConvert.DeserializeObject<T>(json);
                }
            }
            catch (Exception ex)
            {
                Log.Error("UploadWithProgress Exception", ex);
            }

            return default;
        }



        /// <summary>
        ///     下载文件
        /// </summary>
        /// <param name="url"></param>
        /// <param name="filePath">要保存到本地的路径全名 如：C://Download/close.png</param>
        /// <returns></returns>
        public async Task<bool> DownloadFileAsync(string url, string filePath)
        {
            try
            {
                //// 匹配URL中的IP地址
                //// ip 替换成域名
                //Regex regex = new Regex(@"(\b(?:\d{1,3}\.){3}\d{1,3}\b)");
                //Match match = regex.Match(url);

                //    }
                //}
                //else
                //{
                //    Log.Warn("No IP address found in the provided URL.");
                //}
                //if (match.Success)
                //{
                //    string ipAddress = match.Value;
                //    var baseUrl = BaseUrl.Replace("http://", "");
                //    // 解析IP地址为域名
                //    string domainName = baseUrl;
                //    if (!string.IsNullOrEmpty(domainName))
                //    {
                //        // 替换URL中的IP地址为域名
                //        url = url.Replace(ipAddress, domainName);
                //    }
                //    else
                //    {
                //        Log.Warn($"No domain name found for IP address {ipAddress}. The IP address may not have a DNS reverse lookup record.");

                //    }
                //}
                //else
                //{
                //    Log.Warn("No IP address found in the provided URL.");
                //}


                var path = Path.GetDirectoryName(filePath);
                var fileName = Path.GetFileName(filePath);
                await _client.Request(url)
                    .WithTimeout(TimeSpan.FromMinutes(5))
                    .WithHeader("Connection", "close")
                    .DownloadFileAsync(path, fileName);
            }
            catch (SocketException exception)
            {
                Log.Error($"DownloadFileAsync SocketException Response: url{url} message {exception}");
                ConfigureClient(_baseUrl);
            }
            catch (WebException web)
            {
                Log.Error($"DownloadFileAsync WebException Error Response: url{url} message {web}");
                ConfigureClient(_baseUrl);
            }
            catch (Exception ex)
            {
                Log.Info($"DownloadFile url{url} ex {ex}");
            }

            return false;
        }

        public async Task<bool> ExistAsync(string fileUrl, string filePath)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            var localHash = ComputeFileHash(filePath);
            if (string.IsNullOrEmpty(localHash))
            {
                return false;
            }

            var remoteHash = await ComputeRemoteFileHashAsync(fileUrl);
            return !string.IsNullOrEmpty(remoteHash) && localHash.Equals(remoteHash);
        }

        // 计算远程文件的 SHA-256 哈希
        public async Task<string> ComputeRemoteFileHashAsync(string url)
        {
            return await ComputeHashAsync(async () =>
            {
                var stream = await _client.Request(url).GetStreamAsync();
                return stream;
            }, $"计算网络文件 {url} Hash 失败");
        }

        // 计算本地文件的 SHA-256 哈希
        public  string ComputeFileHash(string filePath)
        {
            return ComputeHash(() =>
            {
                var stream = File.OpenRead(filePath);
                return stream;
            }, $"计算本地文件 {filePath} Hash 失败");
        }

        // 统一的哈希计算方法（异步）
        private async Task<string> ComputeHashAsync(Func<Task<Stream>> streamProvider, string errorMessage)
        {
            try
            {
                using var stream = await streamProvider();
                return ComputeHash(stream);
            }
            catch (Exception ex)
            {
                Log.Error($"{errorMessage}: {ex}");
                return string.Empty;
            }
        }

        // 统一的哈希计算方法（同步）
        private  string ComputeHash(Func<Stream> streamProvider, string errorMessage)
        {
            try
            {
                using var stream = streamProvider();
                return ComputeHash(stream);
            }
            catch (Exception ex)
            {
                Log.Error($"{errorMessage}: {ex}");
                return string.Empty;
            }
        }

        // 实际执行 SHA-256 计算的方法
        private static string ComputeHash(Stream stream)
        {
            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(stream);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }
}
