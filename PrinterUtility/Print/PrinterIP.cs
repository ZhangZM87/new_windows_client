using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Printing;
using System.Threading.Tasks;
using log4net;
using Microsoft.Win32;
using NAudio.CoreAudioApi;
using PrinterUtility.Http;
using PrinterUtility.Util;
using Zeroconf;

namespace PrinterUtility.Print;

public class PrinterIp
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterIp));

    // 获取指定打印机名称的IP地址
    public static string GetIpAddressByPrintName(string printName)
    {
        try
        {
            // 获取设备IP列表
            var deviceIPs = GetDeviceIpList().Result;
            // 查找包含实际打印机名称的设备
            var matchingDevice = deviceIPs.Keys.FirstOrDefault(deviceName =>
                string.Equals(deviceName, printName, StringComparison.CurrentCultureIgnoreCase));
            //if (matchingDevice == null)
            //{
            //    matchingDevice = deviceIPs.Keys.FirstOrDefault(deviceName => printName.Contains(deviceName));
            //}
            if (matchingDevice != null && deviceIPs.TryGetValue(matchingDevice, out var ipAddresses))
                return ipAddresses.FirstOrDefault();

            throw new Exception($"没有找到设备的IP地址 printName={printName}");
        }
        catch (Exception ex)
        {
            log.Error(ex);
            return null;
        }
    }


    /// <summary>
    ///  获取指定打印机名称的IP地址(耗时较长，平均6秒钟)
    /// </summary>
    /// <param name="printNames"></param>
    /// <returns></returns>
    public static async Task<Dictionary<string, string>> GetIpAddressByPrintName(Dictionary<string, string> printNames)
    {
        try
        {
            // 获取设备IP列表
            var deviceIPs = await GetDevicesIp();
            foreach (var item in deviceIPs)
            {
                Console.WriteLine($"printerName {item.Key} Ip {item.Value}");
            }

            return printNames.Select(x =>
              {
                  var matchingDevice = deviceIPs.Keys.FirstOrDefault(deviceName =>
                      string.Equals(deviceName, x.Value, StringComparison.CurrentCultureIgnoreCase));
                  if (matchingDevice != null && deviceIPs.TryGetValue(matchingDevice, out var ipAddresses))
                      return new { PrintName = x.Key, Ip = ipAddresses };
                  return null;
              }).Where(x => x is not null).ToDictionary(x => x.PrintName, x => x.Ip);

        }
        catch (Exception ex)
        {
            log.Error(ex);
            return null;
        }
    }

    // 获取网络中的设备IP列表
    public static async Task<Dictionary<string, List<string>>> GetDeviceIpList()
    {
        string[] serviceTypes = ["_ipp._tcp.local.", "_printer._tcp.local.", "_http._tcp.local."];
        var dict = new Dictionary<string, List<string>>();

        try
        {
            foreach (var serviceType in serviceTypes)
            {
                log.Info($"正在解析服务类型: {serviceType}");

                var responses = await ZeroconfResolver.ResolveAsync(serviceType);
                foreach (var response in responses)
                {
                    log.Info($"服务名称: {response.DisplayName}");
                    log.Info($"IP 地址: {string.Join(", ", response.IPAddresses)}");
                    Console.WriteLine($"服务名称: {response.DisplayName}");
                    Console.WriteLine($"IP 地址: {string.Join(", ", response.IPAddresses)}");
                    if (response.IPAddresses.Any())
                    {
                        if (!dict.ContainsKey(response.DisplayName)) dict[response.DisplayName] = new List<string>();
                        dict[response.DisplayName].AddRange(response.IPAddresses);
                    }
                    else
                    {
                        log.Warn($"未获取到IP地址: {response.DisplayName}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            log.Error($"GetDeviceIpList ex{ex}");
        }

        return dict;
    }



    public static async Task<Dictionary<string, string>> GetDevicesIp()
    {
        string[] serviceTypes = ["_ipp._tcp.local.", "_printer._tcp.local.", "_http._tcp.local."];
        var dict = new Dictionary<string, string>();

        try
        {
            foreach (var serviceType in serviceTypes)
            {
                var responses = await ZeroconfResolver.ResolveAsync(serviceType);
                foreach (var response in responses)
                {
                    if (response.IPAddresses.Any())
                    {
                        dict[response.DisplayName] = response.IPAddresses.First();
                    }
                }
            }
            var temp = GetPrinterIPAddress();
            dict = dict.Union(temp).ToDictionary(k => k.Key, kv => kv.Value);
        }
        catch (Exception ex)
        {
            log.Error($"GetDeviceIpList ex{ex}");
        }

        return dict;
    }



    public static Dictionary<string, string> GetPrinterIPAddress()
    {
        var result = new Dictionary<string, string>();

        try
        {
            // 创建本地打印服务器对象
            using PrintServer localPrintServer = new PrintServer();
            // 获取所有打印队列
            foreach (PrintQueue printQueue in localPrintServer.GetPrintQueues())
            {
                try
                {
                    // 获取打印机的端口名称和打印机名称
                    string portName = printQueue.QueuePort?.Name;
                    string printerName = printQueue.Name;

                    if (string.IsNullOrEmpty(portName) || string.IsNullOrEmpty(printerName))
                    {
                        continue;
                    }

                    // 定义可能的注册表路径
                    string[] portRegPaths =
                    {
                            $@"SYSTEM\CurrentControlSet\Control\Print\Monitors\Standard TCP/IP Port\Ports\{portName}",
                            $@"SYSTEM\CurrentControlSet\Control\Print\Monitors\HP Standard TCP/IP Port\Ports\{portName}",
                            $@"SYSTEM\CurrentControlSet\Control\Print\Monitors\Canon BJNP Port\Ports\{portName}"
                        };

                    foreach (string regPath in portRegPaths)
                    {
                        using (RegistryKey key = Registry.LocalMachine.OpenSubKey(regPath))
                        {
                            if (key == null) continue;

                            // 获取 "IPAddress" 或 "HostName" 值
                            if (key.GetValue("IPAddress") is string ipAddress && !string.IsNullOrEmpty(ipAddress) && DomainUtil.IsValidIp(ipAddress))
                            {
                                if (!result.ContainsKey(printerName))
                                {
                                    result.Add(printerName, ipAddress);
                                }
                                continue; // 找到IP后，不再继续搜索
                            }
                            if (key.GetValue("HostName") is string hostName && !string.IsNullOrEmpty(hostName) && DomainUtil.IsValidIp(hostName))
                            {
                                if (!result.ContainsKey(printerName))
                                {
                                    result.Add(printerName, hostName);
                                }
                                continue; // 找到IP后，不再继续搜索
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"获取打印机 '{printQueue.Name}' IP 失败: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取打印机列表失败: {ex.Message}");
        }

        return result;
    }






    // 获取网络中的设备主机名和IP列表
    public static async Task<Dictionary<string, Tuple<string, List<string>>>> GetDeviceHostNamesAndIPs()
    {
        string[] serviceTypes = ["_ipp._tcp.local.", "_printer._tcp.local.", "_http._tcp.local."];
        var dict = new Dictionary<string, Tuple<string, List<string>>>();

        try
        {
            foreach (var serviceType in serviceTypes)
            {
                log.Info($"正在解析服务类型: {serviceType}");

                var responses = await ZeroconfResolver.ResolveAsync(serviceType);
                foreach (var response in responses)
                {
                    log.Info($"服务名称: {response.DisplayName}");
                    log.Info($"主机名: {response.IPAddress}");
                    log.Info($"IP 地址: {string.Join(", ", response.IPAddresses)}");

                    if (!dict.ContainsKey(response.DisplayName))
                        dict[response.DisplayName] =
                            new Tuple<string, List<string>>(response.IPAddress, response.IPAddresses.ToList());
                }
            }
        }
        catch (Exception ex)
        {
            log.Error(ex);
        }

        return dict;
    }
}