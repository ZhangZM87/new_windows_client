using log4net;
using PrinterCore.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Printing;
using System.Threading.Tasks;

namespace PrinterService.Services;

public class LocalPrinterService
{
    private readonly CloudPrinterService _cloudPrinterService;
    private static readonly ILog Log = LogManager.GetLogger(typeof(LocalPrinterService));

    private readonly HashSet<string> _driverInstalledHashSet;
    private readonly HashSet<string> _canListenerDriverHashSet;


    public LocalPrinterService(CloudPrinterService cloudPrinterService)
    {
        _cloudPrinterService = cloudPrinterService;
        _driverInstalledHashSet = new();
        _canListenerDriverHashSet = new();
        GetPrinterDriverInstalled();
    }


    private async Task CanListenerDevices()
    {
        var printers = await _cloudPrinterService.ListCloudPrinters();
        var list = LocalPrintUtil.LocalPrints();
        var printerNames = printers
            .Where(x => !string.IsNullOrEmpty(x.PrinterName) && list.Contains(x.PrinterName) && IsInstalled(x.PrinterName))
            .GroupBy(x => x.PrinterName)
            .Select(x => x.Key)
            .ToList();
        printerNames.ForEach(x => _canListenerDriverHashSet.Add(x));
    }

    /// <summary>
    ///  获取可监听打印机  已安装驱动，打印机名称不为空
    /// </summary>
    /// <returns></returns>
    public async Task<List<string>> GetCanListenerDevices()
    {
        if (_canListenerDriverHashSet.Count == 0)
        {
            await CanListenerDevices();
        }
        return _canListenerDriverHashSet.ToList();
    }

    /// <summary>
    ///  是否可以监听
    /// </summary>
    /// <param name="printerName"></param>
    /// <returns></returns>
    public bool CanListener(string printerName)
    {
        var list = LocalPrintUtil.LocalPrints();

        return list.Contains(printerName) && IsInstalled(printerName);
    }

    private void GetPrinterDriverInstalled()
    {
        try
        {
            using var printServer = new LocalPrintServer();
            foreach (var printQueue in printServer.GetPrintQueues())
            {
                _driverInstalledHashSet.Add(printQueue.Name);
            }
        }
        catch (Exception ex)
        {
            Log.Error($" GetPrinterDriverInstalled 查询失败: {ex.Message}");
        }

    }

    /// <summary>
    ///  是否已安装驱动
    /// </summary>
    /// <param name="printerName"></param>
    /// <returns></returns>
    public bool IsInstalled(string printerName)
    {
        return _driverInstalledHashSet.Contains(printerName);
    }
    /// <summary>
    /// 是否脱机
    /// </summary>
    /// <param name="printName"></param>
    /// <returns></returns>
    public bool IsOffLine(string printName)
    {
        try
        {
            // 如果未安装驱动，程序会直接崩溃
            using var ps = new PrintServer();
            using var queue = new PrintQueue(ps, printName);
            queue.Refresh();
            var isOffline = queue.IsOffline;
            if (isOffline)
            {
                return true;
            }

            try
            {    // 对打印机名称进行转义，防止特殊字符导致 WMI 查询失败
                var escapedPrintName = printName.Replace("\\", "\\\\").Replace("'", "\\'");
                using var searcher =
               new ManagementObjectSearcher(
                   $"SELECT WorkOffline FROM Win32_Printer WHERE name = '{escapedPrintName}'");
                var results = searcher.Get();
                if (!(results?.Count > 0)) return isOffline;
                foreach (var item in results)
                {
                    // 安全解析 WorkOffline 的值
                    if (!bool.TryParse(item["WorkOffline"]?.ToString(), out var result)) continue;
                    isOffline = result;
                    break; // 一旦获取到值就可以跳出循环
                }
            }
            catch (Exception ex)
            {
                // 发生异常 不处理
                return false;
            }
            return isOffline;
        }
        catch (Exception ex)
        {
            Log.Error("IsOffLine 查询失败", ex);
            return true; // 如果异常发生，视为离线，或根据需要返回其他值
        }
    }
}