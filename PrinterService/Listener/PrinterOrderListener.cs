using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using log4net;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Services;
using Settings = PrinterService.Properties.Settings;

namespace PrinterService.Listener;

internal class PrinterOrderListener
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterOrderListener));
    private static string DeviceSn;
    private static readonly PrinterJobService JobService = AutofacConfig.Container?.Resolve<PrinterJobService>();

    public static async Task StartListening(bool isRunning)
    {
        while (isRunning)
        {
            DeviceSn = Settings.Default.DeviceSn;
            // todo 接口暂时停用
            //await GetPrinterOrder();
            await GetWaitOrderList();
            await Task.Delay(4790);
        }
    }

    //获取打印机状态
    /// <summary>
    ///     获取新订单状态，加入声音队列中
    /// </summary>
    /// <returns></returns>
    private static async Task GetPrinterOrder()
    {
        try
        {
            var url = "/api/windows/manualOrder";
            var postData = new { sn = DeviceSn };
            var result = await CurlClient.PostAsync<ResultVo<PrinterOrder>>(url, postData);
            if (result is { code: 200, data: not null })
            {
                var printerOrder = result.data;
                printerOrder.Status = 2;
                printerOrder.PrinterTime = DateTime.Now;
                var res = PrinterOrderService.Insert(printerOrder);
                if (res > 0) VoiceQueueService.AddManualVoice();
            }
        }
        catch (Exception ex)
        {
            Log.Error("GetPrinterStatus" + ex.Message);
        }
    }

    /// <summary>
    ///     同步订单状态
    /// </summary>
    /// <returns></returns>
    private static async Task GetWaitOrderList()
    {
        var url = "/api/cloud/win/getWaitJobList";
        var postData = new { sn = DeviceSn, Status = 2 }; // 替换为实际的POST数据对象
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<List<PrintJobs>>>(url, postData);
            if (result?.data != null)
            {
                var jobData = result.data;
                foreach (var item in jobData.Where(item => item?.Status == 2))
                {
                    var job = await JobService.GetJobById(item.Id);
                    if (job != null && (job.Status == 0 || job.Status == 1))
                    {
                        job.Status = item.Status;
                        await JobService.UpdateJobStatus(job);
                    }
                    else if (job == null)
                    {
                        var currentTime = DateTime.Now;
                        var timeDifference = currentTime - item.CreateTime;
                        if (!(timeDifference?.TotalMinutes > 5)) continue;
                        Log.Info($"update job status jobId{item.Id},jobStatus{item.Status}");
                        await JobService.UpdateOrderJobs(item.Id);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error($"GetWaitOrderList{url},{ex}");
        }
    }
}