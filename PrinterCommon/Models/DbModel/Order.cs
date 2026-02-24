using System;
using Newtonsoft.Json;

namespace PrinterCommon.Models.DbModel;

public class Order
{
    public long Id { get; set; }
    //public long UserId { get; set; }

    [JsonProperty("device_id")] public long DeviceId { get; set; }

    public Device Device { get; set; }
    //public long UserCouponId { get; set; }
    //public long VoucherId { get; set; }
    //public long AppId { get; set; }
    //public long AgencyId { get; set; }
    //public long ShopId { get; set; }

    [JsonProperty("order_number")] public string OrderNumber { get; set; }

    public long ProductId { get; set; }
    public long ClassifyId { get; set; }
    public Classify Classify { get; set; }
    public string Title { get; set; }

    public int Number { get; set; }
    //public string Pages { get; set; }
    //public string PrintPage { get; set; }

    [JsonProperty("order_amount")] public decimal OrderAmount { get; set; }

    public decimal Discounts { get; set; }
    public decimal Amount { get; set; }
    public decimal AppExpense { get; set; }
    public int PayStatus { get; set; }

    [JsonProperty("print_status_text")] public string PrintStatusText { get; set; }

    [JsonProperty("print_status")] public int PrintStatus { get; set; }

    [JsonProperty("capacity_text")] public string CapacityText { get; set; }

    public DateTime? PayDate { get; set; }

    [JsonProperty("print_success_date")] public DateTime? PrintSuccessDate { get; set; }

    public DateTime? PrintSubmitDate { get; set; }

    public DateTime? FinishDate { get; set; }
    // public string Capacity { get; set; }
    // public long CreatedBy { get; set; }
    //public long UpdatedBy { get; set; }

    [JsonProperty("created_at")] public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    //public DateTime? DeletedAt { get; set; }
    public int Status { get; set; }

    [JsonProperty("refund_status")] public int RefundStatus { get; set; }

    //public string RefundStatusText => RefundStatus == 1 ? "已退款" : "未退款";

    //public string ApiData { get; set; }
    public int Copies { get; set; }

    //public int IsSettle { get; set; }
    //public DateTime? SettleDate { get; set; }
    //public decimal? SettleAmount { get; set; }
    //public string IdentificatioPhoto { get; set; }
    //public int? PayType { get; set; }
    // public int ApiDecNumber { get; set; }
    //public decimal ShopRatio { get; set; }
    //public decimal AgentRatio { get; set; }
    // public int IsDoc { get; set; }
    //public string PayPlatformNumber { get; set; }
    // public string WechatNumber { get; set; }
    public int? PagesCount { get; set; }
}

public class Classify
{
    public long Id { get; set; }

    public string Name { get; set; }
}