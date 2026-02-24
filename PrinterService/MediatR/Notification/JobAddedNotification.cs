using MediatR;

namespace PrinterService.MediatR.Notification
{
    internal class JobAddedNotification : INotification
    {
        public int JobId { get; set; }
        public string Id { get; set; }
        public int WinJobId { get; set; }
        public string PrinterName { get; set; }
    }
}
