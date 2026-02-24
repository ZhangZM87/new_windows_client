using System;
using System.IO;
using Autofac;
using log4net;
using Newtonsoft.Json;
using PrinterService.Config;
using PrinterService.Models;

namespace PrinterService.Services;

internal class VoiceSettingService
{
    private static readonly SettingsService SettingsService = AutofacConfig.Container?.Resolve<SettingsService>();
    public static string GetVoiceSource(string voiceSource)
    {
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory), "resource");
        return voiceSource.Replace("pack://siteoforigin:,,,/resource", rootFolder).Replace("/", "\\");
    }

    public static VoiceSetting Get()
    {
        try
        {
            var settings = SettingsService.GetSettings("VoicePlugin");
            VoiceSetting voiceSetting;
            if (settings == null)
            {
                voiceSetting = new VoiceSetting();
                voiceSetting.SaveTime = 7;
                voiceSetting.LargeVoice = 1;
                voiceSetting.LargeNumber = 100;
                voiceSetting.LoopVoice = 0;
                voiceSetting.LoopSpacing = 150;
                voiceSetting.OrderVoice = 1;
                voiceSetting.FailedVoice = 1;
                voiceSetting.CompletedVoice = 1;
                voiceSetting.ManualVoice = 1;
                voiceSetting.TotalVolume = 100;
                return voiceSetting;
            }

            voiceSetting = JsonConvert.DeserializeObject<VoiceSetting>(settings.Value);
            return voiceSetting;
        }
        catch
        {
            return null;
        }
    }
}

public class VoiceQueueService
{
    private static readonly ILog log = LogManager.GetLogger(typeof(VoiceQueueService));

    public string Key { get; set; }
    public string VoiceSource { get; set; }
    public int TotalVolume { get; set; }

    public static int AddLargeVoice()
    {
        var voiceSetting = VoiceSettingService.Get();
        if (voiceSetting.LargeVoice == 0) return 0;
        var voiceQueueService = new VoiceQueueService();
        voiceQueueService.Key = "LargeVoice";
        voiceQueueService.VoiceSource = VoiceSettingService.GetVoiceSource(voiceSetting.LargeVoiceSource);
        voiceQueueService.TotalVolume = voiceSetting.TotalVolume;

        var queue = new PrinterCommon.Models.DbModel.Queue();
        queue.Key = "Voice";
        queue.Content = JsonConvert.SerializeObject(voiceQueueService);
        queue.Status = 0;
        queue.ExecuteTime = DateTime.Now;
        return QueueListService.ProduceAsync(queue);
    }

    public static int AddOrderVoice(int num)
    {
        var voiceSetting = VoiceSettingService.Get();
        if (num >= voiceSetting.LargeNumber && voiceSetting.LargeVoice == 1)
        {
            AddLargeVoice();
            return 1;
        }

        if (voiceSetting.OrderVoice == 0) return 0;
        var voiceQueueService = new VoiceQueueService();
        voiceQueueService.Key = "OrderVoice";
        voiceQueueService.VoiceSource = VoiceSettingService.GetVoiceSource(voiceSetting.OrderVoiceSource);
        voiceQueueService.TotalVolume = voiceSetting.TotalVolume;

        var queue = new PrinterCommon.Models.DbModel.Queue();
        queue.Key = "Voice";
        queue.Content = JsonConvert.SerializeObject(voiceQueueService);
        queue.Status = 0;
        queue.ExecuteTime = DateTime.Now;
        return QueueListService.ProduceAsync(queue);
    }

    public static int AddFailedVoice()
    {
        try
        {
            var voiceSetting = VoiceSettingService.Get();
            if (voiceSetting.FailedVoice == 0) return 0;
            var voiceQueueService = new VoiceQueueService();
            voiceQueueService.Key = "FailedVoice";
            voiceQueueService.VoiceSource = VoiceSettingService.GetVoiceSource(voiceSetting.FailedVoiceSource);
            voiceQueueService.TotalVolume = voiceSetting.TotalVolume;

            var queue = new PrinterCommon.Models.DbModel.Queue();
            queue.Key = "Voice";
            queue.Content = JsonConvert.SerializeObject(voiceQueueService);
            queue.Status = 0;
            queue.ExecuteTime = DateTime.Now;
            return QueueListService.ProduceAsync(queue);
        }
        catch (Exception ex)
        {
            log.Error("AddFailedVoice", ex);
        }

        return 0;
    }

    public static int AddCompletedVoice()
    {
        try
        {
            var voiceSetting = VoiceSettingService.Get();
            if (voiceSetting.CompletedVoice == 0) return 0;
            var voiceQueueService = new VoiceQueueService();
            voiceQueueService.Key = "CompletedVoice";
            voiceQueueService.VoiceSource = VoiceSettingService.GetVoiceSource(voiceSetting.CompletedVoiceSource);
            voiceQueueService.TotalVolume = voiceSetting.TotalVolume;

            var queue = new PrinterCommon.Models.DbModel.Queue();
            queue.Key = "Voice";
            queue.Content = JsonConvert.SerializeObject(voiceQueueService);
            queue.Status = 0;
            queue.ExecuteTime = DateTime.Now;
            return QueueListService.ProduceAsync(queue);
        }
        catch (Exception ex)
        {
            log.Error("AddCompletedVoice", ex);
        }

        return 0;
    }

    public static int AddManualVoice()
    {
        try
        {
            var voiceSetting = VoiceSettingService.Get();
            if (voiceSetting.ManualVoice == 0) return 0;
            var voiceQueueService = new VoiceQueueService();
            voiceQueueService.Key = "ManualVoice";
            voiceQueueService.VoiceSource = VoiceSettingService.GetVoiceSource(voiceSetting.ManualVoiceSource);
            voiceQueueService.TotalVolume = voiceSetting.TotalVolume;

            var queue = new PrinterCommon.Models.DbModel.Queue();
            queue.Key = "Voice";
            queue.Content = JsonConvert.SerializeObject(voiceQueueService);
            queue.Status = 0;
            queue.ExecuteTime = DateTime.Now;
            return QueueListService.ProduceAsync(queue);
        }
        catch (Exception ex)
        {
            log.Error("AddManualVoice", ex);
        }

        return 0;
    }
}