using Newtonsoft.Json;
using System.Collections.Generic;

namespace PrinterCommon.Models.Dto
{
    public class ScanDeviceDto
    {
        [JsonProperty("sn")]
        public string Sn { get; set; }
        [JsonProperty("scanDevice")]
        public List<DeviceDto> ScanDevice { get; set; }
    }

    public class DeviceDto
    {
        [JsonProperty("ext")]
        public string Ext { get; set; }
        [JsonProperty("scan")]
        public string Scan { get; set; }
        [JsonProperty("url")]
        public string Url { get; set; }
    }

}
