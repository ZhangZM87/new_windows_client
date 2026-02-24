using Autofac;
using log4net;
using MediatR;
using NamedPipe;
using NamedPipe.Messages;
using PrinterCommon.Models;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.MediatR.Request;
using PrinterUtility.Http;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace PrinterService.Services;

[PrinterCommon.Attributes.Components]
internal class PrintMonitorService : IRequestHandler<StartRecordOrderRequest>, IRequestHandler<EndRecordOrderRequest>, IMessageHandler<RecordDeviceMessage>, IMessageHandler<RecordMessage>
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrintMonitorService));
    private static volatile bool isRecording = false;
    private static string recordFile = string.Empty;
    private static HashSet<string> Orders = [];
    private static DateTime EndTime = DateTime.MaxValue;
    public static bool CanRecord { get; set; }

    private static bool uploading;
    private static string GetRecordFilePath(string id)
    {
        // todo 重试订单时该如何处理
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory) ?? string.Empty, "Records");
        var todayFolder = Path.Combine(rootFolder, DateTime.Now.ToString("yyyyMMdd"));
        if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
        var filename = Path.Combine(todayFolder, id + ".mp4");
        return Path.Combine(todayFolder, filename);
    }


    public void Start(OrderVideo video)
    {
        PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.PrinterVideo, new RecordMessage() { RecordType = "Start", Id = video.Id, Priority = 2 });
    }


    public void Stop()
    {
        PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.PrinterVideo, new RecordMessage() { RecordType = "Stop", Priority = 2 });
    }

    public async Task Handle(StartRecordOrderRequest request, CancellationToken cancellationToken)
    {
        if (CanRecord)
        {
            try
            {
                var orderVideoService = AutofacConfig.Container.Resolve<OrderVideoService>();
                if (await orderVideoService.AnyIdAsync(request.OrderJobId))
                {
                    return;
                }
                var entity = new OrderVideo()
                {
                    Id = request.OrderJobId,
                };
                var id = await orderVideoService.Create(entity);
                if (id > 0)
                {
                    Start(entity);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                Log.Error(ex);
            }
        }
    }


    public async void Handle(RecordMessage message)
    {
        try
        {
            var orderVideoService = AutofacConfig.Container.Resolve<OrderVideoService>();
            var entity = new OrderVideo();
            entity.Id = message.Id;
            entity.OrderVideoPath = message.FileName;
            entity.StartTime = DateTime.Now;
            Orders.Add(message.Id);
            await orderVideoService.Update(entity);
        }
        catch (Exception ex) { Debug.WriteLine(ex); Log.Error(ex); }
    }


    public async Task Handle(EndRecordOrderRequest request, CancellationToken cancellationToken)
    {
        var orderVideoService = AutofacConfig.Container.Resolve<OrderVideoService>();
        //var endTime = EndTime = DateTime.Now.AddSeconds(20);
        var endTime = EndTime = DateTime.Now.AddMinutes(1);
        TimeSpan delay = endTime - DateTime.Now;
        Log.Error($"等待任务结束,结束时间{EndTime.ToString("yyyy-MM-dd HH:mm:ss")}");
        await Task.Delay(delay);
        var isStop = DateTime.Now >= EndTime;
        Log.Error($"任务结束 是否停止 {DateTime.Now >= EndTime}");

        if (isStop)
        {
            Stop();
            await orderVideoService.UpdateByOrders(Orders);
            Orders.Clear();
        }
    }

    /// <summary>
    /// 上传视频
    /// </summary>
    private static void UploadUnSyncOrders()
    {
        if (uploading)
        {
            return;
        }
        uploading = true;
        Task.Run(async () =>
        {
            var orderVideoService = AutofacConfig.Container.Resolve<OrderVideoService>();
            var printWinJobService = AutofacConfig.Container.Resolve<PrintWinJobService>();
            while (true)
            {
                try
                {
                    var orders = await orderVideoService.GetFirstUnSyncOrders();
                    // 解构元组
                    var (orderVideoPath, orderVideos) = orders;

                    // 判断是否为空
                    if (!string.IsNullOrWhiteSpace(orderVideoPath) && orderVideos?.Any() == true)
                    {
                        var orderIds = orderVideos.Select(x => x.Id).ToList();
                        if (!File.Exists(orderVideoPath))
                        {
                            Log.Error($"文件{orderVideoPath}已被删除");
                            await orderVideoService.UpdateSyncByOrders(orderIds);
                            continue;
                        }

                        var jobIds = await printWinJobService.GetJobIdsByOrderIds(orderIds);

                        var path = await UploadVideo(orderVideoPath);
                        if (!string.IsNullOrEmpty(path))
                        {
                            foreach (var item in jobIds)
                            {
                                await UploadJob(item, path);
                            }
                            await orderVideoService.UpdateSyncByOrders(orderIds);
                            //if (await UploadJobs(jobIds, path))
                            //{
                            //    await orderVideoService.UpdateSyncByOrders(orderIds);
                            //}
                        }
                    }
                    continue;
                }
                catch (Exception ex)
                {
                    Log.Error(ex);
                }
                finally
                {
                    await Task.Delay(10000);
                }

            }
        });
    }


    private static async Task<string> UploadVideo(string fileName)
    {
        try
        {
            var url = Properties.Settings.Default.API_URL + "/api/cloud/v2/videoUpload";

            var result = await FlurlClient.Upload<ResultVo<VideoFileInfo>>(url, "file", fileName);
            return result?.data.Path;
        }
        catch (Exception ex)
        {
            Log.Error("UploadVideo" + ex.Message);
        }
        return string.Empty;
    }


    private static async Task<bool> UploadJob(string job, string fileName)
    {
        try
        {
            var url = "/api/cloud/v2/videoJob";
            var post = new { job_id = job, path = fileName };
            var result = await CurlClient.PostAsync<ResultVo<object>>(url, post);
            return result is { code: 200 };
        }
        catch (Exception ex)
        {
            Log.Error("UploadJob" + ex.Message);
        }
        return false;
    }

    private static async Task<bool> UploadJobs(ICollection<string> jobs, string fileName)
    {
        try
        {
            var url = "/api/cloud/v2/videoJob";
            var post = new { job_id = jobs, path = fileName };
            var result = await CurlClient.PostAsync<ResultVo<object>>(url, post);
            return result is { code: 200 };
        }
        catch (Exception ex)
        {
            Log.Error("UploadJobs" + ex.Message);
        }
        return false;
    }

    public void Handle(RecordDeviceMessage message)
    {
        CanRecord = message.CanRecord;
        if (CanRecord)
        {
            UploadUnSyncOrders();
        }
    }

}
