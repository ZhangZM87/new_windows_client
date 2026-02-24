using System;
using FreeSql.DataAnnotations;
using Newtonsoft.Json;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "PrintJobs")]
[Database("Printer")]
public class PrintJobs : BaseEntity<string>
{
    [Column(IsPrimary = true, IsIdentity = true)]
    public override string Id { get; set; }

    /// <summary>
    ///     订单号
    /// </summary>
    public string OrderNo { get; set; }
    [Column(IsNullable = false)]
    public int JobId { get; set; }
    [Column(IsNullable = true)] public bool? Sync { get; set; }

    [JsonProperty("device_id")] public long DeviceId { get; set; }

    [JsonProperty("file_path")] public string FilePath { get; set; }

    [JsonProperty("file_url")] public string FileUrl { get; set; }

    public string LocalPath { get; set; }

    [JsonProperty("device_name")] public string DeviceName { get; set; }

    [JsonProperty("job_setting")] public JobSetting JobSetting { get; set; }

    public string Result { get; set; }

    [Column(Name = "JobSettings", DbType = "TEXT", CanUpdate = false)]
    public string JobSettingJson
    {
        get => JsonConvert.SerializeObject(JobSetting);
        set => JobSetting = string.IsNullOrEmpty(value) ? null : JsonConvert.DeserializeObject<JobSetting>(value);
    }


    public byte Status { get; set; }

    [Column(IsNullable = true)]
    public TaskStatus TaskStatus { get; set; }

    public int? Num { get; set; }


    [JsonProperty("status_text")] public string StatusText { get; set; }

    //[JsonProperty("submit_job_date")]
    //[Column(IsNullable = true)]

    //public DateTime? SubmitJobDate { get; set; }

    /// <summary>
    ///     打印份数
    /// </summary>
    public int? Copies { get; set; }

    /// <summary>
    ///     已打印份数
    /// </summary>
    public int PrintedCopies { get; set; }

    /// <summary>
    ///     总页数
    /// </summary>
    [Column(IsNullable = true)]
    public int TotalPages { get; set; }


    /// <summary>
    ///     已打印页数
    /// </summary>
    public int PrintedPages { get; set; }

    /// <summary>
    ///     说明
    /// </summary>
    [Column(IsNullable = true)]
    public string Information { get; set; }

    public DateTime? UploadDate { get; set; }

    [JsonProperty("job_task_date")] public DateTime? JobTaskDate { get; set; }

    public DateTime? CallbackDate { get; set; }
    public string ErrorMsg { get; set; }
    public byte? BoxType { get; set; }
    public long? BoxId { get; set; }
}

[Serializable]
public class JobSetting
{
    public string Bin { get; set; }
    public string Paper { get; set; }
    public string Duplex { get; set; }
    public string LayoutType { get; set; }
    public string Source { get; set; }

    [JsonProperty("media_type")] public string MediaType { get; set; }

    [JsonProperty("default_setting")] public bool DefaultSetting { get; set; }

    [JsonProperty("page_range")] public string PageRange { get; set; }

    public string OutputColor { get; set; }
    public string IsSound { get; set; }

    [JsonProperty("print_copies_number")] public string PrintCopiesNumber { get; set; }

    [JsonProperty("Extend")]
    public Extend Extend { get; set; }

    public string Type { get; set; }
}

public class Extend
{
    /// <summary>
    /// 订单号
    /// </summary>
    [JsonProperty("OrderNumber")] public string OrderNumber { get; set; }
    /// <summary>
    /// 微调证件照尺寸
    /// </summary>
    [JsonProperty("FineTuningIdPhoto")] public string FineTuningIdPhoto { get; set; }
}