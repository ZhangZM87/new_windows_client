using Newtonsoft.Json;



namespace PrinterCommon.Models.Vo
{
    public class GetEventVo
    {
        [JsonProperty("data")]
        public object Data { get; set; }

        [JsonProperty("event")]
        public string Event { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }


    public class ScanEventData
    {
        [JsonProperty("adf")]
        public string Adf { get; set; }

        [JsonProperty("box_id")]
        public object BoxId { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("dpi")]
        public int Dpi { get; set; }

        [JsonProperty("error_text")]
        public object ErrorText { get; set; }

        [JsonProperty("filePath")]
        public string FilePath { get; set; }

        [JsonProperty("filetype")]
        public string FileType { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("job_id")]
        public long JobId { get; set; }

        [JsonProperty("scan")]
        public string Scan { get; set; }

        [JsonProperty("scan_id")]
        public string ScanId { get; set; }
        [JsonProperty("scan_type")]
        public string ScanType { get; set; }

        [JsonProperty("scan_url")]
        public string ScanUrl { get; set; }

        [JsonProperty("sn")]
        public object Sn { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("storage_path")]
        public object StoragePath { get; set; }

        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }
}
