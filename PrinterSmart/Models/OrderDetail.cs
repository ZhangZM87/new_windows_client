using System.Collections.Generic;
using Newtonsoft.Json;

namespace PrinterSmart.Models;

public class OrderDetail
{
    [JsonProperty("order_number")] public string OrderNumber { get; set; }

    public double Amount { get; set; }

    [JsonProperty("order_amount")] public double OrderAmount { get; set; }

    [JsonProperty("print_status")] public int PrintStatus { get; set; }

    [JsonProperty("pay_status")] public int PayStatus { get; set; }

    [JsonProperty("pay_date")] public string PayDate { get; set; }

    public List<int> Pages { get; set; }
}