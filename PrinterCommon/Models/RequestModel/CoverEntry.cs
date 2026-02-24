
using System.Collections.Generic;
using Newtonsoft.Json;

namespace PrinterCommon.Models.RequestModel;

public class CoverEntryItems
{
    [JsonProperty("items")]
    public List<CoverEntry> Items { get; set; }
}


public class CoverEntry
{
    [JsonProperty("id")]
    public string Id { get; set; }

    //[JsonProperty("app_id")]
    //public string AppId { get; set; }

    //[JsonProperty("agency_id")]
    //public string AgencyId { get; set; }

    //[JsonProperty("shop_id")]
    //public string ShopId { get; set; }

    //[JsonProperty("category_one")]
    //public string CategoryOne { get; set; }

    //[JsonProperty("category_two")]
    //public string CategoryTwo { get; set; }

    //[JsonProperty("document_id")]
    //public string DocumentId { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("path")]
    public string Path { get; set; }

    [JsonProperty("weight")]
    public int Weight { get; set; }

    //[JsonProperty("user_recharge_id")]
    //public string UserRechargeId { get; set; }

    //[JsonProperty("created_at")]
    //public string CreatedAt { get; set; }

    //[JsonProperty("updated_at")]
    //public string UpdatedAt { get; set; }

    //[JsonProperty("cover_id")]
    //public string CoverId { get; set; }

    //[JsonProperty("cover_name")]
    //public string CoverName { get; set; }

    [JsonProperty("cover_path")]
    public string CoverPath { get; set; }

}