using Newtonsoft.Json;

namespace PrinterUtility.Mqtt;

public class DefaultPayload<T>(T data) : Payload<T>(data)
{
    [JsonProperty("sn")]
    public string Sn { get; set; }
    [JsonProperty("url")]
    public string Url { get; set; }

    [JsonProperty("topic")]
    public string Topic { get; set; }
}