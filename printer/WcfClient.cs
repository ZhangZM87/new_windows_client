using System;
using System.IO;
using System.ServiceModel;
using System.Threading;
using HandyControl.Controls;
using log4net;
using Printer.PrinterWcfServer;
using Printer.Properties;

namespace Printer;

internal class WcfClient
{
    private static readonly ILog log = LogManager.GetLogger(typeof(WcfClient));

    public static void SendInfo(bool start = true)
    {
        // 创建 WCF 服务的客户端代理类
        if (start) Thread.Sleep(10000);
        var client = new PrinterWcfServiceClient();
        try
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dbPath = Path.Combine(localAppData, @"Printer", @"Database");
            var sn = Settings.Default.DeviceSn;
            var apiUrl = Settings.Default.API_URL;
            // 调用服务提供的方法
            var result = client.Info(sn, dbPath, apiUrl);
            // 调用服务提供的方法
            if (result == false) Growl.Error("无人自助打印服务启动失败");
        }
        catch (Exception ex)
        {
            log.Error("SendInfo", ex);
        }
        finally
        {
            // 关闭客户端代理类
            if (client.State == CommunicationState.Faulted)
                client.Abort();
            else
                client.Close();
        }
    }

    public static async void Scan(string filepath)
    {
        // 创建 WCF 服务的客户端代理类
        var client = new PrinterWcfServiceClient();
        try
        {
            // 调用服务提供的方法
            var result = await client.ScanAsync(filepath);
            log.Info("Scan" + result);
        }
        catch (Exception ex)
        {
            log.Error("Scan", ex);
        }
        finally
        {
            // 关闭客户端代理类
            if (client.State == CommunicationState.Faulted)
                client.Abort();
            else
                client.Close();
        }
    }

    public static async void ClosePlugin(long deviceId, string name)
    {
        // 创建 WCF 服务的客户端代理类
        var client = new PrinterWcfServiceClient();
        try
        {
            // 调用服务提供的方法
            var result = await client.ClosePluginAsync(deviceId, name);
            log.Info("ClosePlugin" + result);
        }
        catch (Exception ex)
        {
            log.Error("ClosePlugin", ex);
        }
        finally
        {
            // 关闭客户端代理类
            if (client.State == CommunicationState.Faulted)
                client.Abort();
            else
                client.Close();
        }
    }

    public static async void OpenPlugin(long deviceId, string name)
    {
        // 创建 WCF 服务的客户端代理类
        var client = new PrinterWcfServiceClient();
        try
        {
            // 调用服务提供的方法
            var result = await client.OpenPluginAsync(deviceId, name);
            log.Info("OpenPlugin" + result);
        }
        catch (Exception ex)
        {
            log.Error("OpenPlugin", ex);
        }
        finally
        {
            // 关闭客户端代理类
            if (client.State == CommunicationState.Faulted)
                client.Abort();
            else
                client.Close();
        }
    }
}