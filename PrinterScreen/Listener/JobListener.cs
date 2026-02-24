using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using PrinterScreen.Enums;
using PrinterScreen.Models;
using PrinterScreen.Properties;
using XamlAnimatedGif;

namespace PrinterScreen.Listener
{
    internal class JobListener
    {
        private static string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);

        //private ScreenStatusEnum statusEnum;
        private readonly ILog log = LogManager.GetLogger(typeof(JobListener));
        private readonly Image imageControls;

        private readonly Dictionary<ScreenStatusEnum, string> images = new Dictionary<ScreenStatusEnum, string>
        {
#if DEBUG
            { ScreenStatusEnum.Printing,"pack://siteoforigin:,,,/resource/image/Printing.gif"},
            { ScreenStatusEnum.Complete,"pack://siteoforigin:,,,/resource/image/Complete.png" },
            { ScreenStatusEnum.Failed,"pack://siteoforigin:,,,/resource/image/Failed.png" }
#else
            { ScreenStatusEnum.Printing, "pack://siteoforigin:,,,/resource/image/Printing.gif" },
            { ScreenStatusEnum.Complete, "pack://siteoforigin:,,,/resource/image/Complete.png" },
            { ScreenStatusEnum.Failed, "pack://siteoforigin:,,,/resource/image/Failed.png" }
#endif
        };

        private readonly Dictionary<uint, string> jobMap = new Dictionary<uint, string>();
        private readonly DispatcherTimer timer;


        public JobListener(DispatcherTimer timer, Image imageControls)
        {
            this.timer = timer;
            this.imageControls = imageControls;
        }



        public async Task StartListener2()
        {
            // todo 后续考虑将所有打印机队列任务设置为完成后不删除任务，由系统删除任务
            try
            {
                var initJobs = PrintJobs.GetWin32JobList();
                initJobs.ForEach(x => jobMap.Add(x.JobId, x.JobStatus));
                var unSet = new HashSet<uint>(jobMap.Keys);
                while (true)
                {
                    var printJobInfos = PrintJobs.GetWin32JobList();
                    var jobIds = printJobInfos.Select(x => x.JobId).ToHashSet();

                    var noJobs = printJobInfos.Count == 0;
                    if (noJobs || unSet.SetEquals(jobIds))
                    {
                        if (MainWindow.StatusEnum == ScreenStatusEnum.Printing)
                        {
                            var deviceInfo = await GetDeviceInfoSync();
                            if (deviceInfo != null && deviceInfo.RunStatus != 1)
                            {
                                await ChangeAd();
                                await Task.Delay(1000);
                                continue;
                            }

                            await ChangeAd(1);
                            await Task.Delay(1000);
                            continue;
                        }

                        if (!timer.IsEnabled)
                        {
                            log.Info("打印任务完成启用广告轮换...");
                            timer.Start();
                        }

                        if (noJobs) jobMap.Clear();
                    }
                    else
                    {
                        foreach (var printJobInfo in printJobInfos)
                            if (!jobMap.ContainsKey(printJobInfo.JobId))
                            {
                                await ChangeAd(2);
                                await Task.Delay(1000);
                                break;
                            }
                    }

                    await Task.Delay(1000);
                }
            }

            catch (Exception ex)
            {
                log.Error($"打印状态异常{ex}");
            }
        }

        public async Task<DeviceInfo> GetDeviceInfoSync()
        {
            var url = $"/{Properties.Settings.Default.API_Route}/windows/getDeviceInfo";
            var deviceId = Settings.Default.DeviceId;
            var postData = new { device_id = deviceId };
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<DeviceInfo>>(url, postData);
                if (result != null && result.code == 200)
                {
                    var deviceInfo = result.data;
                    Settings.Default.DeviceInfo = JsonConvert.SerializeObject(deviceInfo);
                    Settings.Default.Save();
                    return deviceInfo;
                }
            }
            catch (Exception ex)
            {
                Growl.Warning("网络异常，请联系管理员");
                log.Error("GetDeviceInfo 获取打印机失败", ex);
            }

            return null;
        }

        public async Task ChangeAd(byte status = 0)
        {
            var image = images[ScreenStatusEnum.Failed];
            var @enum = ScreenStatusEnum.Failed;
            switch (status)
            {
                //打印中
                case 0:
                    break;
                case 1:
                    @enum = ScreenStatusEnum.Complete;
                    break;
                case 2:
                case 3:
                    @enum = ScreenStatusEnum.Printing;
                    break;
            }

            image = images[@enum];
            if (MainWindow.StatusEnum != @enum)
            {
                log.Info($"打印机状态变更{MainWindow.StatusEnum}-->{@enum}");
                MainWindow.StatusEnum = @enum;
                if (timer.IsEnabled)
                {
                    log.Info("暂停广告...");
                    await Task.Delay(500);
                    timer.Stop();
                }

                Application.Current.Dispatcher.Invoke(() =>
                {
                    var uriSource = new Uri(image, UriKind.RelativeOrAbsolute);
                    //BitmapImage bitmapImage = new BitmapImage(uriSource);
                    AnimationBehavior.SetSourceUri(imageControls, uriSource);
                });
            }
        }
    }
}