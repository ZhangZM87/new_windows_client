using System.Collections.Generic;

namespace PrinterCommon.Models.DbModel;

public class DeviceInfo
{
    public string id { get; set; }
    public string sn { get; set; }
    public string app_id { get; set; }
    public string name { get; set; }
    public string open_start { get; set; }
    public string open_end { get; set; }
    public string device_qrcode { get; set; }
    public int device_type { get; set; }
    public string banner { get; set; }
    public string notice { get; set; }
    public string app_name { get; set; }
    public double service_fee { get; set; }
    public string ad_images { get; set; }
}

public class Price
{
    public CopyPaper copy_paper { get; set; }
    public Photo photo { get; set; }
}

public class CopyPaper
{
    public List<PriceConfig> a4_black_one { get; set; }
    public List<PriceConfig> a4_black_double { get; set; }
    public List<PriceConfig> a4_color_one { get; set; }
    public List<PriceConfig> a4_color_double { get; set; }
    public List<PriceConfig> a3_black_one { get; set; }
    public List<PriceConfig> a3_black_double { get; set; }
    public List<PriceConfig> a3_color_one { get; set; }
    public List<PriceConfig> a3_color_double { get; set; }
}

public class Photo
{
    public List<PriceConfig> FiveInches { get; set; }
    public List<PriceConfig> SixInches { get; set; }
}

public class PriceConfig
{
    public double price { get; set; }
    public int number { get; set; }
    public string product_id { get; set; }
}

public class DeviceRoot
{
    public DeviceInfo device { get; set; }
    public Price price { get; set; }
}