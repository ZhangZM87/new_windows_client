namespace PrinterService.Models;

internal class VoiceSetting
{
    public string CompletedVoiceSource = "pack://siteoforigin:,,,/resource/voice/CompletedVoice.AAC";
    public string FailedVoiceSource = "pack://siteoforigin:,,,/resource/voice/FailedVoice.AAC";
    public string LargeVoiceSource = "pack://siteoforigin:,,,/resource/voice/LargeVoice.AAC";
    public string LoopVoiceSource = "pack://siteoforigin:,,,/resource/voice/LoopVoice.AAC";
    public string ManualVoiceSource = "pack://siteoforigin:,,,/resource/voice/ManualVoice.AAC";
    public string OrderVoiceSource = "pack://siteoforigin:,,,/resource/voice/OrderVoice.AAC";
    public int SaveTime { get; set; }

    public int LargeVoice { get; set; }
    public int LargeNumber { get; set; }

    public int LoopVoice { get; set; }
    public int LoopSpacing { get; set; }

    public int OrderVoice { get; set; }

    public int FailedVoice { get; set; }

    public int CompletedVoice { get; set; }

    public int ManualVoice { get; set; }

    public int TotalVolume { get; set; }
}