using Autofac;
using log4net;
using MediatR;
using NamedPipe;
using NamedPipe.Messages;
using Newtonsoft.Json;
using PrinterCommon.Attributes;
using PrinterCommon.Enum;
using PrinterCommon.Models.DbModel;
using PrinterCore.Core;
using PrinterCore.Core.Helper;
using PrinterCore.Core.Pantum;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.MediatR.Notification;
using PrinterService.MediatR.Request;
using PrinterService.Models.Vo;
using PrinterService.Printer;
using PrinterService.Services;
using PrinterUtility.Mib;
using PrinterUtility.Print;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace PrinterService.Listener;

[Components(ServiceLifetime.Singleton)]
internal class DeviceStatusListener : IListener, IMessageHandler<PrinterSettingChanged>
{
    private const int DELAY_TIME = 1000 * 5;
    private static readonly ILog Log = LogManager.GetLogger(typeof(DeviceStatusListener));
    //private readonly MqttHelper _mqttHelper = AutofacConfig.Container.Resolve<MqttHelper>();

    private readonly LocalPrinterService _localPrinterService = AutofacConfig.Container.Resolve<LocalPrinterService>();
    private readonly PushPrinterStatusListener _printerStatusListener = AutofacConfig.Container.Resolve<PushPrinterStatusListener>();
    private readonly NewPrintJobRemoveListener _newPrintJobRemoveListener = AutofacConfig.Container.Resolve<NewPrintJobRemoveListener>();
    private readonly PrinterJobService _printerJobService = AutofacConfig.Container.Resolve<PrinterJobService>();
    private readonly PipeServer _pipeServer = PipeServiceConfig.PipeService;
    private readonly static IMediator mediator = ServiceLocator.GetService<IMediator>();
    private readonly CloudPrinterService _cloudPrinterService = AutofacConfig.Container.Resolve<CloudPrinterService>();
    private readonly RicohStatusListener _ricohStatusListener = AutofacConfig.Container.Resolve<RicohStatusListener>();

    private static readonly ConcurrentDictionary<string, IntPtr> PrinteriIntPtrs = new();
    public static ConcurrentDictionary<long, CloudPrinter> LastPrinters = new();
    /// <summary>
    ///     打印机 名称, ip
    /// </summary>
    public static ConcurrentDictionary<string, string> DeviceIps = new();
    public static ConcurrentDictionary<long, CloudPrinter> Printers = new();



    public bool IsWithPage(string printerName)
    {
        return LastPrinters.Any(x => printerName.Equals(x.Value.PrinterName) && x.Value.EnableFailoverPrinter && !string.IsNullOrEmpty(x.Value.FailoverPrinter)) && DeviceIps.TryGetValue(printerName, out _);
    }


    public async void StartListener()
    {
        await GetDeviceStatus();
        #region 打印机状态主动获取 不再监听
        //await _mqttHelper.SubscribeAsync(TopicHelper.DeviceDetails(), DeviceChanged);
        //await _mqttHelper.SubscribeAsync(TopicHelper.RemoveDevice(), RemoveDevice);
        //await _mqttHelper.SubscribeAsync(TopicHelper.AddDevice(), AddDevice); 
        #endregion
    }

    /// <summary>
    ///  打印机无法打印
    /// </summary>
    /// <param name="printer"></param>
    private async Task UnableToPrint(CloudPrinter printer)
    {
        var printerName = printer.PrinterName;
        if (
                         //|| message.IsWarmingUp
                         //|| message.IsManualFeedRequired
                         //printer.IsInError >= 1
                         //|| printer.IsCoverOpen >= 1
                         printer.IsWeaning >= 1
                        || printer.IsServerUnknown >= 1
                        //|| printer.IsDoorOpened >= 1
                        || printer.IsPaperJammed >= 1
                        || printer.IsOffline >= 1
                        //|| message.IsTonerLow
                        || printer.IsOutOfPaper >= 1
                    )
        {
            ICollection<string> ids = _newPrintJobRemoveListener.GetPrintingJobIds();

            if (ids.Count > 0)
            {
                var message = PrinterStatusService.GetPrinteStatusTranslation(printer);
                await mediator.Publish(new PrintExceptionNotofication() { ErrorMessage = message, PrinterName = printerName, Ids = ids });
                // 检查打印机是否无法打印 
                if (printer.EnableFailoverPrinter)
                {
                    var usablePrinter = printer.FailoverPrinter;
                    if (!string.IsNullOrEmpty(usablePrinter))
                    {
                        if (DeviceIps.TryGetValue(printerName, out var ip))
                        {
                            //var usablePrinter = UsablePrinter(printerName);
                            await mediator.Publish(new UnableToPrintJobNotification() { PrinteName = printerName, Ids = ids, UsablePrinter = usablePrinter });
                        }
                        else
                        {
                            Log.Error($"打印机{printerName}异常，打印任务未完成，未获取到打印机ip");
                        }
                    }
                    else
                    {
                        Log.Error($"打印机{printerName} 切换打印机打印 未找到可用打印机");
                    }

                }
                else
                {
                    // 单独执行卡纸逻辑
                    if (printer.EnableDeviceStatusRecovery && printer.IsPaperJammed >= 1)
                    {
                        await mediator.Send(new DeletePrintJobRequest() { PrinteName = printerName, Ids = ids });
                    }
                }


            }
        }
        else if (printer.PrinterStatus == 1)
        {
            await mediator.Publish(new PrintIdleNotofication() { PrinterName = printerName });
        }
    }

    private async Task GetDeviceStatus()
    {
        var cloudPrinters = await _cloudPrinterService.ListCloudPrinters();
        // 获取打印机ip
        await ListPrintersIp(cloudPrinters);
        _ = Task.Run(async () =>
        {
            while (true)
            {
                await Task.Delay(30000);
                var printers = await _cloudPrinterService.ListCloudPrinters();
                _ = ListPrintersIp(printers);
                foreach (var item in printers)
                {
                    if (Printers.TryGetValue(item.DeviceId, out _))
                    {
                        continue;
                    }
                    _ = Task.Run(() => DeviceStartListener(item));
                }
            }
        });

        // 监听打印机队列状态
        //_ = Task.Run(() => PrinterQueueStatusListener(cloudPrinters));

        // 推送打印机状态
        var results = cloudPrinters
            .Select(x => Task.Run(() => DeviceStartListener(x)))
            .ToList();
    }

    /// <summary>
    ///     保存打印机名称 和 IP todo 应该保存打印机名称 --》 ip
    /// </summary>
    /// <returns></returns>
    private static async Task ListPrintersIp(List<CloudPrinter> printers)
    {
        try
        {
            //初始化所有打印机的ip
            var list = printers
                .Where(x => x != null
                            && !string.IsNullOrEmpty(x.PrinterName)
                            //&& x.MibEnable == 1
                            && CanNeedIp(x.PrinterDriver))
                .GroupBy(x => x.PrinterName)
                .ToDictionary(
                    g => g.Key,
                    g => g.FirstOrDefault(x => !string.IsNullOrEmpty(x.Description))?.Description ?? g.Key);
            if (list.Count <= 0)
            {
                return;
            }
            var result = await PrinterIp.GetIpAddressByPrintName(list);

            foreach (var ips in result)
            {
                var printerName = ips.Key;
                var ip = ips.Value;

                if (!string.IsNullOrEmpty(ip))
                {
                    if (DeviceIps.TryGetValue(printerName, out var oldIp) && oldIp != ip)
                    {
                        Log.Info($"打印机{printerName}ip变更, 旧ip地址[{oldIp}] --->[{ip}]");
                        DeviceIps[printerName] = ip;
                        await mediator.Publish(new PrintGetIpNotification() { PrinterName = printerName, Ip = ip });
                        return;
                    }

                    if (DeviceIps.TryAdd(printerName, ip))
                    {
                        Log.Info($"打印机{printerName}--> IP:{ip}");
                        await mediator.Publish(new PrintGetIpNotification() { PrinterName = printerName, Ip = ip });
                    };

                }
                else
                {
                    if (DeviceIps.TryGetValue(printerName, out var oIp))
                        Log.Warn($"打印机{printerName}ip丢失, 旧ip地址[{oIp}]");
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }
    }
    /// <summary>
    /// 是否需要ip来获取状态
    /// </summary>
    /// <param name="argPrinterDriver"></param>
    /// <returns></returns>
    private static bool CanNeedIp(PrinterDriver argPrinterDriver)
    {
        switch (argPrinterDriver)
        {
            case PrinterDriver.None:
                break;
            case PrinterDriver.Canon:
                break;
            case PrinterDriver.Brother:
                break;
            case PrinterDriver.HP:
                break;
            case PrinterDriver.Epson:
                break;
            //奔图打印机默认有线连接
            case PrinterDriver.Pantum:
                return false;
            case PrinterDriver.Other:
                break;
            default:
                return true;
        }
        return true;
    }




    private async Task DeviceStartListener(CloudPrinter cloudPrinter)
    {
        var deviceId = cloudPrinter.DeviceId;
        if (!_localPrinterService.IsInstalled(cloudPrinter.PrinterName))
        {
            Log.Error($"{cloudPrinter.PrinterName} 驱动未安装");
            return;
        }
        Log.Info($"deviceId{deviceId} 打印机{cloudPrinter.PrinterName} 开始检测状态");
        while (true)
        {

            if (Printers.TryGetValue(deviceId, out var printer))
            {
                // 推送打印机状态
                await Action(printer, deviceId);
            }
            else
            {
                if (Printers.TryAdd(deviceId, cloudPrinter))
                {
                    await Action(cloudPrinter, deviceId);
                }
            }
            await Task.Delay(DELAY_TIME);
        }
    }

    public void StopListener()
    {

    }

    /// <summary>
    /// 获取可用打印机
    /// </summary>
    /// <param name="printerName"></param>
    /// <returns></returns>
    private string UsablePrinter(string printerName)
    {
        // 查找状态为 1 的打印机，排除指定的 printerName
        return Printers.Values
                       .Where(x => x.DeviceName != printerName && x.PrinterStatus == 1)
                       .Select(x => x.DeviceName)   // 假设你想返回可用打印机的名称
                       .FirstOrDefault();
    }

    /// <summary>
    /// 推送打印机状态
    /// </summary>
    /// <param name="c"></param>
    /// <returns></returns>
    private async Task Action(CloudPrinter c, long deviceId)
    {

        try
        {
            // 重置打印机状态
            PrinterStatusHelper.ResetPrinterFaultStatus(c);
            Dictionary<string, string> mibs = new Dictionary<string, string>();
            if (c.MibEnable == 1)
            {
                switch (c.PrinterDriver)
                {
                    case PrinterDriver.Pantum:
                        if (PrinteriIntPtrs.TryGetValue(c.PrinterName, out var value))
                        {
                            var status = PantumPrinterHelper.GetPrinterStatus(value);
                            PantumPrinterHelper.ToCloudPrinterStatus(status, c);
                        }
                        else
                        {
                            if (
                                PantumPrinterHelper.TryOpenPrinter(
                                    c.PrinterName,
                                    out var openPrinter
                                )
                            )
                            {
                                PrinteriIntPtrs.TryAdd(c.PrinterName, openPrinter);
                                var status = PantumPrinterHelper.GetPrinterStatus(openPrinter);
                                PantumPrinterHelper.ToCloudPrinterStatus(status, c);
                            }
                            else
                            {
                                c.IsWeaning = 1;
                                c.PrinterStatus = 0;
                            }
                        }
                        break;
                    case PrinterDriver.Ricoh:
                        {
                            if (!DeviceIps.TryGetValue(c.PrinterName, out var ip))
                            {
                                goto default;
                            }
                            else
                            {
                                if (!_ricohStatusListener.TryGetValue(c.PrinterName, out var specific))
                                {
                                    var isSpecific = RicohStatusHelper.IsRicohSupported(c.PrinterName);
                                    _ricohStatusListener.TryAdd(c.PrinterName, isSpecific);
                                    if (isSpecific)
                                    {
                                        _ricohStatusListener.GetPrinterStatus(c, ip);
                                        _ricohStatusListener.StartListener();
                                    }
                                }
                                else
                                {
                                    if (specific)
                                    {
                                        _ricohStatusListener.GetPrinterStatus(c, ip);
                                    }
                                }
                            }
                            break;
                        }
                    case PrinterDriver.Sharp:
                        {
                            if (DeviceIps.TryGetValue(c.PrinterName, out var ip))
                            {
                                if (!string.IsNullOrEmpty(ip))
                                {
                                    SharpStatusParseHelper.ParseStatus(c, ip);
                                }
                                else
                                {
                                    Log.Warn($"夏普打印机{c.PrinterName}ip 为空");
                                    await PrinterStatusService.GetPrinterStatus(c);
                                }
                            }
                            else
                            {
                                Log.Warn($"夏普打印机{c.PrinterName}无ip");
                                await PrinterStatusService.GetPrinterStatus(c);
                            }
                            break;
                        }
                    case PrinterDriver.None:
                    case PrinterDriver.Canon:
                    case PrinterDriver.Brother:
                    case PrinterDriver.HP:
                    case PrinterDriver.Epson:
                    case PrinterDriver.Other:
                    default:
                        {
                            if (!DeviceIps.TryGetValue(c.PrinterName, out var ip))
                            {
                                await PrinterStatusService.GetPrinterStatus(c);
                            }
                            else
                            {
                                Log.Info(
                                    $"ip={ip},name={c.PrinterName},mibEnable={c.MibEnable},printerStatus={c.PrinterStatus}"
                                );
                                if (!string.IsNullOrEmpty(ip))
                                {
                                    //c.IsOffline = 0;
                                    mibs = MibInfos.GetPrinterMib(ip, c.Description ?? c.PrinterName);
                                    //Log.Info($"MIB = {JsonConvert.SerializeObject(mibs)}");

                                    PrinterStatusHelper.PrinterMibStatus(mibs, c);
                                }
                            }
                        }
                        break;
                }

                c.ErrorMsg =
                    c.ErrorMsg?.Replace("None,", "").Replace("None", "") ?? string.Empty;

                await _cloudPrinterService.UpdateCloudPrinter(c);
            }
            else
            {
                await PrinterStatusService.GetPrinterStatus(c);
            }

            #region 脱机检测

            if (string.IsNullOrEmpty(c.PrinterName)) return;

            // 脱机
            if (_localPrinterService.IsOffLine(c.PrinterName))
            {
                c.IsWeaning = 1;
            }
            else
            {
                c.IsWeaning = 0;
            }
            #endregion
            InitFailStatus(c);
            #region 判断和上一次状态是否有变化
            if (LastPrinters.TryGetValue(deviceId, out var p))
            {
                if (!c.Equals(p))
                {
                    AutoMapperConfig.Mapper.Map<CloudPrinter, CloudPrinter>(c, p);
                    NamedPipeService.SendPrinterStatus(c);
                    Log.Error($"MIB = {JsonConvert.SerializeObject(mibs)}");
                }
            }
            else
            {
                var newPrinter = new CloudPrinter();
                AutoMapperConfig.Mapper.Map<CloudPrinter, CloudPrinter>(c, newPrinter);
                LastPrinters.TryAdd(deviceId, newPrinter);
                NamedPipeService.SendPrinterStatus(c);
                Log.Error($"MIB = {JsonConvert.SerializeObject(mibs)}");
            }

            _printerStatusListener.TryAddPrinter(c);

            #endregion


            await UnableToPrint(c);



            Log.Info($"打印机{c.PrinterName},脱机状态 {c.IsWeaning} ,是否错误 {c.IsInError},错误信息 {c.ErrorMsg}");
        }
        catch (Exception pex)
        {
            Log.Error($"GetMibInfosEvent ex{pex}");
        }
    }

    private void InitFailStatus(CloudPrinter c)
    {
        // 迭代 FailStatus 中的状态并执行对应的逻辑
        var failStatus = !string.IsNullOrEmpty(c.FailStatus);
        if (failStatus)
        {
            // 定义状态处理映射
            var statusActions = new Dictionary<string, Action>
                    {
                        {
                            "IsOffline",
                            () => {
                                /* 处理离线逻辑 */
                            }
                        },
                        { "IsPaperJammed", () => c.IsPaperJammed = 0 },
                        { "IsTonerLow", () => c.IsTonerLow = 0 },
                        {
                            "IsManualFeedRequired",
                            () =>
                            {
                                c.IsOutOfPaper = 0;
                                c.IsManualFeedRequired = 0;
                            }
                        }
                    };
            foreach (
                var status in statusActions.Keys.Where(status =>
                    c.FailStatus.Contains(status)
                )
            )
            {
                statusActions[status]();
            }
        }

        // 计算 PrinterStatus
        PrinterStatusHelper.CalculatePrinterStatus(c);

        // 处理 "Fault" 状态
        if (failStatus && c.FailStatus.Contains("Fault"))
        {
            PrinterStatusHelper.ResetPrinterFaultStatus(c);
        }
    }

    public void Handle(PrinterSettingChanged message)
    {
        _ = PrinterNameChange(message);
    }

    /// <summary>
    /// 打印机名称切换
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    private async Task PrinterNameChange(PrinterSettingChanged message)
    {
        var id = message.DeviceId;
        var byDeviceId = await _cloudPrinterService.GetByDeviceIdAsync(id);
        // 空白设备改成新设备
        if (string.IsNullOrEmpty(message.OldName))
        {
            if (Printers.TryGetValue(id, out _))
            {
                Printers[id] = byDeviceId;
                return;
            }
            var printer = byDeviceId;
            await ListPrintersIp([printer]);
            _ = Task.Run(() => DeviceStartListener(printer));
            Log.Info($"打印机 {message.DeviceId} 发生变化");
        }
        else
        {
            Printers.TryUpdate(id, byDeviceId, Printers[id]);
        }
        if (!string.IsNullOrEmpty(message.Ip))
        {
            DeviceIps.AddOrUpdate(message.PrinterName, _ => message.Ip, (_, _) => message.Ip);
        }

    }


    #region 忽略
    private async Task AddDevice(string message)
    {

        if (string.IsNullOrEmpty(message))
            return;
        try
        {
            var device = JsonConvert.DeserializeObject<Device>(message);
            var printerName = device.PrinterName;
            var printer = new CloudPrinter()
            {
                PrinterName = printerName,
                DeviceId = device.Id,
                DeviceSN = device.Sn,
                DeviceName = device.Name
            };
            if (await _cloudPrinterService.Create(printer) > 0)
            {
                // 
                Log.Info($"{printerName}打印机添加成功");
                _pipeServer.SendMessageToAllClients(new CloudPrinterAddMessage() { DeviceId = device.Id });
            }
            else
            {
                Log.Error($"打印机{printerName}添加失败 {message}");
            }

        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
            Log.Error($"PushDeviceStatusListener DeviceChanged {e} message {message}");
        }

        return;
    }

    private async Task RemoveDevice(string message)
    {
        if (string.IsNullOrEmpty(message))
            return;
        try
        {
            var cloudPrinter = JsonConvert.DeserializeObject<RequestDeviceIdVo>(message);

            if (await _cloudPrinterService.DeleteByDeviceId(cloudPrinter.DeviceId) > 0)
            {
                Log.Error($"打印机id{cloudPrinter.DeviceId}删除成功 {message}");
                //发送消息，删除本地打印机
                _pipeServer.SendMessageToAllClients(new CloudPrinterRemoveMessage() { DeviceId = cloudPrinter.DeviceId });
            }
            else
            {
                Log.Error($"打印机id{cloudPrinter.DeviceId}删除失败 {message}");
            }
        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
            Log.Error($"PushDeviceStatusListener DeviceChanged {e} message {message}");
        }
    }

    /// <summary>
    ///  打印机状态变化 todo
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    private async Task DeviceChanged(string message)
    {
        if (string.IsNullOrEmpty(message))
            return;
        try
        {
            _pipeServer.SendMessageToAllClients(new CloudPrinterChangeMessage() { Data = message });
        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
            Log.Error($"PushDeviceStatusListener DeviceChanged {e} message {message}");
        }
    }

    #endregion
}