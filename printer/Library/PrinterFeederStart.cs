using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using log4net;
using Printer.Service;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using Settings = Printer.Properties.Settings;

namespace Printer.Library;

internal class PrinterFeederStart
{
    private const int SW_RESTORE = 9;
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterSmartStart));

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    public static void InitTask(long id)
    {
        try
        {
            UpdatePlugin(id);
            KillProcess();
            var workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins");
            var executablePath = Path.Combine(workingDirectory, "PrinterFeeder.exe");
            var api = Settings.Default.API_URL;
            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                WorkingDirectory = workingDirectory, // 设置工作目录
                Arguments = $"{id} {api}", // 传递参数
                UseShellExecute = true,
                CreateNoWindow = true
                //Verb = "runas",
            };
            // 使用 Process.Start 启动可执行文件
            Process.Start(startInfo);
            var xmlConfig = new XmlConfig();
            //xmlConfig.UpdateScan("PrinterScan", "1");
            xmlConfig.UpdateFeeder("DeviceId", id.ToString());
        }
        catch (Exception ex)
        {
            log.Error("PrinterFeeder", ex);
        }
    }

    private static async void UpdatePlugin(long Id)
    {
        var url = "/api/cloud/win/getActivateCode";
        var postData = new { sn = Settings.Default.DeviceSn, device_id = Id.ToString() };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<DeviceCode>>(url, postData);
            if (result is { code: 200 })
            {
                var deviceCode = result.data;
                PluginsService.InsertPlugin(new Plugins
                {
                    DeviceId = Id,
                    PastDate = deviceCode.PastDate.ToString(),
                    Code = deviceCode.Code,
                    Status = deviceCode.Status,
                    RunStatus = 1
                });
            }
        }
        catch
        {
        }
    }

    public static void KillProcess()
    {
        try
        {
            var processes = Process.GetProcessesByName("PrinterFeeder");
            if (processes.Length > 0)
                foreach (var process in processes)
                {
                    process.Kill();
                    process.WaitForExit();
                }
        }
        catch (Exception ex)
        {
            log.Error("KillProcess PrinterFeeder", ex);
        }
    }
}