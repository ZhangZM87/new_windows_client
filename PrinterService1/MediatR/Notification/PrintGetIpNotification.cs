using MediatR;

namespace PrinterService.MediatR.Notification
{
    internal class PrintGetIpNotification : INotification
    {
        public string PrinterName { get; set; }
        public string Ip { get; set; }
    }
}
