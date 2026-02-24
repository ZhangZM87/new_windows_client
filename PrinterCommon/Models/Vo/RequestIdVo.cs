namespace PrinterCommon.Models.Vo;

public record class RequestIdVo<T> where T : struct
{
    public T Id { get; set; }  
}
