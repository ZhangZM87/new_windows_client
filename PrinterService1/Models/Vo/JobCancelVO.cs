using Newtonsoft.Json;
using System.Collections.Generic;

namespace PrinterService.Models.Vo;

internal class JobCancelVO
{
    [JsonProperty("job_ids")]
    public List<string> JobIds { get; set; }
    [JsonProperty("msg")]
    public string Msg { get; set; }
}
