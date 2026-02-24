using Autofac;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using Printer.Config;
using Printer.Library;
using Printer.Models.Vo;
using Printer.Service;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterCore.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Printer.ViewModel;

public class PrinterListViewModel : ViewModelBase
{
    private readonly ILog _log = LogManager.GetLogger(typeof(PrinterListViewModel));
    private readonly string _deviceSn = Properties.Settings.Default.DeviceSn;
    public BindingList<DeviceVo> Devices { get; set; } = new();
    private readonly LocalPrinterService _printerService =
    App.Container.Resolve<LocalPrinterService>();
    private readonly CloudPrinterService _cloudPrinterService =
        App.Container.Resolve<CloudPrinterService>();

    private bool isListener = true;


    public PrinterListViewModel()
    {
        InitAsync();
    }

    public void InitAsync(CancellationToken? cancellationToken = null)
    {
        var token = cancellationToken ?? CancellationToken.None;
        Task.Run(async () =>
        {
            var delayTime = Properties.Settings.Default.PrinterStatusDelayTime;
            while (true)
            {
                try
                {
                    if (Properties.Settings.Default.IsActivePage != "PrinterList")
                    {
                        continue;
                    }
                    token.ThrowIfCancellationRequested();
                    await RefreshDevice();
                }
                catch (OperationCanceledException)
                {

                }
                catch (Exception ex)
                {
                    _log.Error($"获取设备最新状态异常 ex: {ex}");
                }
                finally
                {
                    await Task.Delay(delayTime, token);
                }
            }
        });
    }

    public async Task RefreshDevice()
    {
        // 获取设备列表（异步操作）
        var deviceList = await GetDeviceList();
        var localPrints = LocalPrintUtil.LocalPrints();

        // 一次性在 UI 线程更新设备列表
        Application.Current.Dispatcher.Invoke(() =>
        {
            AutoMapperConfig.Mapper?.Map(deviceList, Devices);

            foreach (var x in Devices)
            {
                x.PrinterName = x.DeviceConfig != null ? x.DeviceConfig.PrinterName : "";

                if (!localPrints.Contains(x.PrinterName))
                    x.PrinterName = null;
                if (x.DeviceType == "2")
                {
                    x.IsMultiDevice = true;
                    x.PrinterName = LangHelper.GetLocalizedString("MultiDevice");
                }

                if (x.DeviceMergeType != "2")
                    continue;
                x.IsCashier = true;
                x.PrinterName = LangHelper.GetLocalizedString("Cashier");
            }
        });

        // 在后台线程中处理设备名称和打印机配置
        foreach (var item in deviceList)
        {
            item.PrinterName = item.DeviceConfig != null ? item.DeviceConfig.PrinterName : "";

            if (!localPrints.Contains(item.PrinterName))
            {
                item.PrinterName = null;
                if (
                    item.DeviceConfig != null
                    && !string.IsNullOrEmpty(item.DeviceConfig.PrinterName)
                )
                {
                    // 打印机驱动名称变动，更新本地打印机列表
                    item.DeviceConfig.PrinterName = string.Empty;
                    await DeviceConfigService.UpdateDeviceConfig(item.Id, item.DeviceConfig);
                    try
                    {
                        await _printerService.GetLocalPrinterSetting();
                    }
                    catch (Exception ex)
                    {
                        _log.Error("RefreshDevice GetLocalPrinter", ex);
                    }
                }
            }

            var saveDevicePrinter = await SaveDevicePrinter(item);
            if (saveDevicePrinter > 0)
                continue;

            //await _cloudPrinterService.UpdatePrinterNameById(item.Id, item.PrinterName);
        }
    }

    private async Task<List<Device>> GetDeviceList()
    {
        var url = "/api/cloud/win/getDeviceList?lang=" + LangHelper.GetServiceLang;
        var postData = new { sn = _deviceSn }; // 替换为实际的POST数据对象
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<List<Device>>>(url, postData);
            if (result?.data != null)
                return result.data;
        }
        catch (Exception ex)
        {
            _log.Info("GetDeviceList" + ex.Message);
            Growl.Warning(LangHelper.GetLocalizedString("RequestInterfaceException"));
        }

        return new List<Device>();
    }


    private async Task<int> SaveDevicePrinter(Device device)
    {
        var printer = new CloudPrinter
        {
            DeviceId = device.Id,
            DeviceSN = device.Sn,
            PrinterName = device.PrinterName,
            DeviceName = device.Name
        };
        return await _cloudPrinterService.Insert(printer);
    }

}