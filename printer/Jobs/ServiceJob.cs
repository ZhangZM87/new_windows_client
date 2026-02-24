using System;
using System.Configuration.Install;
using System.IO;
using System.ServiceProcess;
using log4net;

namespace Printer.Jobs;

internal class ServiceJob
{
    private static readonly ILog log = LogManager.GetLogger(typeof(ServiceJob));
    private static readonly string serviceName = "PrinterService";

    /// <summary>
    ///     安装服务
    /// </summary>
    public static void Install()
    {
        if (IsExisted() == false)
        {
            var args = new string[1];
            args[0] = GetServerPath();
            try
            {
                ManagedInstallerClass.InstallHelper(args);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        StartService();
    }

    /// <summary>
    ///     卸载服务
    /// </summary>
    public static void UnInstall()
    {
        StopService();
        var args = new string[2];
        args[0] = "/u";
        args[1] = GetServerPath();
        try
        {
            ManagedInstallerClass.InstallHelper(args);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    /// <summary>
    ///     检查服务是否存在
    /// </summary>
    /// <returns></returns>
    public static bool IsExisted()
    {
        var services = ServiceController.GetServices();
        foreach (var s in services)
            if (s.ServiceName == serviceName)
                return true;
        return false;
    }

    /// <summary>
    ///     启动服务
    /// </summary>
    /// <returns>是否启动成功</returns>
    public static bool StartService()
    {
        var sc = new ServiceController(serviceName);

        if (sc.Status != ServiceControllerStatus.Running)
            try
            {
                sc.Start();
                sc.WaitForStatus(ServiceControllerStatus.Running); // 等待执行完成
            }
            catch
            {
                return false;
            }

        return true;
    }

    /// <summary>
    ///     停止服务
    /// </summary>
    /// <returns>是否停止服务成功，如果服务启动后不可以停止，则抛异常</returns>
    public static bool StopService()
    {
        var sc = new ServiceController(serviceName);

        if (!sc.CanStop) return false;

        if (sc.Status != ServiceControllerStatus.Stopped)
            try
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped); // 等待执行完成
            }
            catch
            {
                return false;
            }

        return true;
    }

    private static string GetServerPath()
    {
        var rootFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Service");
        return Path.Combine(rootFolder, serviceName + ".exe");
        //return "C:\\workspace\\windows\\PrinterService\\bin\\Release\\PrinterService.exe";
    }
}