using System;
using Newtonsoft.Json;

namespace PrinterCommon.Models.DbModel;

public class DeviceCode
{
    public long Id { get; set; }

    [JsonProperty("app_id")] public long? AppId { get; set; }

    [JsonProperty("device_id")] public long? DeviceId { get; set; }

    public string Code { get; set; }
    public string Qr { get; set; }
    public int? Day { get; set; }

    [JsonProperty("use_date")] public DateTime? UseDate { get; set; }

    [JsonProperty("past_date")] public DateTime? PastDate { get; set; }

    public byte Status { get; set; }
}