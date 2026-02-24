using Newtonsoft.Json;

namespace PrinterCommon.Models.Vo;

public class PayAfter
{
    public string Id { get; set; }
    public string Image { get; set; }
    public double Amount { get; set; }
}

public class IsPay
{
    [JsonProperty("pay_status")] public int PayStatus { get; set; }
}

public class IsDetail
{
    public int Copies { get; set; }
    public int Number { get; set; }

    [JsonProperty("order_number")] public string OrderNumber { get; set; }

    public string Amount { get; set; }

    [JsonProperty("capacity_text")] public string CapacityText { get; set; }

    [JsonProperty("print_status")] public int PrintStatus { get; set; }
}