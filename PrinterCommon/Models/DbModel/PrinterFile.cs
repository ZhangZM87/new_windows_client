using System;
using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel;

[Table(Name = "PrinterFiles")]
[Database("Smark")]
public class PrinterFile
{
    [Column(IsPrimary = true)] public int Id { get; set; }

    public string DeviceSN { get; set; }
    public string Code { get; set; }
    public int FileId { get; set; }
    public string FileUrl { get; set; }
    public string LocalPath { get; set; }
    public string FileName { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Status { get; set; }
    public int Deleted { get; set; }
    public string Item1 { get; set; }
    public string Item2 { get; set; }
    public string Item3 { get; set; }
    public string Item4 { get; set; }
}