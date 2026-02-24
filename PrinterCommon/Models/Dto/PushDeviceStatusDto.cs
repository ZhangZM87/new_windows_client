using Newtonsoft.Json;

namespace PrinterCommon.Models.Dto
{
    public class PushDeviceStatusDto
    {
        //[JsonProperty("device_id")]
        //public long DeviceId { get; set; }

        [JsonProperty("name")]
        public string PrinterName { get; set; }

        //[JsonProperty("DeviceName")]
        //public string DeviceName { get; set; }

        //[JsonProperty("fail_status")]
        //public string FailStatus { get; set; }

        [JsonProperty("printer_status")]
        public int PrinterStatus { get; set; }

        //[JsonProperty("error_msg")]
        //public string ErrorMsg { get; set; }

        [JsonProperty("is_toner_low")]
        public int IsTonerLow { get; set; }

        //[JsonProperty("is_bidi_enabled")]
        //public int IsBidiEnabled { get; set; }

        [JsonProperty("is_door_opened")]
        public int IsDoorOpened { get; set; }

        [JsonProperty("is_in_error")]
        public int IsInError { get; set; }

        [JsonProperty("is_io_active")]
        public int IsIoActive { get; set; }

        [JsonProperty("is_cover_open")]
        public int IsCoverOpen { get; set; }

        [JsonProperty("is_out_of_paper")]
        public int IsOutOfPaper { get; set; }

        [JsonProperty("is_offline")]
        public int IsOffline { get; set; }

        [JsonProperty("is_paper_jammed")]
        public int IsPaperJammed { get; set; }

        [JsonProperty("is_paused")]
        public int IsPaused { get; set; }

        [JsonProperty("is_warming_up")]
        public int IsWarmingUp { get; set; }

        [JsonProperty("is_manual_feed_required")]
        public int IsManualFeedRequired { get; set; }

        [JsonProperty("is_server_unknown")]
        public int IsServerUnknown { get; set; }

        [JsonProperty("is_weaning")]
        public int IsWeaning { get; set; }

    }
}
