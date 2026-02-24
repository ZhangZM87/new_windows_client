using PrinterCommon.Models.DbModel;

namespace Printer.Message;

/// <summary>
///     打印队列状态变化事件
/// </summary>
internal class PendingPrintTaskStatusChangeMessage(string id, TaskStatus status)
{
    public string Id { get; } = id;
    public TaskStatus Status { get; } = status;
}