using System.Collections.Generic;

namespace PrinterCommon.Models.Dto;

/// <summary>
///     订单，U盘
/// </summary>
public struct Order
{
    public string order_id;
    public string productKey;
    public string image;
    public string title;
    public string[] capacity;
    public double amount;
    public int number;
    public int copies;
    public int start_page;
    public int end_page;
    public double order_amount;
    public string device_id;
    public string product_id;
    public string source;
    public List<int> pages;
    public List<int> file_ids;

    public string card_num;
}