using System.Collections.Generic;
using PrinterCommon.Models.Vo;

namespace Printer.Models.Vo
{
    public class ExceptionRecordVo : BaseVo<int>
    {
        public override int Id { get; set; }
        public string Description { get; set; }
    }

    public class ExceptionRecordViewModelVo
    {

        public long TotalPages { get; set; }
        public long TotalRecords { get; set; }

        public List<ExceptionRecordVo> Data { get; set; }
    }
}
