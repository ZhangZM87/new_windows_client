using System;
using System.ServiceModel;
using log4net;
using PrinterScan.PrinterWcfServer;

namespace PrinterScan;

internal class ServerClient
{
    private static readonly ILog log = LogManager.GetLogger(typeof(ServerClient));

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
            var result = await client.ClosePluginAsync(deviceId, name);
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