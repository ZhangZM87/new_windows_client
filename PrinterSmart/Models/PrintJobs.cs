using Newtonsoft.Json;
using PrinterCommon.Models.DbModel;

namespace PrinterSmart.Models;

public class PrintJobs
{
    public string Id { get; set; }

    [JsonProperty("device_id")] public string DeviceId { get; set; }

    [JsonProperty("file_path")] public string FilePath { get; set; }

    [JsonProperty("url_file")] public string FileUrl { get; set; }

    public string LocalPath { get; set; }

    [JsonProperty("device_name")] public string DeviceName { get; set; }

    public int? Copies { get; set; }
    public byte Status { get; set; }
    public TaskStatus TaskStatus { get; set; } = TaskStatus.None;
    public int Num { get; set; }
    public string ErrorMsg { get; set; }
    public byte? BoxType { get; set; }
    public long? BoxId { get; set; }
    public byte? IsDeleted { get; set; }
}