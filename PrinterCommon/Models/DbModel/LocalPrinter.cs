using System.Collections.Generic;
using FreeSql.DataAnnotations;
using Newtonsoft.Json;
using PrinterCommon.Attributes;
using PrinterCommon.Enum;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "LocalPrinter")]
[Database("Printer")]
public class LocalPrinter : BaseEntity<int>
{
    [Column(IsNullable = true)]
    public override int Id { get; set; }

    [Column(IsPrimary = true)]
    public string Name { get; set; }

    [Column(Name = "PaperSize", DbType = "TEXT")]
    public string PaperSizeJson
    {
        get => JsonConvert.SerializeObject(PaperSize);
        set => PaperSize = string.IsNullOrEmpty(value)
            ? new List<string>()
            : JsonConvert.DeserializeObject<List<string>>(value);
    }


    public List<string> PaperSize { get; set; } = new();

    [Column(Name = "PaperSource", DbType = "TEXT")]
    public string PaperSourceJson
    {
        get => JsonConvert.SerializeObject(PaperSource);
        set => PaperSource = string.IsNullOrEmpty(value)
            ? new List<string>()
            : JsonConvert.DeserializeObject<List<string>>(value);
    }


    public List<string> PaperSource { get; set; } = new();

    [Column(Name = "PrinterResolution", DbType = "TEXT")]
    public string PrinterResolutionJson
    {
        get => JsonConvert.SerializeObject(PrinterResolution);
        set => PrinterResolution = string.IsNullOrEmpty(value)
            ? new List<string>()
            : JsonConvert.DeserializeObject<List<string>>(value);
    }


    public List<string> PrinterResolution { get; set; } = new();



    /// <summary>
    /// 打印机支持的所有 DPI（单位通常为 dpi，如 300、600）
    /// </summary>
    [Column(Name = "SupportedDpi", DbType = "TEXT")]
    public string SupportedDpiJson
    {
        get => JsonConvert.SerializeObject(SupportedDpi);
        set => SupportedDpi = string.IsNullOrEmpty(value)
            ? new List<string>()
            : JsonConvert.DeserializeObject<List<string>>(value);
    }
    public List<string> SupportedDpi { get; set; } = new();


    /// <summary>
    /// 打印机支持的所有纸张类型（如 Plain、Photo、Glossy）
    /// </summary>
    [Column(Name = "MediaTypes", DbType = "TEXT")]
    public string MediaTypesJson
    {
        get => JsonConvert.SerializeObject(MediaTypes);
        set => MediaTypes = string.IsNullOrEmpty(value)
            ? new List<string>()
            : JsonConvert.DeserializeObject<List<string>>(value);
    }
    public List<string> MediaTypes { get; set; } = new();

    /// <summary>
    /// 打印机驱动
    /// </summary>
    public PrinterDriver PrinterDriver { get; set; }
    public string PrinterDriverName { get; set; }
}