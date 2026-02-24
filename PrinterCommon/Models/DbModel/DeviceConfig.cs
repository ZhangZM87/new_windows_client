using System.Collections.Generic;
using Newtonsoft.Json;
using PrinterCommon.Converters.JsonConverters;

namespace PrinterCommon.Models.DbModel;

public class DeviceConfig
{
    [JsonProperty("sn")]
    public string Sn { get; set; }

    [JsonProperty("capacity")]
    public List<string> Capacity { get; set; }

    [JsonProperty("fail_status")] public List<string> FailStatus { get; set; }

    [JsonProperty("print_setup")] public object PrintSetup { get; set; }

    [JsonProperty("printer_name")] public string PrinterName { get; set; }

    [JsonProperty("virtual_driver")] public bool VirtualDriver { get; set; }

    [JsonProperty("printer_bin_setting")] public PrinterBinSetting PrinterBinSetting { get; set; }

    [JsonProperty("printer_virtual")] public List<PrinterVirtual> PrinterVirtual { get; set; }

    /// <summary>
    /// 是否维护
    /// </summary>
    [JsonProperty("is_defend")]
    public bool IsDefend { get; set; }

    /// <summary>
    /// 是否免费设备 todo test
    /// </summary>
    [JsonProperty("switch_free_print")]
    [JsonConverter(typeof(IntToBoolConverter))]
    public bool SwitchFreePrint { get; set; }

    [JsonProperty("seven_print_switch")]
    [JsonConverter(typeof(IntToBoolConverter))]
    public bool SeventPrintSwitch { get; set; }
    /// <summary>
    ///     windows 密码
    /// </summary>
    [JsonProperty("windows_version")]
    public string WindowVersion { get; set; }
}

public class PrinterConfig
{
    [JsonProperty("bin")]
    public string Bin { get; set; }
    [JsonProperty("paper")]
    public string Paper { get; set; }
    [JsonProperty("media_type")]
    public string MediaType { get; set; }
    [JsonProperty("default_setting")]
    public bool DefaultSetting { get; set; }
}

public class PrinterBinSetting
{
    public PrinterConfig A3 { get; set; }

    public PrinterConfig A4 { get; set; }
    [JsonProperty("image")]
    public PrinterConfig Image { get; set; }
    [JsonProperty("siximage")]
    public PrinterConfig SeventImage { get; set; }

    [JsonProperty("B5")]
    public PrinterConfig B5 { get; set; }
}

public class PrintSetup
{
    [JsonProperty("bin_config")]
    public List<object> BinConfig { get; set; }
    [JsonProperty("print_task_config")]
    public List<object> PrintTaskConfig { get; set; }
}

public class PrinterVirtual
{
    [JsonProperty("printer_name")]
    public string PrinterName { get; set; }
    [JsonProperty("capacity")]
    public List<string> Capacity { get; set; }
}