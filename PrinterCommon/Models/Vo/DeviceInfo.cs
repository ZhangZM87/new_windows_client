using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PrinterCommon.Models.DbModel;

namespace PrinterCommon.Models.Vo;

public class DeviceInfo
{
    public string Id { get; set; }
    public string Sn { get; set; }
    public string AppId { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }

    [JsonProperty("device_config")]
    public DeviceConfig DeviceConfig { get; set; }

    [JsonProperty("bind_status")]
    public int BindStatus { get; set; }

    [JsonProperty("run_status")]
    public int RunStatus { get; set; }

    [JsonProperty("run_status_text")]
    public string RunStatusText { get; set; }

    [JsonProperty("last_error_text")]
    public string LastErrorText { get; set; }

    [JsonProperty("error_text")]
    public string ErrorText { get; set; }

    public List<string> Capacity { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string OpenStart { get; set; }
    public string OpenEnd { get; set; }
    public List<string> Carousels { get; set; }
    public string Qr { get; set; }

    [JsonProperty("sales_qr")]
    public string SalesQr { get; set; }

    [JsonProperty("device_active")]
    public bool DeviceActive { get; set; }

    [JsonProperty("read_active")]
    public bool ReadActive { get; set; }

    [JsonProperty("device_qrcode")]
    public string DeviceQrcode { get; set; }

    public string Qrcode { get; set; }

    [JsonProperty("windows_show_image")]
    public string WindowsShowImage { get; set; }

    public string ConcatenateProperties()
    {
        // 将属性拼接成一个字符串
        return $"Id: {Id}, Sn: {Sn}, AppId: {AppId}, Name: {Name}, "
            + $"BindStatus: {BindStatus}, RunStatus: {RunStatus}, "
            + $"RunStatusText: {RunStatusText}, ErrorText: {ErrorText}, "
            + $"Capacity: {JsonConvert.SerializeObject(Capacity)}, UpdatedAt: {UpdatedAt}, "
            + $"OpenStart: {OpenStart}, OpenEnd: {OpenEnd}, "
            + $"Carousels: {Carousels}, Qr: {Qr}";
    }
}
