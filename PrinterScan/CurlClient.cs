using CustomControlLibrary.Library;
using log4net;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterScan.Library;
using PrinterScan.Models;
using PrinterScan.Properties;
using PrinterUtility.Http;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PrinterScan;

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
            log.Error($"PostAsync {url} ex{ex}");
        }

        return default;
    }

    public static async Task<T> UploadImage<T>(string url, string filePath, Dictionary<string, string> param)
    {
        try
        {
            var uploadImage = await UploadImage(filePath);
            Debug.Write(uploadImage.OldPath);
            param.Add("path", uploadImage.Path);
            var apiUrl =
                $"{Properties.Settings.Default.API_URL}/{Properties.Settings.Default.API_Route}/windows/cropEnhance";

            return await FlurlClient.PostAsync<T>(apiUrl, param);

        }
        catch (Exception ex)
        {
            log.Error("UploadAsync", ex);
        }

        return default;
    }

    public static async Task<FilePage> UploadImage(string filePath)
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadImage";
        var deviceId = Settings.Default.DeviceId;
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "device_id", deviceId }
            };
            var result = await CurlClient.UploadAsync<ResultVo<FilePage>>(url, filePath, postData);
            if (result.code == 200)
            {
                var filePage = result.data;
                return filePage;
            }
        }
        catch (Exception ex)
        {
            log.Error("GetDeviceInfo", ex);
        }

        return null;
    }


    public static async Task<T> UploadScanImage<T>(string url, string filePath, Dictionary<string, string> param)
    {
        try
        {
            string key = "image";
            var apiUrl =
                $"{Properties.Settings.Default.API_URL}/{Properties.Settings.Default.API_Route}/{url}?lang=" + LangHelper.GetServiceLang(Properties.Settings.Default.Lang);

            return await FlurlClient.Upload<T>(apiUrl, key, filePath, param);

        }
        catch (Exception ex)
        {
            log.Error("UploadAsync", ex);
        }

        return default;
    }



    /// <summary>
    ///     文件上传 含参数，使用multipart/form-data
    /// </summary>
    /// <param name="url">API地址</param>
    /// <param name="filePath">要上传的文件路径</param>
    /// <param name="param">包含参数的字典</param>
    /// <returns></returns>
    public static async Task<T> UploadQiNiuAsync<T>(string url, string filePath, Dictionary<string, string> param)
    {
        try
        {
            var src = QiniuJob.UploadLocalFile(filePath);
            var mapperConfig = new MapperConfig
            {
                url = url,
                filePath = filePath,
                name = "image",
                formData = param
            };
            var requestDto = new RequestDto();
            requestDto.file_name = src;
            requestDto.mapperConfig = mapperConfig;
            var apiUrl = Settings.Default.API_URL;

            using (var client = new HttpClient())
            {
                //基地址/域名
                //client.BaseAddress = new Uri(BaseUri);
                //设定传输格式为json
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = await client.PostAsync(apiUrl + $"/{Properties.Settings.Default.API_Route}/wx/file/qnyAppUpload", requestDto,
                    new JsonMediaTypeFormatter());
                if (response.IsSuccessStatusCode) return await response.Content.ReadAsAsync<T>();

                var errorJson = await response.Content.ReadAsStringAsync();
                log.Error("PostAsync Error Response: " + url + "：" + errorJson);
                return default;
            }
        }
        catch (Exception ex)
        {
            log.Error("UploadAsync", ex);
        }

        return default;
    }

    /// <summary>
    ///     文件上传 含参数，使用multipart/form-data
    /// </summary>
    /// <param name="url">API地址</param>
    /// <param name="filePath">要上传的文件路径</param>
    /// <param name="param">包含参数的字典</param>
    /// <returns></returns>
    public static async Task<T> UploadAsync<T>(string url, string filePath, Dictionary<string, string> param)
    {
        try
        {
            var apiUrl = Settings.Default.API_URL;
            return await FlurlClient.Upload<T>(apiUrl + url, "image", filePath, param);
            //using (var client = new HttpClient())
            //{
            //    using (var content = new MultipartFormDataContent())
            //    {
            //        var fileName = Path.GetFileName(filePath);
            //        var encodedFileName = Uri.EscapeDataString(fileName);
            //        var fileContent = new ByteArrayContent(File.ReadAllBytes(filePath));
            //        fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            //        {
            //            Name = "image",
            //            FileName = encodedFileName
            //        };
            //        content.Add(fileContent);
            //        foreach (var pair in param)
            //        {
            //            var dataContent = new StringContent(pair.Value);
            //            content.Add(dataContent, pair.Key);
            //        }

            //        var response = await client.PostAsync(apiUrl + url, content);
            //        if (response.IsSuccessStatusCode) return await response.Content.ReadAsAsync<T>();
            //        return default;
            //    }
            //}
        }
        catch (Exception ex)
        {
            log.Error("UploadAsync", ex);
        }

        return default;
    }

    /// <summary>
    ///     文件上传 含参数，使用multipart/form-data
    /// </summary>
    /// <param name="url">API地址</param>
    /// <param name="filePath">要上传的文件路径</param>
    /// <param name="param">包含参数的字典</param>
    /// <returns></returns>
    public static async Task<T> UploadFileAsync<T>(string url, string filePath, Dictionary<string, string> param)
    {
        try
        {
            var apiUrl = Settings.Default.API_URL;
            using (var client = new HttpClient())
            {
                using (var content = new MultipartFormDataContent())
                {
                    var fileName = Path.GetFileName(filePath);
                    var encodedFileName = Uri.EscapeDataString(fileName);
                    var fileContent = new ByteArrayContent(File.ReadAllBytes(filePath));
                    fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                    {
                        Name = "file",
                        FileName = encodedFileName
                    };
                    content.Add(fileContent);

                    foreach (var pair in param)
                    {
                        var dataContent = new StringContent(pair.Value);
                        content.Add(dataContent, pair.Key);
                    }

                    var response = await client.PostAsync(apiUrl + url, content);
                    if (response.IsSuccessStatusCode) return await response.Content.ReadAsAsync<T>();
                    return default;
                }
            }
        }
        catch (Exception ex)
        {
            log.Error("UploadFileAsync", ex);
        }

        return default;
    }

    /// <summary>
    ///     下载文件
    /// </summary>
    /// <param name="filePath">要保存到本地的路径全名 如：C://Download/close.png</param>
    /// <returns></returns>
    public static async Task<bool> DownloadFile(string url, string filePath)
    {
        try
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            await FlurlClient.DownloadFileAsync(url, filePath);
            return File.Exists(filePath);
        }
        catch (Exception ex)
        {
            log.Error($"DownloadFile {url} ex{ex}");
        }

        return false;
    }

    public static async Task<T> FlurlUploadFileAsync<T>(string url, string key, string filePath, Dictionary<string, string> param = null) where T : new()
    {
        return await FlurlClient.Upload<T>(url, key, filePath, param);
    }
}