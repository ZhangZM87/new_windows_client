using System;
using System.Threading.Tasks;
using log4net;
using NAudio.Wave;
using Newtonsoft.Json;
using PrinterService.Services;
using PrinterUtility.Util;

namespace PrinterService.Listener;

internal class QueueListener
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(QueueListener));

    public static async Task StartListening(bool isRunning)
    {
        // todo 设备重启后不播放上次的音频
        _ = Task.Run(() => ConsumeQueue(isRunning));
        while (isRunning)
        {
            await Task.Run(ReleaseQueue);
            await Task.Delay(1322);
        }
    }

    /// <summary>
    /// 循环声音队列
    /// </summary>
    private static void ReleaseQueue()
    {
        try
        {
            QueueListService.ClearKey("Voice");
            var voiceSetting = VoiceSettingService.Get();
            //log.Info($"voiceSetting.LoopVoice:{voiceSetting.LoopVoice}");
            if (voiceSetting.LoopVoice == 0)
            {
                return;
            };
            var currentTime = DateTime.Now;
            var lastQueue = QueueListService.GetLastLoopQueue();
            if (lastQueue is { Status: 0 }) return;
            var voiceQueueService = new VoiceQueueService
            {
                Key = "LoopVoice",
                //VoiceSettingService.GetVoiceSource()
                VoiceSource = UriUtil.UriToLocalPath(voiceSetting.LoopVoiceSource) ,
                TotalVolume = voiceSetting.TotalVolume
            };

            var queue = new PrinterCommon.Models.DbModel.Queue
            {
                Key = "Voice",
                ExecuteTime = currentTime.AddSeconds(voiceSetting.LoopSpacing != 0 ? voiceSetting.LoopSpacing : 60),
                Content = JsonConvert.SerializeObject(voiceQueueService),
                Status = 0
            };
            QueueListService.ProduceAsync(queue);
        }
        catch (Exception ex)
        {
            Log.Info("ReleaseQueue", ex);
        }
    }

    /// <summary>
    ///     消费声音队列
    /// </summary>
    /// <param name="isRunning"></param>
    private static async Task ConsumeQueue(bool isRunning)
    {
        while (isRunning)
            try
            {
                var queue = QueueListService.ConsumeAsync();
                if (queue != null)
                {
                    QueueListService.UpdateStatus(queue.Id, 1);
                    if (queue.Key == "Voice")
                    {
                        var voiceQueueService = JsonConvert.DeserializeObject<VoiceQueueService>(queue.Content);
                        if (voiceQueueService.VoiceSource != null)
                        {
                            using var audioFile = new AudioFileReader(voiceQueueService.VoiceSource);
                            using var outputDevice = new WaveOutEvent();
                            var volume = voiceQueueService.TotalVolume > 1
                                ? voiceQueueService.TotalVolume / 100f
                                : voiceQueueService.TotalVolume;
                            //log.Info($"TotalVolume:{voiceQueueService.TotalVolume}; volume:{volume}");
                            outputDevice.Volume = volume;
                            outputDevice.Init(audioFile);
                            outputDevice.Play();
                            while (outputDevice.PlaybackState == PlaybackState.Playing) await Task.Delay(1000);
                        }
                    }
                }

                await Task.Delay(1000);
            }
            catch (Exception ex)
            {
                Log.Error("ConsumeQueue", ex);
            }
    }
}