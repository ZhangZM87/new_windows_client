using Newtonsoft.Json;

namespace PrinterCommon.Models.Vo;

public class DownLoadQrVo
{
    [JsonProperty("image")]
    public string Image { get; set; }
}
