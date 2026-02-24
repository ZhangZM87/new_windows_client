using log4net;
using Newtonsoft.Json;
using PrinterUtility.Util;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace PrinterUtility.Http;

public class Aria2DownLoader : IDownLoader
{
    private const string RPC_URL = "http://localhost:6800/jsonrpc"; // RPC 服务的 URL
    private const string RPC_TOKEN = "my_secret"; // 替换为你的 RPC 密钥
    private static readonly HttpClient HttpClient = new();
    private static readonly ILog Log = LogManager.GetLogger(typeof(Aria2DownLoader));
    private static string _aria2CPath = @"aria2c";
    //private const int MAX_TRIES = 3;
    //private const int RETRY_WAIT = 1;
    private const int TIMEOUT = 10;
    private const string LOW_SPEED_LIMIT = "5K";

    private static readonly ConcurrentDictionary<string, string> DownloadingFiles = new ConcurrentDictionary<string, string>();
    //private static readonly ConcurrentDictionary<string, string> DownloadedFiles = new ConcurrentDictionary<string, string>();
    //#if DEBUG
    //        const string aria2CPath = "C:\\Users\\MC\\Desktop\\Git\\new_windows_client\\printer\\bin\\Release\\OutTools\\aria2\\aria2c.exe";
    //#else
    //            const string aria2CPath = @"aria2c";
    //#endif
    static Aria2DownLoader()
    {
        // 启动 aria2c RPC 服务
        StartAria2C();
    }

    public event Action<string> DownFileSpeedEvent;
    public event Action<string> DownloadErrorEvent;
    public event Action<int> DownloadProgressEvent;
    /// <summary>
    ///  fileUrl filePath
    /// </summary>
    public event Action<string, string> DownLoadCompleteEvent;
    public event Action<string> DownloadStarted;

    /// <summary>
    ///     使用 aria2 RPC 下载文件到指定目录  同步
    /// </summary>
    /// <param name="fileUrl">需要下载的文件 URL</param>
    /// <param name="filePath">文件下载的目标目录</param>
    /// <returns>下载任务是否成功</returns>
    public async Task<bool> DownloadFileAsync(string fileUrl, string filePath)
    {
        // 获取文件的目录和文件名
        var downloadDir = Path.GetDirectoryName(filePath);
        var fileName = Path.GetFileName(filePath);
        // 发起下载请求
        var gid = await StartDownload(fileUrl, downloadDir, fileName);
        if (string.IsNullOrEmpty(gid)) return false; // 下载失败

        // 监控下载进度
        var result = await MonitorDownload(gid, fileUrl);
        return result.Item1;
    }


    public static bool Downloading(string fileUrl)
    {
        return DownloadingFiles.ContainsKey(fileUrl);
    }

    /// <summary>
    ///     使用 aria2 RPC 下载文件到指定目录 同步
    /// </summary>
    /// <param name="fileUrl">需要下载的文件 URL</param>
    /// <param name="downloadDir"></param>
    /// <returns>下载任务是否成功</returns>
    public async Task<(bool, string)> DownloadFileByDirAsync(string fileUrl, string downloadDir)
    {
        if (!Downloading(fileUrl))
        {
            // 发起下载请求
            var gid = await StartDownload(fileUrl, downloadDir);
            if (string.IsNullOrEmpty(gid)) return (false, ""); // 下载失败
            DownloadingFiles.TryAdd(fileUrl, gid);
        }

        if (!DownloadingFiles.TryGetValue(fileUrl, out var id)) return (false, "");
        // 监控下载进度
        var result = await MonitorDownload(id, fileUrl);
        DownloadingFiles.TryRemove(fileUrl, out var _);
        return result;

    }

    private async Task<string> StartDownload(string fileUrl, string downloadDir)
    {
        var foo = new
        {
            jsonrpc = "2.0",
            id = "1",
            method = "aria2.addUri",
            @params = new object[]
            {
                $"token:{RPC_TOKEN}",
                new[] { fileUrl }, // 单个文件 URL
                new Dictionary<string, object>
                {
                    { "continue", true },
                    { "check-certificate", false },
                    { "lowest-speed-limit", LOW_SPEED_LIMIT },
                    { "reuse-uri", true },
                    { "dir", downloadDir },
                     { "connect-timeout", 15 },
                    { "check-integrity", true },
                    { "timeout", TIMEOUT }
                }
            }
        };

        var gid = await SendBatchRpcRequest(foo);
        // 监控下载进度
        return gid.Result;

    }

    /// <summary>
    /// 批量下载，下载完成需要通过事件监听  异步
    /// </summary>
    /// <param name="fileUrls"></param>
    /// <param name="downloadDir"></param>
    /// <returns></returns>
    public async Task<bool> BatchDownloadFileAsync(List<string> fileUrls, string downloadDir)
    {
        // 发起下载请求
        var gids = await StartBatchDownload(fileUrls, downloadDir);
        if (gids.Count <= 0)
        {
            return false;
        }

        Dictionary<string, string> directory = new Dictionary<string, string>();

        for (var i = 0; i < gids.Count; i++)
        {
            var gid = gids[i];
            try
            {
                directory.Add(gid, fileUrls[i]);
            }
            catch (Exception ex)
            {
                Log.Error($"Aria2BatchDownloadFileAsync {ex}");
            }
        }
        directory.Select(async x =>
        {
            await MonitorDownload(x.Key, x.Value);
        }).ToList();
        // 监控下载进度
        return true;
    }

    // 检查 aria2c 的 6800 端口是否被使用
    private static bool IsAria2RpcRunning()
    {
        const int aria2RpcPort = 6800;
        if (!IsRpcPortInUse(aria2RpcPort)) return false;
        Log.Info("aria2c RPC 服务端口 6800 已被监听");
        return true;
    }

    private static bool IsRpcPortInUse(int port)
    {
        var ipGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
        var tcpConnections = ipGlobalProperties.GetActiveTcpListeners();

        return tcpConnections.Any(tcp => tcp.Port == port);
    }

    private static void StartAria2C()
    {
        // 检查 aria2c RPC 服务是否已启动
        if (IsAria2RpcRunning())
        {
            Log.Info("aria2c RPC 服务已经在运行中，跳过启动");
            return;
        }

        try
        {
            // 启动 aria2c 进程（仅需运行一次）
            var path = GetAria2Path();
            if (string.IsNullOrEmpty(path)) return;
            _aria2CPath = Path.Combine(path, "aria2c.exe");
            var aria2Log = Path.Combine(path, "aria2c.log");
            var processInfo = new ProcessStartInfo
            {
                FileName = _aria2CPath,
                Arguments =
                    $"--enable-rpc --rpc-listen-port=6800 --rpc-secret=my_secret --log=\"{aria2Log}\" --log-level=warn",
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = new Process();
            process.StartInfo = processInfo;
            process.Start();
        }
        catch (Exception ex)
        {
            Log.Error($" StartAria2C() {ex}");
        }

    }

    private static string GetAria2Path()
    {
        // 获取用户的 Path 环境变量
        var path = Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.User);
        if (path == null) return null; // 未找到 aria2c.exe

        // todo 获取完整路径
        // 分割路径
        var directories = path.Split(';');
        return (from directory in directories
                let aria2ExePath = Path.Combine(directory, "aria2c.exe")
                where System.IO.File.Exists(aria2ExePath)
                select directory).FirstOrDefault();
    }

    private async Task<string> StartDownload(string fileUrl, string downloadDir, string fileName)
    {
        var request = new
        {
            jsonrpc = "2.0",
            id = "1",
            method = "aria2.addUri",
            @params = new object[]
                { $"token:{RPC_TOKEN}", new[] { fileUrl },
                    new Dictionary<string, object>
                    {
                        { "dir", downloadDir },
                         { "lowest-speed-limit", LOW_SPEED_LIMIT },
                          { "connect-timeout", 15 },
                        { "check-certificate", false },
                        { "out", fileName },  // 使用字符串字面量 "out"
                        { "continue", true },  // 使用字符串字面量 "continue"
                        { "check-integrity", true },
                        { "timeout", TIMEOUT }
                    }
                }
        };
        DownloadStarted?.Invoke(fileName);
        var response = await SendBatchRpcRequest(request);
        return response?.Result; // 返回 GID
    }

    private async Task<List<string>> StartBatchDownload(List<string> fileUrls, string downloadDir)
    {
        var requests = fileUrls.Select(x => new
        {
            jsonrpc = "2.0",
            id = "1",
            method = "aria2.addUri",
            @params = new object[]
             {
            $"token:{RPC_TOKEN}",
           new[] { x }, // 单个文件 URL
           new Dictionary<string, object>
            {
                { "dir", downloadDir },
                { "continue", true },
                 { "connect-timeout", 15 },
                { "check-certificate", false },
                { "check-integrity", true },
                { "timeout", TIMEOUT }
            }
             }
        });

        List<string> result = new List<string>();
        var tasks = requests.Select(async x =>
        {
            var rpcResult = await SendBatchRpcRequest(x);
            result.Add(rpcResult.Result);
        }).ToList();
        await Task.WhenAll(tasks);
        return result;

    }

    private async Task<Aria2Result> SendBatchRpcRequest(object request)
    {
        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await HttpClient.PostAsync(RPC_URL, content);
        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<Aria2Result>(responseBody);
    }



    private async Task<(bool, string)> MonitorDownload(string gid, string fileUrl)
    {
        var request = new
        {
            jsonrpc = "2.0",
            id = "2",
            method = "aria2.tellStatus",
            @params = new object[] { $"token:{RPC_TOKEN}", gid }
        };

        while (true)
        {
            var response = await SendRpcStatusRequest(request);
            var status = response?.Result?.Status;

            switch (status)
            {
                case "complete":
                    {
                        Console.WriteLine("下载完成！");
                        // 返回文件的下载路径
                        var filePath = response?.Result?.Files.First()?.Path;
                        DownloadProgressEvent?.Invoke(100); // 下载完成时触发 100% 的进度
                        DownLoadCompleteEvent?.Invoke(fileUrl, filePath);
                        return (true, filePath);
                    }
                case "error":
                    {
                        var errorCode = response?.Result?.ErrorCode;
                        var errorMessage = response?.Result?.ErrorMessage;
                        // 针对常见错误码进行处理
                        if (errorCode != null)
                        {
                            DownloadErrorEvent?.Invoke(errorCode); // 触发错误事件
                        }

                        Log.Error(errorMessage);
                        Debug.WriteLine("下载失败！");
                        return (false, "");
                    }
            }

            // 提取下载速度和已下载的数据量
            var downloadSpeed = response?.Result?.DownloadSpeed ?? 0;
            var completedLength = response?.Result?.CompletedLength ?? "0";
            var totalLength = response?.Result?.TotalLength ?? "0";


            // 检查下载进度
            if (long.TryParse(completedLength.ToString(), out long completedBytes))
                if (long.TryParse(totalLength.ToString(), out long totalBytes) && totalBytes > 0)
                {
                    var progress = (int)(completedBytes * 100 / totalBytes); // 计算百分比
                    DownloadProgressEvent?.Invoke(progress); // 触发进度事件
                }

            // 将下载速度格式化为可读形式（例如，KB/s 或 MB/s）
            string formattedSpeed = FormatsUtil.FormatSpeed(long.Parse(downloadSpeed.ToString()));
            DownFileSpeedEvent?.Invoke(formattedSpeed);
            Debug.WriteLine($"aria2 下载速度: {formattedSpeed}，已下载数据{completedLength} 总数据{totalLength}");
            // 每秒检查一次下载状态
            await Task.Delay(1000);
        }
    }

    private static async Task<Aria2StatusResult> SendRpcStatusRequest(object request)
    {
        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await HttpClient.PostAsync(RPC_URL, content);
        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<Aria2StatusResult>(responseBody);
    }


    public static void StopAria2()
    {
        // 检查是否已有运行中的 aria2c 进程
        var existingProcess = Process.GetProcessesByName("aria2c");
        if (existingProcess.Length <= 0) return;
        foreach (var process in existingProcess)
        {
            process.Kill();
            process.WaitForExit();
        }
    }


    public static string ErrorCodeToMessage(string errorCode)
    {
        return errorCode switch
        {
            "1" => "未知错误：发生了未知错误。",
            "2" => "超时：下载资源超时。",
            "3" => "404 Not Found: 资源未找到。",
            "4" => "资源不可访问：下载被拒绝，可能需要权限。",
            "5" => "下载速度过慢",
            "6" => "网络出现问题。",
            "7" => "部分文件未下载完成。",
            "8" => "远程服务器不支持恢复下载。",
            "9" => "磁盘空间不足",
            "10" => "校验失败：文件的完整性校验失败。",
            "11" => "正在下载相同的文件。",
            "12" => "正在下载相同的种子文件",
            "13" => "文件已经存在。",
            "14" => "重命名文件失败。",
            "15" => "文件读取失败：无法读取下载文件。",
            "16" => "文件写入失败：无法写入下载文件。",
            "17" => "文件I/O错误",
            "18" => "无法创建目录",
            "19" => "URI方案无效：下载地址中的 URI 无效或不支持。",
            "20" => "无法解析Metalink文档",
            "21" => "FTP命令失败。",
            "22" => "HTTP响应头错误。",
            "23" => "重定向次数过多",
            "24" => "HTTP授权失败。",
            "25" => "无法解析.torrent编码文件。",
            "26" => ".torrent”文件损坏或缺少aria2需要的信息。",
            "27" => "磁力URI损坏。",
            "28" => "无法识别的参数",
            "29" => "由于临时超载或维护，远程服务器无法处理请求。",
            "30" => "无法解析JSON-RPC请求。",
            "32" => "文件校验失败。",
            _ => $"未知错误码: {errorCode}"
        };
    }
}