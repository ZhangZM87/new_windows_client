



using Newtonsoft.Json;

namespace PrinterCommon.Models;

public class VideoFileInfo
{
    [JsonProperty("origin_name")]
    public string OriginName { get; set; }
    [JsonProperty("object_name")]
    public string ObjectName { get; set; }
    [JsonProperty("mime_type")]
    public string MimeType { get; set; }
    [JsonProperty("storage_path")]
    public string StoragePath { get; set; }
    [JsonProperty("path")]
    public string Path { get; set; }
    [JsonProperty("suffix")]
    public string Suffix { get; set; }
    [JsonProperty("size_byte")]
    public int SizeByte { get; set; }
    [JsonProperty("size_info")]
    public string SizeInfo { get; set; }
    [JsonProperty("url")]
    public string Url { get; set; }
}
