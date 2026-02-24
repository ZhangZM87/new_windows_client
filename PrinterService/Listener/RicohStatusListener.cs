using Autofac;
using HtmlAgilityPack;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Attributes;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterCore.Core;
using PrinterService.Config;
using PrinterService.Models;
using PrinterService.Models.Dto;
using PrinterService.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace PrinterService.Listener
{
    [Components(ServiceLifetime.Singleton)]
    internal class RicohStatusListener : IListener
    {
        private bool isSatrt;
        private static ConcurrentDictionary<string, bool> RicohSpecificPrinter = new();
        private static readonly ILog Log = LogManager.GetLogger(typeof(RicohStatusListener));
        private readonly CloudPrinterService _cloudPrinterService = AutofacConfig.Container.Resolve<CloudPrinterService>();
        private readonly MqttService mqttService = AutofacConfig.Container.Resolve<MqttService>();
        private static HttpClient _httpClient = null;
        private static CookieContainer Cookie = null;
        private static HttpClientHandler handler = new HttpClientHandler
        {
            UseCookies = true,
            CookieContainer = new CookieContainer(),
        };
        static string wimToken = "96960859";
        static string risessionid = "";
        static string wimsesid = "";


        public void StartListener()
        {
            if (isSatrt)
            {
                return;
            }
            isSatrt = true;

            Task.Run(async () =>
            {
#if DEBUG
                var timespan = TimeSpan.FromSeconds(5);
#else
                var timespan = TimeSpan.FromMinutes(5);
#endif
                while (true)
                {
                    // todo 检测数据不同才发送
                    var printers = RicohSpecificPrinter.Where(x => x.Value).Select(x => x.Key).ToList();
                    foreach (var item in printers)
                    {
                        if (DeviceStatusListener.DeviceIps.TryGetValue(item, out var ip))
                        {
                            if (await LoginAsync(ip))
                            {
                                var deviceIds = await _cloudPrinterService.GetDeviceIdByPrinterName(item);

                                var result = await GetPrinterAllStatus(ip);

                                foreach (var deviceId in deviceIds)
                                {
                                    await SetRicohInfo(deviceId, result);
                                }

                            }
                            else
                            {
                                Log.Error($"打印机{item} ip{ip}登录失败");
                            }
                        }
                    }
                    await Task.Delay(timespan);
                }

            });

        }

        public void StopListener()
        {

        }

        private async Task SetRicohInfo(long deviceId, RicohStatus status)
        {
            var url = "/api/windows/setRicohInfo";
            var postData = new { sn = Properties.Settings.Default.DeviceSn, device_id = deviceId, info = status };
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<object>>(url, postData);
                if (result is { code: 200 }) return;
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
            
            //switch (SystemService.Service)
            //{

            //    case PrinterCommon.Enum.SystemServiceEnum.Twain:
            //        try
            //        {
            //            var result = await CurlClient.PostAsync<ResultVo<object>>(url, postData);
            //            if (result is { code: 200 }) return;
            //        }
            //        catch (Exception ex)
            //        {
            //            Log.Error(ex);
            //        }
            //        break;
            //    case PrinterCommon.Enum.SystemServiceEnum.None:
            //    default:
            //        {
            //            var topic = TopicHelper.MapperTopic;
            //            var payload = new DefaultPayload<object>(postData)
            //            {
            //                Sn = Properties.Settings.Default.DeviceSn,
            //                Url = "/api/windows/setRicohInfo",
            //            };
            //            await mqttService.PublishAsync(topic, payload);
            //        }
            //        break;
            //}
            return;
        }


        public async Task JobReset(string ip)
        {
            var result = await _httpClient.GetAsync($"http://{ip}/web/entry/cn/webprinter/jobReset.cgi");
            HtmlDocument document = new HtmlDocument();
            document.LoadHtml(await result.Content.ReadAsStringAsync());

            var wimTokenInput1 = document.DocumentNode.SelectSingleNode("//form[@name='hideform']//input[@name='wimToken']");
            if (wimTokenInput1 != null)
            {
                // 4. 获取 value 属性
                wimToken = wimTokenInput1.GetAttributeValue("value", "");
                Console.WriteLine($"提取的 wimToken: {wimToken}"); // 输出: 1035581674
            }
            else
            {
                Console.WriteLine("未找到 wimToken 输入框1！");
            }
            var postData = new List<KeyValuePair<string, string>>
                                {
                                     new KeyValuePair<string, string>("wimToken", wimToken),
                                    new KeyValuePair<string, string>("operate", "1" ),
                                    new KeyValuePair<string, string>("mode", "1" ),
                                    new KeyValuePair<string, string>("kind", "1" ),
                                };
            try
            {
                await _httpClient.PostAsync($"http://{ip}/web/entry/cn/webprinter/jobReset.cgi", new FormUrlEncodedContent(postData));
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
        }

        public async Task PrinterReset(string ip)
        {
            try
            {
                var result = await _httpClient.GetAsync($"http://{ip}/web/entry/cn/websys/webArch/getMachineReset.cgi");
                HtmlDocument document = new HtmlDocument();
                document.LoadHtml(await result.Content.ReadAsStringAsync());

                var wimTokenInput1 = document.DocumentNode.SelectSingleNode("//form[@name='form1']//input[@name='wimToken']");
                if (wimTokenInput1 != null)
                {
                    // 4. 获取 value 属性
                    wimToken = wimTokenInput1.GetAttributeValue("value", "");
                    Console.WriteLine($"提取的 wimToken: {wimToken}"); // 输出: 1035581674
                }
                else
                {
                    Console.WriteLine("未找到 wimToken 输入框1！");
                }

                // Find the accessConf input field
                var accessConfInput = document.DocumentNode.SelectSingleNode("//input[@name='accessConf']");
                if (accessConfInput != null)
                {
                    string accessConfValue = accessConfInput.GetAttributeValue("value", "");
                    var postData = new List<KeyValuePair<string, string>>
                                {
                                     new KeyValuePair<string, string>("wimToken", wimToken),
                                    new KeyValuePair<string, string>("accessConf", accessConfValue ),
                                };
                    var data = await _httpClient.PostAsync($"http://{ip}/web/entry/cn/websys/webArch/setMachineReset.cgi", new FormUrlEncodedContent(postData));
                }
                else
                {
                    Log.Warn("打印机重启失败 未获取到accessConfValue");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
        }

        /// <summary>
        /// 模拟登录并返回wimToken
        /// </summary>
        public static async Task<bool> LoginAsync(string ip, string username = "admin", string password = "")
        {
            try
            {
                var doc = new HtmlDocument();
                var cookieContainer = handler.CookieContainer;
                var uri = new Uri($"http://{ip}");
                cookieContainer.Add(uri, new Cookie("cookieOnOffChecker", "on"));
                //cookieContainer.Add(uri, new Cookie("risessionid", ""));
                Cookie = cookieContainer;
                HttpClient httpClient = new HttpClient(handler);
                httpClient.Timeout = TimeSpan.FromSeconds(10);

                // 2. 构造登录POST请求
                var postData = new Dictionary<string, string>
                    {
                        {"wimToken", wimToken},
                        {"userid_work", ""},
                        {"userid", Base64Encode(username)},
                        {"password_work", ""},
                        {"password", Base64Encode(password)},
                        {"open", ""}
                    };

                var content = new FormUrlEncodedContent(postData);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/x-www-form-urlencoded");

                // 3. 提交登录请求
                string loginUrl = $"http://{ip}/web/guest/cn/websys/webArch/login.cgi";
                var response = await httpClient.PostAsync(loginUrl, content);

                var cookies = handler.CookieContainer.GetCookies(new Uri(loginUrl));
                var hasWinsesid = false;
                foreach (Cookie item in cookies)
                {
                    Console.WriteLine($"cookie {item.Name} {item.Value}");
                    if (item.Name.Equals("wimsesid"))
                    {
                        Console.WriteLine("wimsesid");
                        wimsesid = item.Value;
                        _httpClient = httpClient;
                        hasWinsesid = true;
                    }
                    if (item.Name.Equals("risessionid"))
                    {

                        risessionid = item.Value;
                        Cookie.Add(uri, new Cookie("risessionid", risessionid));
                    }
                }

                // Process cookies
                if (response.Headers.TryGetValues("Set-Cookie", out var cookieValues))
                {
                    foreach (var cookieHeader in cookieValues)
                    {
                        Console.WriteLine(cookieHeader);
                        //cookieContainer.SetCookies(uri, cookieHeader);
                        var cookieParts = cookieHeader.Split(';');
                        if (cookieParts.Length == 0) continue;

                        var nameValuePart = cookieParts[0].Trim();
                        var equalSignIndex = nameValuePart.IndexOf('=');

                        if (equalSignIndex > 0)
                        {
                            string cookieName = nameValuePart.Substring(0, equalSignIndex);
                            string cookieValue = nameValuePart.Substring(equalSignIndex + 1);

                            Console.WriteLine($"Cookie Name: {cookieName}");
                            Console.WriteLine($"Cookie Value: {cookieValue}");
                            if (cookieName.Equals("risessionid", StringComparison.OrdinalIgnoreCase))
                            {
                                risessionid = cookieValue;
                            }
                            if (cookieName.Equals("wimsesid", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine("wimsesid");
                                wimsesid = cookieValue;
                                loginUrl = $"http://{ip}/web/guest/cn/websys/webArch/mainFrame.cgi";
                                var html = await httpClient.GetAsync(loginUrl);
                                _httpClient = httpClient;
                                return true;
                            }
                        }
                    }
                }
                return hasWinsesid;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"登录异常：{ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// Base64编码（模拟前端加密逻辑）
        /// </summary>
        static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }


        internal static async Task<RicohStatus> GetPrinterAllStatus(string ip)
        {
            var status = new RicohStatus
            {
                SystemStatus = new RicohPrinterStatus(),
                PrinterStatus = new RicohPrinterStatus(),
                CopyingStatus = new RicohPrinterStatus(),
                ScannerStatus = new RicohPrinterStatus(),
                CarbonDust = new List<Carbon_Dust>().ToArray(),
                Papers = new List<Paper>().ToArray()
            };


            var doc = new HtmlDocument();

            try
            {
                var responseMessage = await _httpClient.GetAsync($"http://{ip}/web/entry/cn/websys/webArch/getStatus.cgi");
                doc.LoadHtml(await responseMessage.Content.ReadAsStringAsync());
                // 1. 获取系统状态
                var systemNode = doc.DocumentNode.SelectNodes("//dt[contains(text(),'系统')]/following-sibling::dd")?.FirstOrDefault();
                if (systemNode != null)
                {
                    InitStatus(status.SystemStatus, systemNode);
                    status.SystemStatus.Status = systemNode.InnerText;
                }

                // 2. 获取打印机状态
                var printerNode = doc.DocumentNode.SelectNodes("//dt[contains(text(),'打印机')]/following-sibling::dd")?.FirstOrDefault();
                if (printerNode != null)
                {
                    InitStatus(status.PrinterStatus, printerNode);
                }

                // 3. 获取复印机状态
                var copierNode = doc.DocumentNode.SelectNodes("//dt[contains(text(),'复印机')]/following-sibling::dd")?.FirstOrDefault();
                if (copierNode != null)
                {
                    InitStatus(status.CopyingStatus, copierNode);
                }

                // 4. 获取扫描仪状态
                var scannerNode = doc.DocumentNode.SelectNodes("//dt[contains(text(),'扫描仪')]/following-sibling::dd")?.FirstOrDefault();
                if (scannerNode != null)
                {
                    InitStatus(status.ScannerStatus, scannerNode);
                }

                // 5. 获取碳粉状态
                var tonerNodes = doc.DocumentNode.SelectNodes("//a[@name='linkToner']/following-sibling::ul//li[contains(@class,'listboxli')]");
                if (tonerNodes != null)
                {
                    var carbonDustList = new List<Carbon_Dust>();
                    foreach (var node in tonerNodes)
                    {
                        var tonerName = node.SelectSingleNode(".//dt")?.InnerText.Trim();
                        var tonerImg = node.SelectSingleNode(".//dd//img[contains(@src,'deviceStTnBar')]");
                        var tonerAreaDiv = node.SelectSingleNode(".//dd//div[contains(@class,'tonerArea')]");

                        if (!string.IsNullOrEmpty(tonerName) && tonerImg != null && tonerAreaDiv != null)
                        {
                            // 获取图片实际宽度
                            int imgWidth = tonerImg.GetAttributeValue("width", 0);

                            // 计算百分比 (四舍五入到整数)
                            int percent = (int)Math.Round((double)imgWidth / 162 * 100);

                            carbonDustList.Add(new Carbon_Dust
                            {
                                Color = tonerName,
                                Percent = percent
                            });
                        }
                    }
                    status.CarbonDust = carbonDustList.ToArray();
                }
                // 6. 获取纸盘状态
                var inputTrayNodes = doc.DocumentNode.SelectNodes("//a[@name='linkInTray']/following-sibling::ul//li[contains(@class,'listboxli')]");
                if (inputTrayNodes != null)
                {
                    var paperList = new List<Paper>();
                    foreach (var node in inputTrayNodes)
                    {
                        var trayName = node.SelectSingleNode(".//dt")?.InnerText.Trim();
                        var trayImg = node.SelectSingleNode(".//dd//img[1]"); // 第一个图片
                        var trayImg2 = node.SelectSingleNode(".//dd//img[2]"); // 第一个图片
                        var trayStatusImg = node.SelectSingleNode(".//dd//img[contains(@src,'deviceStP')]"); // 状态图片
                        var trayStatusImg2 = node.SelectSingleNode(".//dd//img[contains(@src,'deviceStD')]");
                        var traySpanText = node.SelectSingleNode(".//dd//span")?.InnerText.Trim();
                        var ddNode = node.SelectSingleNode(".//dd[@class='listboxddm']");
                        string size = string.Empty;
                        if (ddNode != null)
                        {
                            // 获取第一个非空文本节点
                            var textNode = ddNode.ChildNodes.FirstOrDefault(n =>
                                n.NodeType == HtmlNodeType.Text && !string.IsNullOrWhiteSpace(n.InnerText));

                            if (textNode != null)
                            {
                                size = textNode.InnerText.Trim();
                            }
                        }
                        if (!string.IsNullOrEmpty(trayName) && trayImg != null)
                        {
                            var paper = new Paper
                            {
                                Name = trayName,
                                Icon = trayStatusImg?.GetAttributeValue("src", "").Split('/').Last() ?? "",
                                Icon2 = trayStatusImg2?.GetAttributeValue("src", "").Split('/').Last() ?? "",
                                Status = trayStatusImg?.GetAttributeValue("alt", "未知") ?? "未知",
                                Text = traySpanText ?? "",
                                Size = size,
                                PaperFeed = trayImg2?.GetAttributeValue("alt", "") // 进纸方向从图片alt获取
                            };

                            // 如果进纸方向为空，尝试从title获取
                            if (string.IsNullOrEmpty(paper.PaperFeed))
                            {
                                paper.PaperFeed = trayImg.GetAttributeValue("title", "");
                            }

                            paperList.Add(paper);
                        }
                    }
                    status.Papers = paperList.ToArray();
                }
            }
            catch (Exception ex)
            {
                // 将错误添加到所有状态中
                var errorMessage = $"获取状态失败: {ex.Message}";
                status.SystemStatus.Error = new[] { errorMessage };
                Console.WriteLine(ex);
                //status.PrinterStatus.Error = new[] { errorMessage };
                //status.CopyingStatus.Error = new[] { errorMessage };
                //status.ScannerStatus.Error = new[] { errorMessage };
            }

            return status;
        }
        private static string ExtractPaperSize(string text)
        {
            if (string.IsNullOrEmpty(text)) return "未知";

            // 使用正则表达式精确匹配纸张规格
            var match = System.Text.RegularExpressions.Regex.Match(text, @"\b(A\d+|Letter|8\s*1/2\s*x\s*11)\b");
            return match.Success ? match.Value : "未知";
        }

        private static void InitStatus(RicohPrinterStatus status, HtmlNode printerNode)
        {
            // 直接获取状态文本（例如："正在预热..."）
            status.Status = printerNode.SelectSingleNode(".//div[contains(@class,'float-l wdh30pe')]")?
                .InnerText?
                .Trim()?
                .Replace("\n", " ")  // 处理换行
                .Replace("\r", "")
                .Replace("\t", "")
                .Replace("  ", " "); // 合并多余空格

            // 获取图标文件名
            var printerImg = printerNode.SelectSingleNode(".//img");
            if (printerImg != null)
            {
                status.Icon = printerImg.GetAttributeValue("src", "").Split('/').Last();
            }

            // 获取错误/附加信息
            var printerInfoItems = printerNode.SelectNodes(".//div[contains(@class,'mgn-L36pe')]//li")?
                .Select(li => li.InnerText.Trim())
                .Where(text => !string.IsNullOrEmpty(text))
                .ToArray();
            status.Error = printerInfoItems ?? Array.Empty<string>();
        }

        public bool TryGetValue(string printerName, out bool value)
        {
            return RicohSpecificPrinter.TryGetValue(printerName, out value);
        }

        public bool TryAdd(string printerName, bool value)
        {
            return RicohSpecificPrinter.TryAdd(printerName, value);
        }


        internal void GetPrinterStatus(CloudPrinter printer, string ip)
        {
            var web = new HtmlWeb();
            web.Timeout = 4000;
            try
            {
                var doc = web.Load($"http://{ip}/web/guest/cn/websys/webArch/topPage.cgi");

                // 设备名称（已验证可获取）
                var deviceName = doc.DocumentNode.SelectSingleNode("//dt[contains(., '设备名称')]/following-sibling::dd")
                    ?.InnerText.Trim();
                Console.WriteLine($"设备名称: {deviceName ?? "未获取到"}");

                // 碳粉状态（修正后的XPath）
                var tonerStatus = doc.DocumentNode.SelectSingleNode("//dt[contains(., '碳粉')]/following-sibling::dd")
                    ?.InnerText.Trim();
                Console.WriteLine($"碳粉状态: {tonerStatus ?? "未获取到"}");

                // 输入纸盘状态
                var inputTrayStatus = doc.DocumentNode.SelectSingleNode("//dt[contains(., '输入纸盘')]/following-sibling::dd")
                    ?.InnerText.Trim();
                Console.WriteLine($"输入纸盘: {inputTrayStatus ?? "未获取到"}");

                // 系统状态
                var systemStatus = doc.DocumentNode.SelectSingleNode("//dt[contains(., '系统')]/following-sibling::dd")
                    ?.InnerText.Trim();
                Console.WriteLine($"系统状态: {systemStatus ?? "未获取到"}");

                web.Load($"http://{ip}/web/guest/cn/websys/jobList/jobListGetList.cgi");

                switch (systemStatus)
                {
                    case "错误":
                        printer.PrinterStatus = 1;
                        break;
                    case "盖开启":
                        printer.IsCoverOpen = 1;
                        break;
                    case "卡纸":
                    case "纸张卡住":
                        printer.IsPaperJammed = 1;
                        break;
                    case "碳粉盒为空":
                    case "墨粉较少":
                        printer.IsTonerLow = 1;
                        break;
                    case "没有纸":
                        printer.IsOutOfPaper = 1;
                        break;

                    default:
                        break;
                }

                switch (tonerStatus)
                {
                    case "碳粉盒为空":
                    case "墨粉较少":
                        printer.IsTonerLow = 1;
                        break;
                    default:
                        break;
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }

        }

        internal async void Execute(object message)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<PrintManagerDto>(message.ToString());

                if (data is not null)
                {
                    string printerName = await _cloudPrinterService.GetPrinterNameByDeviceIdAsync(data.DeviceId);
                    if (string.IsNullOrEmpty(printerName))
                    {
                        Log.Warn($"未查询到打印机{data.DeviceId}名称");
                        return;
                    }
                    if (DeviceStatusListener.DeviceIps.TryGetValue(printerName, out var ip))
                    {
                        if (await LoginAsync(ip))
                        {
                            //var deviceIds = await _cloudPrinterService.GetDeviceIdByPrinterName(printerName);

                            //var result = await GetPrinterAllStatus(ip);

                            //foreach (var deviceId in deviceIds)
                            //{
                            //    await SetRicohInfo(deviceId, result);
                            //}
                        }
                        else
                        {
                            Log.Error($"打印机{printerName} ip{ip}登录失败");
                            return;
                        }
                    }
                    else
                    {
                        Log.Error($"未查询到打印机{printerName}ip");
                        return;
                    }

                    switch (data.Command)
                    {
                        case "restart_task":
                            {
                                await JobReset(ip);
                            }
                            break;
                        case "restart_printer":
                            {
                                await JobReset(ip);
                                await PrinterReset(ip);
                                break;
                            }
                        case "refresh_printer":
                            {
                                var status = await GetPrinterAllStatus(ip);
                                await SetRicohInfo(data.DeviceId, status);
                                break;
                            }
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex) { Log.Error(ex); }

        }
    }
}
