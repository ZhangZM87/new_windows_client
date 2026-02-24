using Newtonsoft.Json;

namespace PrinterCommon.Models.DbModel;

public class JobsStatus
{
    [JsonProperty("job_id")] public string JobId { get; set; }

    [JsonProperty("status")] public string Status { get; set; }

    [JsonProperty("msg")] public string Msg { get; set; }
}