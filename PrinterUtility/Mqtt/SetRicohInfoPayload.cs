using Newtonsoft.Json;
using PrinterCommon.Models.Dto;
using System.Collections.Generic;

namespace PrinterUtility.Mqtt
{
    public class SetRicohInfoPayload
    {
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("printer")]
        public ICollection<PushDeviceStatusDto> Printer { get; set; }
    }
}
