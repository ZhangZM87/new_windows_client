using Autofac;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Newtonsoft.Json;
using Polly;
using Polly.Retry;
using PrinterCommon.Models.DbModel;
using PrinterCore.Core;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Interfaces;
using PrinterService.Jobs;
using PrinterService.Properties;
using PrinterService.Services;
using PrinterUtility.Http;
using PrinterUtility.Util;
using System;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Threading.Tasks;
using TaskStatus = PrinterCommon.Models.DbModel.TaskStatus;
namespace PrinterService.Listener
{
    internal class NewWaitOrderListener : IListener
        , IMessageHandler<PrintJobRetryMessage>, IPrintJobLogInterface
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(NewWaitOrderListener));

        //private readonly MqttHelper _mqttHelper = AutofacConfig.Container.Resolve<MqttHelper>();
        private readonly MqttService _mqttService = AutofacConfig.Container.Resolve<MqttService>();

        private readonly PrinterJobService _jobService = AutofacConfig.Container.Resolve<PrinterJobService>();

        /// <summary>
        /// 重试策略：每 5 秒重试一次，并记录异常
        /// </summary>
        private static readonly AsyncRetryPolicy _retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryForeverAsync(
                sleepDurationProvider: _ => TimeSpan.FromSeconds(5),
                onRetryAsync: async (exception, retryCount, context) =>
                {
                    Log.Error($"""
                ❗打印重试中...
                    ▶ 异常类型: {exception.GetType().Name}
                    ▶ 异常信息: {exception.Message}
                    ▶ 异常方法: {exception.TargetSite}
                    ▶ 异常堆栈: {exception.StackTrace}
                """);
                    await Task.CompletedTask;
                });

        public async void StartListener()
        {
            var topic = TopicHelper.NewOrder;
            await _mqttService.SubscribeAsync(topic, NewOrder, MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce);
            //await _mqttService.SubscribeAsync($"cloud/win/waitPrintJob/jzm_test", Test, MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce);
            Log.Info($"Mqtt订阅消息 {topic} 成功");
        }

        private async Task Test(string arg)
        {
            Debug.WriteLine(arg);
        }

        public async Task PrintJob(PrintJobs printJob)
        {
            var res = await _jobService.NewJob(printJob);
            if (res > 0)
            {
                #region 发送消息新订单
                NamedPipeService.SendNewJobMessage(printJob.DeviceId);
                printJob.Information = $"打印机:{printJob.DeviceName}\n" +
                               $"纸盒: {printJob.JobSetting.Bin}\n" +
                               $"纸张: {printJob.JobSetting.Paper}\n" +
                               $"纸张类型: {printJob.JobSetting.MediaType}\n" +
                               $"双面: {printJob.JobSetting.Duplex switch
                               {
                                   "TwoSidedLongEdge" => "双面（长边翻页）",
                                   "TwoSidedShortEdge" => "双面（短边翻页）",
                                   "TwoSidedAuto" => "双面（自动翻页）",
                                   "TwoSidedManual" => "双面（手动翻页）",
                                   "OneSided" => "单面",
                                   _ => "未知模式"
                               }}\n" +
                               $"布局: {printJob.JobSetting.LayoutType}\n" +
                               $"来源: {(string.IsNullOrEmpty(printJob.JobSetting.Source) ? "无" : printJob.JobSetting.Source)}\n" +
                               $"默认设置: {(printJob.JobSetting.DefaultSetting ? "是" : "否")}\n" +
                               $"页码范围: {printJob.JobSetting.PageRange}\n" +
                               $"颜色模式: {(printJob.JobSetting.OutputColor == "Color" ? "彩色" : "黑白")}\n" +
                               $"声音提醒: {(string.IsNullOrEmpty(printJob.JobSetting.IsSound) ? "无" : printJob.JobSetting.IsSound)}\n" +
                               $"打印份数: {printJob.JobSetting.PrintCopiesNumber}\n" +
                               $"类型: {printJob.JobSetting.Type}\n" +
                               $"是否调整证件照: {(printJob.JobSetting.Extend?.FineTuningIdPhoto == "1" ? "是" : "否")}\n" +
                               $"使用Adobe渲染 {((Properties.Settings.Default.UseAdobe && AdobeAcrobatPrintJob.HasAdobe && PrintWinOrderJob.CanAdobe(printJob.JobSetting)) ? "是" : "否")}";
                NamedPipeService.UpdatePendingPrintTask(printJob);
                #endregion

                var count = 1;
                try
                {
                    if (!string.IsNullOrEmpty(printJob.JobSetting.PageRange) &&
                        printJob.JobSetting.PageRange.Contains("-"))
                    {
                        var parts = printJob.JobSetting.PageRange.Split('-');
                        count = int.Parse(parts[1]) - int.Parse(parts[0]) + 1;
                    }

                    var copies = int.Parse(printJob.JobSetting.PrintCopiesNumber);
                    VoiceQueueService.AddOrderVoice(copies * count);
                }
                catch (Exception ex)
                {
                    Log.Error("GetWaitOrderJobs", ex);
                }
                if (string.IsNullOrEmpty(printJob.DeviceName))
                {
                    #region 

                    printJob.TaskStatus = TaskStatus.Failure;
                    printJob.Information = LangHelper.GetLocalizedString("PrinterNameCanNotNull");
                    NamedPipeService.UpdatePendingPrintTask(printJob);
                    #endregion
                    return;
                }
                if (Properties.Settings.Default.PaperMismatch_NoPrint_Key && !string.IsNullOrEmpty(printJob.JobSetting.Paper))
                {
                    var newPrinterSettings = new PrinterSettings
                    {
                        PrinterName = printJob.DeviceName
                    };

                    // 检查是否支持目标纸张类型
                    bool isPaperSupported = false;
                    foreach (PaperSize size in newPrinterSettings.PaperSizes)
                    {
                        if (string.Equals(size.PaperName, printJob.JobSetting.Paper, StringComparison.OrdinalIgnoreCase))
                        {
                            isPaperSupported = true;
                            break;
                        }
                    }

                    // 如果不支持，更新任务状态并返回
                    if (!isPaperSupported)
                    {
                        printJob.TaskStatus = TaskStatus.Failure;
                        printJob.Information = LangHelper.GetLocalizedString(
                            "NotSupportPaperType", "Lang", printJob.DeviceName, printJob.JobSetting.Paper);
                        NamedPipeService.UpdatePendingPrintTask(printJob);
                        return;
                    }
                }
                // 下载文件
                _ = StartPrint(printJob);
            }
            else
            {
                printJob.Status = 0;
                await _jobService.UpdateJobStatus(printJob);
                await _jobService.UpdateOrderJobs(printJob.Id, printJob.Status, "数据插入失败");
            }
        }

        private async Task NewOrder(string message)
        {
            Log.Info($"[NewOrder] 新任务 {message}");
            if (string.IsNullOrEmpty(message)) return;
            try
            {
                var printJob = JsonConvert.DeserializeObject<PrintJobs>(message);
                await _retryPolicy.ExecuteAsync(async () =>
                {
                    await PrintJob(printJob);
                });

                // test
                //for (int i = 0; i < 100; i++)
                //{
                //    var printJob = JsonConvert.DeserializeObject<PrintJobs>(message);
                //    if (long.TryParse(printJob.Id, out var id))
                //    {
                //        printJob.Id = (id + i).ToString();
                //        await PrintJob(printJob);
                //    }
                //}

            }
            catch (Exception ex)
            {
                Log.Error($"NewJob err{ex}");
            }
        }

        public async void StopListener()
        {
            await _mqttService.UnsubscribeAsync(TopicHelper.NewOrder);
        }


        private async Task StartPrint(PrintJobs printJob)
        {
            await DownLoadFile(printJob);
        }

        private async Task DownLoadFile(PrintJobs printJob)
        {

            Log.Info($"printJob{printJob.Id}文件开始下载 path {printJob.FilePath}--url{printJob.FileUrl}");

            await _jobService.UpdateJobStatus(printJob);
            if (await WaitOrderListener.DownLoadPrintFile(printJob))
            {
                //Log.Info($"printJob{printJob.Id}文件下载完成 path {printJob.FilePath}--url{printJob.FileUrl}");
                //printJob.Status = 3;
                //await _jobService.UpdateJobStatus(printJob);
            }
            else
            {
                #region 更新文件下载状态

                printJob.TaskStatus = TaskStatus.DownloadFailed;
                printJob.Information = LangHelper.GetLocalizedString(nameof(Lang.TaskStatus_DownloadFailed));
                NamedPipeService.UpdatePendingPrintTask(printJob);

                #endregion

                printJob.Status = 0;
                var message = "文件下载失败";
                await _jobService.UpdateJobStatus(printJob);
                await _jobService.UpdateOrderJobs(printJob.Id, printJob.Status, message);

            }
        }

        public async void Handle(PrintJobRetryMessage message)
        {
            var printJob = await _jobService.GetJobById(message.Id);
            if (string.IsNullOrEmpty(printJob.DeviceName))
            {
                #region 更新文件下载状态

                printJob.TaskStatus = TaskStatus.Failure;
                printJob.Information = LangHelper.GetLocalizedString("PrinterNameCanNotNull");
                NamedPipeService.UpdatePendingPrintTask(printJob);
                #endregion
                return;
            }
            Log.Info($"任务 [{printJob.Id}] 重试。。。。");
            // todo Downloading
            if (Aria2DownLoader.Downloading(printJob.FileUrl)) return;
            Log.Info($"任务 [{printJob.Id}] [{printJob.FileUrl}]重新下载。。。。");
            // 下载文件
            _ = StartPrint(printJob);
        }
    }



}
