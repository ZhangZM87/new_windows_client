using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Autofac;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using Printer.Dialog;
using Printer.Event;
using Printer.Library;
using Printer.Service;
using PrinterCommon.Models.DbModel;
using Page = System.Windows.Controls.Page;

namespace Printer.Components;

/// <summary>
///     PrinterList.xaml 的交互逻辑 todo 音频指向全局音频
/// </summary>
public partial class VoicePlugin : Page
{
    private readonly ILog log = LogManager.GetLogger(typeof(VoicePlugin));
    private HandyControl.Controls.Dialog dialog;
    private readonly MediaPlayer mediaPlayer = new();
    private VoiceSetting settings;
    private VoiceSetting tempSettings;

    public VoicePlugin()
    {
        InitializeComponent();
        DataContext = this;
        GetAppSetting();
    }

    public event EventHandler<CustomEventArgs> WindowTitleHandler;

    private void GetAppSetting()
    {
        settings = VoiceSetting.Get();
        //SaveTime.Value = settings.SaveTime;
        LargeVoice.IsChecked = settings.LargeVoice == 1;
        LargeNumber.Value = settings.LargeNumber;
        LargeContent.Text = string.IsNullOrEmpty(settings.LargeContent) ? LargeContent.Text : settings.LargeContent;

        LoopVoice.IsChecked = settings.LoopVoice == 1;
        LoopSpacing.Value = settings.LoopSpacing;
        LoopContent.Text = string.IsNullOrEmpty(settings.LoopContent) ? LoopContent.Text : settings.LoopContent;

        OrderVoice.IsChecked = settings.OrderVoice == 1;
        OrderContent.Text = string.IsNullOrEmpty(settings.OrderContent) ? OrderContent.Text : settings.OrderContent;
        FailedVoice.IsChecked = settings.FailedVoice == 1;
        FailedContent.Text = string.IsNullOrEmpty(settings.FailedContent) ? FailedContent.Text : settings.FailedContent;

        CompletedVoice.IsChecked = settings.CompletedVoice == 1;
        CompletedContent.Text = string.IsNullOrEmpty(settings.CompletedContent)
            ? CompletedContent.Text
            : settings.CompletedContent;

        ManualVoice.IsChecked = settings.ManualVoice == 1;
        ManualContent.Text = string.IsNullOrEmpty(settings.ManualContent) ? ManualContent.Text : settings.ManualContent;

        TotalVolume.Value = settings.TotalVolume;
    }

    public void UpdateSettings(string tagName, VoiceFile voiceFile)
    {
        SaveTemp();
        switch (tagName)
        {
            case "LargeVoice":
                settings.LargeVoiceSource = new Uri(voiceFile.FileUrl);
                break;
            case "LoopVoice":
                settings.LoopVoiceSource = new Uri(voiceFile.FileUrl);
                break;
            case "OrderVoice":
                settings.OrderVoiceSource = new Uri(voiceFile.FileUrl);
                break;
            case "FailedVoice":
                settings.FailedVoiceSource = new Uri(voiceFile.FileUrl);
                break;
            case "CompletedVoice":
                settings.CompletedVoiceSource = new Uri(voiceFile.FileUrl);
                break;
            case "ManualVoice":
                settings.ManualVoiceSource = new Uri(voiceFile.FileUrl);
                ;
                break;
        }

        Console.WriteLine(settings.LargeVoiceSource);
    }

    private void SaveTemp()
    {
        tempSettings ??= VoiceSetting.DeepClone(settings);
    }

    public void PlayVoice(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var tag = btn.Tag.ToString();
        Uri url = tag switch
        {
            "LargeVoice" => settings.LargeVoiceSource,
            "LoopVoice" => settings.LoopVoiceSource,
            "OrderVoice" => settings.OrderVoiceSource,
            "FailedVoice" => settings.FailedVoiceSource,
            "CompletedVoice" => settings.CompletedVoiceSource,
            "ManualVoice" => settings.ManualVoiceSource,
            _ => null
        };

        if (url == null) return;

        var volume = (float)(TotalVolume.Value > 1
            ? TotalVolume.Value / 100f
            : float.Parse(TotalVolume.Value.ToString()));
        try
        {
            mediaPlayer.Open(url);
            mediaPlayer.Volume = volume;
            mediaPlayer.Play();
        }
        catch (Exception ex)
        {
            Growl.Warning(LangHelper.GetLocalizedString("AudioFileNotUploaded"));
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginList"));
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // 保存天数
            //settings.SaveTime = (int)SaveTime.Value;
            //大订单
            settings.LargeVoice = LargeVoice.IsChecked == true ? 1 : 0;
            settings.LargeNumber = (int)LargeNumber.Value;
            settings.LargeContent = LargeContent.Text;

            // 循环播放
            settings.LoopVoice = LoopVoice.IsChecked == true ? 1 : 0;
            settings.LoopSpacing = (int)LoopSpacing.Value;
            settings.LoopContent = LoopContent.Text;
            //订单来了
            settings.OrderVoice = OrderVoice.IsChecked == true ? 1 : 0;
            settings.OrderContent = OrderContent.Text;
            //打印失败
            settings.FailedVoice = FailedVoice.IsChecked == true ? 1 : 0;
            settings.FailedContent = FailedContent.Text;
            //打印完成
            settings.CompletedVoice = CompletedVoice.IsChecked == true ? 1 : 0;
            settings.CompletedContent = CompletedContent.Text;
            //远程人工
            settings.ManualVoice = ManualVoice.IsChecked == true ? 1 : 0;
            settings.ManualContent = ManualContent.Text;
            //总音量
            settings.TotalVolume = (int)TotalVolume.Value;


            var res = VoiceSetting.Insert(settings);
            if (res > 0)
            {
                tempSettings = null;
                Growl.Success(LangHelper.GetLocalizedString("SaveSuccessful"));
                //CreateLogSetting(settings.SaveTime);
            }
            else
            {
                Growl.Warning(LangHelper.GetLocalizedString("SaveErr"));
            }
        }
        catch (Exception ex)
        {
            log.Error("Confirm_Click", ex);
        }
    }

    //private void CreateLogSetting(int day)
    //{
    //    day = day < 0 ? 1 : day;
    //    var xmlConfig = new XmlConfig();
    //    xmlConfig.UpdateScan("CacheDay", day.ToString());
    //}

    private void UploadVoice(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var tag = button.Tag.ToString();
            var uploadVoiceDialog = new UploadVoiceDialog(tag, this);
            dialog = HandyControl.Controls.Dialog.Show(uploadVoiceDialog);

            uploadVoiceDialog.ChildWindowCancel += (sender1, e1) => { dialog.Close(); };
        }
    }
}

[Serializable]
public class VoiceSetting
{
    ///// <summary>
    /////     保存时间
    ///// </summary>
    //public int SaveTime { get; set; }


    public int LargeVoice { get; set; }
    public int LargeNumber { get; set; }
    public Uri LargeVoiceSource { get; set; } = new("pack://siteoforigin:,,,/resource/voice/LargeVoice.AAC");
    public string LargeContent { get; set; }

    public int LoopVoice { get; set; }
    public int LoopSpacing { get; set; }
    public Uri LoopVoiceSource { get; set; } = new("pack://siteoforigin:,,,/resource/voice/LoopVoice.AAC");

    public string LoopContent { get; set; }

    public int OrderVoice { get; set; }
    public Uri OrderVoiceSource { get; set; } = new("pack://siteoforigin:,,,/resource/voice/OrderVoice.AAC");
    public string OrderContent { get; set; }

    public int FailedVoice { get; set; }
    public Uri FailedVoiceSource { get; set; } = new("pack://siteoforigin:,,,/resource/voice/FailedVoice.AAC");

    public string FailedContent { get; set; }

    public int CompletedVoice { get; set; }
    public Uri CompletedVoiceSource { get; set; } = new("pack://siteoforigin:,,,/resource/voice/CompletedVoice.AAC");
    public string CompletedContent { get; set; }


    public int ManualVoice { get; set; }
    public Uri ManualVoiceSource { get; set; } = new("pack://siteoforigin:,,,/resource/voice/ManualVoice.AAC");

    public string ManualContent { get; set; }

    public int TotalVolume { get; set; }

    private static SettingService settingService = App.Container.Resolve<SettingService>();
    public static VoiceSetting Get()
    {
        var settings = settingService.Get("VoicePlugin");
        VoiceSetting voiceSetting;
        if (settings == null)
        {
            voiceSetting = new VoiceSetting();
            //voiceSetting.SaveTime = 7;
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

    public static int Insert(VoiceSetting voiceSetting)
    {
        var settings = settingService.Get("VoicePlugin") ?? new Settings();
        settings.Key = "VoicePlugin";
        settings.Value = JsonConvert.SerializeObject(voiceSetting);
        return settingService.Insert(settings);
    }

    public static T DeepClone<T>(T source)
    {
        using var ms = new MemoryStream();
        var formatter = new BinaryFormatter();
        formatter.Serialize(ms, source);
        ms.Position = 0;
        return (T)formatter.Deserialize(ms);
    }
}