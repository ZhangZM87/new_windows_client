using Newtonsoft.Json;
using System.Collections.Generic;
using PrinterCommon.Models.Dto;

namespace PrinterUtility.Mqtt
{
    public class PushStatusPayload
    {
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("printer")]

        public ICollection<PushDeviceStatusDto> Printer { get; set; }
    }
}
