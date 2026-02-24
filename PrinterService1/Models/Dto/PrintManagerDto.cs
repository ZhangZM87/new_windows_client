using Newtonsoft.Json;

namespace PrinterService.Models.Dto
{
    internal class PrintManagerDto
    {
        [JsonProperty("device_id")]
        public long DeviceId { get; set; }
        [JsonProperty("command")]
        public string Command { get; set; }
    }
}
