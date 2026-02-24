using Newtonsoft.Json;

namespace PrinterUtility.Http
{
    public class Aria2Result
    {
        [JsonProperty("id")]
        public string Id { get; set;  }
        [JsonProperty("jsonrpc")]
        public string JsonRpc { get; set;  }
        [JsonProperty("result")]
        public string Result { get; set;  }
    }
}
