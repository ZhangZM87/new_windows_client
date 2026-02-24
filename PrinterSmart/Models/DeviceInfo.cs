using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterSmart.Properties;

namespace PrinterSmart.Models;

public class DeviceInfo
{
    private static readonly ILog log = LogManager.GetLogger(typeof(DeviceInfo));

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

    public static async Task<DeviceInfo> GetDeviceInfo()
    {
        var url = "/api/windows/snDevice";
        var postData = new { sn = Settings.Default.DeviceSn }; // 替换为实际的POST数据对象
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<DeviceRoot>>(url, postData);
            if (result is { data: not null, code: 200 })
            {
                var deviceRoot = result.data;
                Settings.Default.DeviceInfo = JsonConvert.SerializeObject(deviceRoot.device);
                Settings.Default.PriceConfig = JsonConvert.SerializeObject(deviceRoot.price);
                Settings.Default.Save();
                return deviceRoot.device;
            }

            log.Error("GetDeviceInfo" + result?.message);
        }
        catch (Exception ex)
        {
            log.Error("GetDeviceInfo", ex);
        }

        return new DeviceInfo();
    }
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
    //public List<PriceConfig> whitePaper { get; set; }

    /// <summary>
    ///     计算订单价格
    /// </summary>
    /// <param name="data"></param>
    /// <param name="type"></param>
    /// <param name="color"></param>
    /// <param name="dmDuplex"></param>
    /// <param name="pageCount"></param>
    /// <returns></returns>
    public static PrintSetting GetOrderPrice(CopyPaper data, string type, string color, string dmDuplex, int pageCount)
    {
        var Name = type.ToLower();
        Name += "_" + (color == "2" ? "color" : "black");
        Name += "_" + (dmDuplex == "1" ? "one" : "double");
        var obj = GetPropertyValue(data, Name);
        var printSetting = new PrintSetting();
        if (obj == null) return printSetting;
        var priceConfigList = (List<PriceConfig>)obj;
        var configList = priceConfigList.OrderByDescending(x => x.number);
        var item = configList.FirstOrDefault(x => x.number < pageCount) ?? configList.Last();
        printSetting.UnitPrice = item.price;
        printSetting.Price = item.price * pageCount;
        printSetting.ProductKey = Name;
        printSetting.ProductId = item.product_id;
        return printSetting;
    }

    // 使用反射获取对象的属性值
    private static object GetPropertyValue(object obj, string propertyName)
    {
        // 使用反射获取类型信息
        var type = obj.GetType();
        // 使用反射获取属性信息
        var propertyInfo = type.GetProperty(propertyName);
        // 如果属性信息为 null，表示对象中不存在该属性
        if (propertyInfo == null) return null;
        // 使用反射获取属性值
        var value = propertyInfo.GetValue(obj);
        return value;
    }
}

public class Photo
{
    public List<PriceConfig> FiveInches { get; set; }
    public List<PriceConfig> SixInches { get; set; }
    public List<PriceConfig> SevenInChes { get; set; }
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