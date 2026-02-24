using Newtonsoft.Json;

namespace PrinterCommon.Models.Vo;

public class CropEnhanceResultVo
{
    [JsonProperty("url")]
    public string Url { get; set; }

    //[JsonProperty("path")]
    //public string Path { get; set; }

    //[JsonProperty("storage")]
    //public string Storage { get; set; }

    //[JsonProperty("file_type")]
    //public string FileType { get; set; }

    //[JsonProperty("position")]
    //public int[] Position { get; set; }

    //[JsonProperty("angle")]
    //public int Angle { get; set; }

    //[JsonProperty("id")]
    //public int Id { get; set; }
}