using Newtonsoft.Json;

namespace PrinterCommon.Models.Vo;

//public class CampusPass
//{
//    [JsonProperty("data")]
//    public CategoryArr[] Data { get; set; }
//}

public class CategoryArr
{
    [JsonProperty("id")]
    public string Id { get; set; }

    //[JsonProperty("app_id")]
    //public string AppId { get; set; }

    //[JsonProperty("agency_id")]
    //public string AgencyId { get; set; }

    //[JsonProperty("shop_id")]
    //public string ShopId { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("type")]
    public int Type { get; set; }

    [JsonProperty("weight")]
    public int Weight { get; set; }

    [JsonProperty("children")]
    public CategoryArr[] Children { get; set; }

    //[JsonProperty("created_at")]
    //public string CreatedAt { get; set; }

    //[JsonProperty("updated_at")]
    //public string UpdatedAt { get; set; }
}

