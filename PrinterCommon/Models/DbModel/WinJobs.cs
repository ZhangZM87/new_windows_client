using FreeSql.DataAnnotations;
using Newtonsoft.Json;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "WinJobs")]
[Index("uc_WinJobs_JobId_Submitted", "JobId,Submitted", true)]
[Database("Smark")]
public class WinJobs : BaseEntity<int>
{
    [Column(IsPrimary = true)] public override int Id { get; set; }

    public int? Index { get; set; }
    public int? Code { get; set; }
    public int? Type { get; set; }
    public string FileUrl { get; set; }
    public string LocalPath { get; set; }
    public int? JobId { get; set; }
    public string pPrinterName { get; set; }
    public string pDocument { get; set; }
    public string Submitted { get; set; }
    public int? TotalPages { get; set; }
    public string TotalPagesText => TotalPages + "页";
    public string pStatus { get; set; }
    public string Status { get; set; }
    public string dmSize { get; set; }
    public string dmOrientation { get; set; }
    public string dmPaperSize { get; set; }
    public string dmPaperLength { get; set; }
    public string dmPaperWidth { get; set; }
    public string dmPaperSizeText { get; set; }
    public string dmScale { get; set; }
    public string dmCopies { get; set; }
    public string dmCopiesText => dmCopies + "份";
    public string dmDefaultSource { get; set; }

    public string dmPrintQuality { get; set; }

    //2彩色打印。1表示单色（黑白）打印。
    public string dmColor { get; set; }
    public string dmColorText => dmColor == "2" ? "彩色" : "黑白";

    //1表示普通（非双面）打印。2表示短边绑定，即页面的长边缘是水平的。3表示长边绑定，即页面的长边缘是垂直的。
    public string dmDuplex { get; set; }
    public string dmDuplexText => dmDuplex == "1" ? "单面" : "双面";
    public string dmMediaType { get; set; }

    public string dmMediaTypeText
    {
        get
        {
            if (dmMediaType == "2")
                return "光泽";
            if (dmMediaType == "3")
                return "透明";
            return "普通";
        }
    }

    public string UnitPrice { get; set; }
    public string Price { get; set; }
    public string PriceText => $"￥{Price} (￥{UnitPrice}/张)";
    public int? Deleted { get; set; }
    public string item2 { get; set; }
    public string item3 { get; set; }
    public string item4 { get; set; }
}

public class PrintSetting
{
    [JsonProperty("product_id")] public string ProductId { get; set; }

    [JsonProperty("productKey")] public string ProductKey { get; set; }

    [JsonProperty("UnitPrice")] public double UnitPrice { get; set; }

    [JsonProperty("Price")] public double Price { get; set; }

    [JsonProperty("number")] public int Number { get; set; }

    [JsonProperty("copies")] public int Copies { get; set; }
}