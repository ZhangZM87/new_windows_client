namespace PrinterCommon.Models.Dto;

public class PaginationSearchDto
{
    public int PageNumber { get; set; } = 1; // 默认第1页
    public int PageSize { get; set; } = 10;  // 默认每页10条
}