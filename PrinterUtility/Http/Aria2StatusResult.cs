using Newtonsoft.Json;

namespace PrinterUtility.Http
{
    public class Aria2StatusResult
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("jsonrpc")]
        public string JsonRpc { get; set; }

        [JsonProperty("result")]
        public Result Result { get; set; }
    }

    public class Result
    {
        //[JsonProperty("bitfield")]
        //public string Bitfield { get; set; }

        [JsonProperty("completedLength")]
        public string CompletedLength { get; set; }

        //[JsonProperty("connections")]
        //public string Connections { get; set; }

        [JsonProperty("dir")]
        public string Dir { get; set; }

        [JsonProperty("downloadSpeed")]
        public int DownloadSpeed { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("files")]
        public Aria2File[] Files { get; set; }

        //[JsonProperty("gid")]
        //public string Gid { get; set; }

        //[JsonProperty("numPieces")]
        //public string NumPieces { get; set; }

        //[JsonProperty("pieceLength")]
        //public string PieceLength { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("totalLength")]
        public string TotalLength { get; set; }

        //[JsonProperty("uploadLength")]
        //public string UploadLength { get; set; }

        //[JsonProperty("uploadSpeed")]
        //public string UploadSpeed { get; set; }
    }

    public class Aria2File
    {
        //[JsonProperty("completedLength")]
        //public string CompletedLength { get; set; }

        //[JsonProperty("index")]
        //public string Index { get; set; }

        //[JsonProperty("length")]
        //public string Length { get; set; }

        [JsonProperty("path")]
        public string Path { get; set; }

        //[JsonProperty("selected")]
        //public string Selected { get; set; }

        //[JsonProperty("uris")]
        //public Aria2Uri[] Uris { get; set; }
    }

    public class Aria2Uri
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("uri")]
        public string UriValue { get; set; }
    }
}
