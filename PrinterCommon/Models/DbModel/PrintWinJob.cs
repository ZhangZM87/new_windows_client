using FreeSql.DataAnnotations;
using PrinterCommon.Attributes;

namespace PrinterCommon.Models.DbModel
{
    [Table(Name = "PrintWinJob")]
    [Database("Printer")]
    public class PrintWinJob : BaseEntity<int>
    {
        [Column(IsIdentity = true, IsPrimary = true)]
        public override int Id { get; set; }
        public string PrinterName { get; set; }
        public int JobId { get; set; }
        public string OrderJobId { get; set; }
        public string PageRange { get; set; }
        public string Bin { get; set; }
        public string Paper { get; set; }
        public string Duplex { get; set; }
        public string LayoutType { get; set; }
        public string MediaType { get; set; }
        public bool DefaultSetting { get; set; }
        public string OutputColor { get; set; }
        public string Type { get; set; }
        public string LocalPath { get; set; }
        public bool IsPrinted { get; set; }
    }
}
