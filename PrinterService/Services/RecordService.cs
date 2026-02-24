//using Accord.Video.FFMPEG;
//using AForge.Video;
//using AForge.Video.DirectShow;
//using Autofac;
//using log4net;
//using MediatR;
//using PrinterCommon.Models;
//using PrinterCommon.Models.DbModel;
//using PrinterCommon.Models.Vo;
//using PrinterService.Config;
//using PrinterService.MediatR.Request;
//using PrinterUtility.Config;
//using PrinterUtility.Http;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;

//namespace PrinterService.Services;

//internal class RecordService : IRequestHandler<StartRecordOrderRequest>, IRequestHandler<EndRecordOrderRequest>, IInitialize
//{
//    private static readonly ILog Log = LogManager.GetLogger(typeof(RecordService));
//    public static bool CanRecord { get; set; }
//    //private static readonly ILog Log 
//    private static VideoCaptureDevice videoSource;
//    private static VideoFileWriter writer;
//    private static volatile bool isRecording = false;
//    private static int videoWidth = 640;
//    private static int videoHeight = 480;
//    private static string recordFile = string.Empty;
//    //private Dictionary<string, string> OrderRecord = new Dictionary<string, string>();
//    private static HashSet<string> Orders = [];
//    private static DateTime EndTime = DateTime.MaxValue;



//    private static string GetRecordFilePath(string id)
//    {
//        // todo 重试订单时该如何处理
//        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
//        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory) ?? string.Empty, "Records");
//        var todayFolder = Path.Combine(rootFolder, DateTime.Now.ToString("yyyyMMdd"));
//        if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
//        var filename = Path.Combine(todayFolder, id + ".mp4");
//        return Path.Combine(todayFolder, filename);
//    }


//    public string Start(string id)
//    {
//        var fileName = GetRecordFilePath(id);
//        return StartRecord(fileName);
//    }

//    private string StartRecord(string fileName)
//    {
//        if (isRecording)
//        {
//            return recordFile;
//        }
//        recordFile = fileName;

//        if (videoSource is null)
//        {
//            var videoDevices = new FilterInfoCollection(AForge.Video.DirectShow.FilterCategory.VideoInputDevice);
//            if (videoDevices.Count == 0)
//                Log.Error("未找到摄像头设备");

//            videoSource = new VideoCaptureDevice(videoDevices[videoDevices.Count - 1].MonikerString);
//            // 👇 查询并设置摄像头支持的分辨率（选择第二个）
//            var capabilities = videoSource.VideoCapabilities;
//            if (capabilities.Length > 1)
//            {
//                // 如果有两个及以上分辨率，选择第二个（索引为1）
//                var selected = capabilities[1];
//                videoSource.VideoResolution = selected;
//                videoWidth = selected.FrameSize.Width;
//                videoHeight = selected.FrameSize.Height;
//            }
//            else if (capabilities.Length > 0)
//            {
//                // 只有一个时选择第一个
//                var selected = capabilities[0];
//                videoSource.VideoResolution = selected;
//                videoWidth = selected.FrameSize.Width;
//                videoHeight = selected.FrameSize.Height;
//            }
//            videoSource.NewFrame += VideoSource_NewFrame;
//            writer = new VideoFileWriter();
//        }
//        videoSource.Start();
//        writer.Open(recordFile, videoWidth, videoHeight, 30, Accord.Video.FFMPEG.VideoCodec.Default, 2_000_000);
//        isRecording = true;
//        return recordFile;
//    }

//    private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
//    {
//        try
//        {
//            if (isRecording)
//            {
//                writer.WriteVideoFrame(eventArgs.Frame);
//            }
//        }
//        catch (Exception ex)
//        {
//            Log.Error(ex);
//        }

//    }

//    public void Stop()
//    {
//        isRecording = false;
//        // 停止视频采集器
//        if (videoSource != null && videoSource.IsRunning)
//        {
//            videoSource.SignalToStop();
//            videoSource.WaitForStop(); // 等待完全停止，防止 NewFrame 再来
//        }

//        // 关闭视频写入器
//        if (writer != null && writer.IsOpen)
//        {
//            writer.Close();
//        }
//    }

//    public async Task Handle(StartRecordOrderRequest request, CancellationToken cancellationToken)
//    {
//        if (CanRecord)
//        {
//            try
//            {
//                var orderVideoService = AutofacConfig.Container.Resolve<OrderVideoService>();
//                if (await orderVideoService.AnyIdAsync(request.OrderJobId))
//                {
//                    return;
//                }
//                var entity = new OrderVideo()
//                {
//                    Id = request.OrderJobId,
//                };
//                var id = await orderVideoService.Create(entity);
//                if (id > 0 && Orders.Add(request.OrderJobId))
//                {

//                    var fileName = Start(request.OrderJobId);
//                    entity.OrderVideoPath = fileName;
//                    entity.StartTime = DateTime.Now;
//                    await orderVideoService.Update(entity);
//                }
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine(ex);
//                Log.Error(ex);
//            }

//        }
//    }


//    public async Task Handle(EndRecordOrderRequest request, CancellationToken cancellationToken)
//    {
//        var orderVideoService = AutofacConfig.Container.Resolve<OrderVideoService>();
//        //var endTime = EndTime = DateTime.Now.AddSeconds(20);
//        var endTime = EndTime = DateTime.Now.AddMinutes(1);
//        TimeSpan delay = endTime - DateTime.Now;
//        Log.Error($"等待任务结束,结束时间{EndTime.ToString("yyyy-MM-dd HH:mm:ss")}");
//        await Task.Delay(delay);
//        var isStop = DateTime.Now >= EndTime;
//        Log.Error($"任务结束 是否停止 {DateTime.Now >= EndTime}");

//        if (isStop)
//        {
//            Stop();
//            await orderVideoService.UpdateByOrders(Orders);
//            Orders.Clear();
//        }
//    }

//    private static void UploadUnSyncOrders()
//    {
//        if (!CanRecord)
//        {
//            return;
//        }
//        Task.Run(async () =>
//        {
//            var orderVideoService = AutofacConfig.Container.Resolve<OrderVideoService>();
//            var printWinJobService = AutofacConfig.Container.Resolve<PrintWinJobService>();
//            while (true)
//            {
//                try
//                {
//                    var orders = await orderVideoService.GetFirstUnSyncOrders();
//                    // 解构元组
//                    var (orderVideoPath, orderVideos) = orders;

//                    // 判断是否为空
//                    if (!string.IsNullOrWhiteSpace(orderVideoPath) && orderVideos?.Any() == true)
//                    {
//                        var orderIds = orderVideos.Select(x => x.Id).ToList();
//                        if (!File.Exists(orderVideoPath))
//                        {
//                            Log.Error($"文件{orderVideoPath}已被删除");
//                            await orderVideoService.UpdateSyncByOrders(orderIds);
//                            continue;
//                        }

//                        var jobIds = await printWinJobService.GetJobIdsByOrderIds(orderIds);

//                        var path = await UploadVideo(orderVideoPath);
//                        if (!string.IsNullOrEmpty(path))
//                        {
//                            foreach (var item in jobIds)
//                            {
//                                await UploadJob(item, path);
//                            }
//                            await orderVideoService.UpdateSyncByOrders(orderIds);
//                            //if (await UploadJobs(jobIds, path))
//                            //{
//                            //    await orderVideoService.UpdateSyncByOrders(orderIds);
//                            //}
//                        }
//                    }
//                    continue;
//                }
//                catch (Exception ex)
//                {
//                    Log.Error(ex);
//                }
//                finally
//                {
//                    await Task.Delay(10000);
//                }

//            }
//        });
//    }


//    private static async Task<string> UploadVideo(string fileName)
//    {
//        try
//        {
//            var url = Properties.Settings.Default.API_URL + "/api/cloud/v2/videoUpload";

//            var result = await FlurlClient.Upload<ResultVo<VideoFileInfo>>(url, "file", fileName);
//            return result?.data.Path;
//        }
//        catch (Exception ex)
//        {
//            Log.Error("UploadVideo" + ex.Message);
//        }
//        return string.Empty;
//    }


//    private static async Task<bool> UploadJob(string job, string fileName)
//    {
//        try
//        {
//            var url = "/api/cloud/v2/videoJob";
//            var post = new { job_id = job, path = fileName };
//            var result = await CurlClient.PostAsync<ResultVo<object>>(url, post);
//            return result is { code: 200 };
//        }
//        catch (Exception ex)
//        {
//            Log.Error("UploadJob" + ex.Message);
//        }
//        return false;
//    }

//    private static async Task<bool> UploadJobs(ICollection<string> jobs, string fileName)
//    {
//        try
//        {
//            var url = "/api/cloud/v2/videoJob";
//            var post = new { job_id = jobs, path = fileName };
//            var result = await CurlClient.PostAsync<ResultVo<object>>(url, post);
//            return result is { code: 200 };
//        }
//        catch (Exception ex)
//        {
//            Log.Error("UploadJobs" + ex.Message);
//        }
//        return false;
//    }


//    private static async Task<bool> IsMonitorActive()
//    {
//        var url = $"{Properties.Settings.Default.API_URL}/api/windows/isMonitorActive?sn={Properties.Settings.Default.DeviceSn}";
//        var result = await FlurlClient.GetAsync<ResultVo<object>>(url);
//        return result is { code: 200, success: true };
//    }

//    public void Initialize()
//    {
//        switch (SystemService.Service)
//        {
//            case PrinterCommon.Enum.SystemServiceEnum.None:
//                Task.Run(async () =>
//                {
//                    var videoDevices = new FilterInfoCollection(AForge.Video.DirectShow.FilterCategory.VideoInputDevice);
//                    while (true)
//                    {
//                        try
//                        {
//                            CanRecord = await IsMonitorActive() && videoDevices.Count > 0;
//                            break;
//                        }
//                        catch (Exception ex)
//                        {
//                            Log.Error(ex);
//                        }
//                        finally
//                        {
//                            await Task.Delay(1000);
//                        }
//                    }
//                    UploadUnSyncOrders();
//                });
//                break;
//            case PrinterCommon.Enum.SystemServiceEnum.Twain:
//                break;
//            default:
//                break;
//        }

//    }

//    public int Order()
//    {
//        return 0;
//    }
//}
