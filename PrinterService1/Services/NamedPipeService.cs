using Autofac;
using NamedPipe.Messages;
using PrinterCommon.Models.DbModel;
using PrinterService.Config;
using System.Threading.Tasks;

namespace PrinterService.Services;

/// <summary>
/// 进程通信服务
/// </summary>
internal class NamedPipeService
{

    private static readonly CloudPrinterService CloudPrinterService = AutofacConfig.Container?.Resolve<CloudPrinterService>();
    private static readonly PrinterJobService JobService = AutofacConfig.Container?.Resolve<PrinterJobService>();
    #region 打印队列状态
    public static void UpdatePendingPrintTask(PrintJobs printJob)
    {
        var task = AutoMapperConfig.Mapper.Map<PendingPrintTask>(printJob);
        PipeServiceConfig.PipeService?.SendMessageToAllClients(task);
        _ = JobService.UpdateTaskStatus(printJob);
        _ = JobService.JobNodeAppend(printJob);
    }


    public static void UpdateDownLoadStatus(PrintJobs printJob, PrinterCommon.Models.DbModel.TaskStatus status, string message)
    {
        var task = AutoMapperConfig.Mapper.Map<PendingPrintTask>(printJob);
        task.TaskStatus = status;
        task.Information = message;
        _ = JobService.UpdateTaskStatus(printJob);
        _ = JobService.JobNodeAppend(printJob);
        PipeServiceConfig.PipeService?.SendMessageToAllClients(task);
    }

    #endregion
    /// <summary>
    /// 打印队列收到新订单
    /// </summary>
    /// <param name="printName"></param>
    public static void SendQueueNewJob(string printName)
    {
        var task = new NewPrintTaskMessage()
        {
            PrinterName = printName
        };

        PipeServiceConfig.PipeService?.SendMessageToAllClients(task);
    }

    public static async Task AllJobCompleted(long deviceId)
    {

        var cloudPrinter = await CloudPrinterService.GetByDeviceIdAsync(deviceId);

        var task = new AllJobCompletedMessage()
        {
            PrinterName = cloudPrinter.PrinterName,
            DeviceName = cloudPrinter.DeviceName
        };

        PipeServiceConfig.PipeService?.SendMessageToAllClients(task);
    }

    internal static void SendPrinterStatus(CloudPrinter c)
    {
        var message = AutoMapperConfig.Mapper.Map<PrinterStatusMessage>(c);
        PipeServiceConfig.PipeService?.SendMessageToAllClients(message);
    }


    /// <summary>
    /// 系统收到新订单
    /// </summary>
    internal static async void SendNewJobMessage(long deviceId)
    {

        var deviceName = await CloudPrinterService.GetNameByDeviceIdAsync(deviceId);
        if (string.IsNullOrEmpty(deviceName)) return;
        var task = new NewPrintJobMessage()
        {
            DeviceName = deviceName
        };

        PipeServiceConfig.PipeService?.SendMessageToAllClients(task);
    }
}