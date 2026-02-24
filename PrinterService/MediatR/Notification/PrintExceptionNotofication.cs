using MediatR;
using System.Collections.Generic;

namespace PrinterService.MediatR.Notification
{
    /// <summary>
    /// 打印异常
    /// </summary>
    internal class PrintExceptionNotofication : INotification
    {
        public string PrinterName { get; set; }
        public string ErrorMessage { get; set; }
        public ICollection<string> Ids { get; set; }
    }

    /// <summary>
    /// 打印正常
    /// </summary>
    internal class PrintIdleNotofication : INotification
    {
        public string PrinterName { get; set; }
    }
}
