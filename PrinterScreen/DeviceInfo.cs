using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace PrinterScreen
{
    internal class DeviceInfo
    {
        public string Id { get; set; }
        public string Sn { get; set; }
        public string AppId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }

        [JsonProperty("bind_status")] public int BindStatus { get; set; }

        [JsonProperty("run_status")] public int RunStatus { get; set; }

        [JsonProperty("run_status_text")] public string RunStatusText { get; set; }

        [JsonProperty("last_error_text")] public string LastErrorText { get; set; }

        [JsonProperty("error_text")] public string ErrorText { get; set; }

        public List<string> Capacity { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string OpenStart { get; set; }
        public string OpenEnd { get; set; }
        public List<string> Carousels { get; set; }
        [JsonProperty("windows_video")]
        public List<string> WindowsVideo { get; set; }
        public string Qr { get; set; }

        [JsonProperty("sales_qr")] public string SalesQr { get; set; }

        public string Pwd { get; set; }
        public string Qrcode { get; set; }

    }
}