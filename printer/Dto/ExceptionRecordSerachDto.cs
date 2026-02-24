using System;
using PrinterCommon.Models.Dto;

namespace Printer.Dto;

public class ExceptionRecordSearchDto: PaginationSearchDto
{
    public string Description { get; set; }

    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
}