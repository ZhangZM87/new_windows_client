using System;
using Newtonsoft.Json;
using PrinterCommon.Enum;

namespace PrinterCommon.Models.DbModel;

public class Device
{
    public long Id { get; set; }
    public string Sn { get; set; }
    public long? AppId { get; set; }
    public long AgencyId { get; set; }
    public long ShopId { get; set; }
    public long DeviceConfigId { get; set; }
    public long? DeviceErrorId { get; set; }
    public string Name { get; set; }

    /// <summary>
    ///     '多设备类型:1=普通多设备,2=电脑计费桌面端',
    /// </summary>
    [JsonProperty("device_merge_type")]
    public string DeviceMergeType { get; set; }

    /// <summary>
    ///     '设备类型:1=普通设备,2=合并设备',
    /// </summary>
    [JsonProperty("device_type")]
    public string DeviceType { get; set; }

    [JsonProperty("device_config")] public DeviceConfig DeviceConfig { get; set; }

    public string PrinterName { get; set; }
    public int BindStatus { get; set; }
    public int RunStatus { get; set; }
    public DateTime? BindDate { get; set; }
    public int Province { get; set; }
    public int City { get; set; }
    public int Area { get; set; }
    public string Address { get; set; }
    public string Remark { get; set; }
    public decimal ShopRatio { get; set; }
    public decimal AgentRatio { get; set; }
    public string Img { get; set; }
    public string Longitude { get; set; }
    public string Latitude { get; set; }
    public long? CreatedBy { get; set; }
    public long? UpdatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    //public DateTime? UpdatedAt { get; set; }
    //public DateTime? DeletedAt { get; set; }
    public TimeSpan OpenStart { get; set; }
    public TimeSpan OpenEnd { get; set; }

    [JsonProperty("last_error_text")] public string LastErrorText { get; set; }
    //public DateTime? ErrorDate { get; set; }

    [JsonProperty("device_qrcode")] public string DeviceQrCode { get; set; }

    [JsonProperty("run_status_text")] public string RunStatusText { get; set; }

    [JsonProperty("active_status")] public int ActiveStatus { get; set; }

    [JsonProperty("feeder_status")] public int FeederStatus { get; set; }

    //public bool IsEdit { get; set; }
    //public bool IsShopReprint { get; set; }
    //public bool IsAgencyReprint { get; set; }
    public DateTime? SendErrorMsgDate { get; set; }
}