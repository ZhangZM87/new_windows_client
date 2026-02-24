using Newtonsoft.Json;

namespace PrinterUtility.Mqtt;

public class JobNodeAppendPayload
{
    [JsonProperty("node_key")]
    public string NodeKey { get; set; }
    [JsonProperty("node_name")]
    public string NodeName { get; set; }
    [JsonProperty("device_id")]
    public string DeviceId { get; set; }
    [JsonProperty("cloud_job_id")]
    public string CloudJobId { get; set; }
    [JsonProperty("node_text")]
    public string NodeText { get; set; }
    [JsonProperty("ext")]
    public string Ext { get; set; }
}
