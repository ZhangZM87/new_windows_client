using Newtonsoft.Json;

namespace PrinterUtility.Mqtt;

public class Payload<T>(T data)
{
    [JsonProperty("data")]
    public T Data { get; set; } = data;
}