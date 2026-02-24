using MediatR;

namespace PrinterService.MediatR.Notification
{
    internal class PrintJobRemoveNotification : INotification
    {
        public int JobId { get; set; }
        public string Document { get; set; }
        public string PrinterName { get; set; }
    }
}
