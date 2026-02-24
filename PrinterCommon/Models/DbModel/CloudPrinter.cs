using System;
using System.Collections.Generic;
using FreeSql.DataAnnotations;
using Newtonsoft.Json;
using PrinterCommon.Attributes;
using PrinterCommon.Enum;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "CloudPrinter")]
[Database("Printer")]
public class CloudPrinter : BaseEntity<int>, IEquatable<CloudPrinter>
{
    [Column(IsNullable = true)]
    public override int Id { get; set; }

    [JsonProperty("sn")]
    public string DeviceSN { get; set; }

    [Column(IsPrimary = true)]
    [JsonProperty("device_id")]
    public long DeviceId { get; set; }

    [JsonProperty("enable")]
    [Column(IsNullable = true)]
    public int Enable { get; set; }

    [JsonProperty("name")] public string PrinterName { get; set; }
    public string DeviceName { get; set; }

    [JsonProperty("page_size")]
    public List<string> PageSize { get; set; }

    [JsonProperty("media_type")]
    public List<string> MediaType { get; set; }

    [JsonProperty("bins")]
    public List<string> Bins { get; set; }

    [JsonProperty("fail_status")]
    [Column(DbType = "TEXT")]
    public string FailStatus { get; set; }

    [JsonProperty("printer_status")]
    [Column(IsNullable = true)]
    public int PrinterStatus { get; set; }

    [JsonProperty("error_msg")]
    public string ErrorMsg { get; set; }

    /// <summary>
    /// 碳粉不足
    /// </summary>
    [JsonProperty("is_toner_low")]
    [Column(IsNullable = true)]
    public int IsTonerLow { get; set; }

    [JsonProperty("is_bidi_enabled")]
    [Column(IsNullable = true)]
    public int IsBidiEnabled { get; set; }

    [JsonProperty("is_door_opened")]
    [Column(IsNullable = true)]
    public int IsDoorOpened { get; set; }

    [JsonProperty("is_in_error")]
    [Column(IsNullable = true)]
    public int IsInError { get; set; }

    [JsonProperty("is_io_active")]
    [Column(IsNullable = true)]
    public int IsIoActive { get; set; }

    /// <summary>
    /// 机盖打开
    /// </summary>
    [JsonProperty("is_cover_open")]
    [Column(IsNullable = true)]
    public int IsCoverOpen { get; set; }

    /// <summary>
    /// 打印机缺纸
    /// </summary>
    [JsonProperty("is_out_of_paper")]
    [Column(IsNullable = true)]
    public int IsOutOfPaper { get; set; }

    [JsonProperty("is_offline")]
    [Column(IsNullable = true)]
    public int IsOffline { get; set; }

    /// <summary>
    /// 打印机卡纸
    /// </summary>
    [JsonProperty("is_paper_jammed")]
    [Column(IsNullable = true)]
    public int IsPaperJammed { get; set; }

    [JsonProperty("is_paused")]
    [Column(IsNullable = true)]
    public int IsPaused { get; set; }

    /// <summary>
    /// 打印机忙
    /// </summary>
    [JsonProperty("is_warming_up")]
    [Column(IsNullable = true)]
    public int IsWarmingUp { get; set; }

    [JsonProperty("Is_manual_feed_required")]
    [Column(IsNullable = true)]
    public int IsManualFeedRequired { get; set; }

    /// <summary>
    ///     打印机别名
    /// </summary>
    public string Description { get; set; }

    //public DateTime? LastStatusTime { get; set; }

    [JsonProperty("is_server_unknown")]
    [Column(IsNullable = true)]
    public int IsServerUnknown { get; set; }

    /// <summary>
    ///     是否脱机
    /// </summary>
    [JsonProperty("is_weaning")]
    [Column(IsNullable = true)]
    public int IsWeaning { get; set; }

    [Column(Name = "MibEnable", DbType = "INTEGER default 0", IsNullable = true)]
    public int MibEnable { get; set; }

    /// <summary>
    /// 打印机驱动
    /// </summary>
    public PrinterDriver PrinterDriver { get; set; }
    [Column(Name = "failover_printer")]
    public string FailoverPrinter { get; set; }
    [Column(Name = "enable_failover_printer")]
    public bool EnableFailoverPrinter { get; set; }
    [Column(Name = "enable_device_status_recovery")]
    public bool EnableDeviceStatusRecovery { get; set; }


    [Column(Name = "Ip")]
    public string Ip { get; set; }


    public bool Equals(CloudPrinter other)
    {
        if (other is null)
            return false;
        if (ReferenceEquals(this, other))
            return true;
        return Id == other.Id
               && DeviceSN == other.DeviceSN
               && DeviceId == other.DeviceId
               && Enable == other.Enable
               && PrinterName == other.PrinterName
               //&& Equals(PageSize, other.PageSize)
               //&& Equals(MediaType, other.MediaType)
               //&& Equals(Bins, other.Bins)
               && FailStatus == other.FailStatus
               && PrinterStatus == other.PrinterStatus
               && ErrorMsg == other.ErrorMsg
               && IsTonerLow == other.IsTonerLow
               && IsBidiEnabled == other.IsBidiEnabled
               && IsDoorOpened == other.IsDoorOpened
               && IsInError == other.IsInError
               && IsIoActive == other.IsIoActive
               && IsCoverOpen == other.IsCoverOpen
               && IsOutOfPaper == other.IsOutOfPaper
               && IsOffline == other.IsOffline
               && IsPaperJammed == other.IsPaperJammed
               && IsPaused == other.IsPaused
               && IsWarmingUp == other.IsWarmingUp
               && IsManualFeedRequired == other.IsManualFeedRequired
               && Description == other.Description
               //&& Nullable.Equals(LastStatusTime, other.LastStatusTime)
               && IsServerUnknown == other.IsServerUnknown
               && IsWeaning == other.IsWeaning
               && MibEnable == other.MibEnable
               && PrinterDriver == other.PrinterDriver;
    }
}