using PrinterSmart.Enum;

namespace PrinterSmart.Message;

internal class FileDownLoadStatusMessage(int id, FileReceivingStatus status)
{
    public int Id { get; set; } = id;
    public FileReceivingStatus Status { get; set; } = status;
}