using MediatR;
using System.Collections.Generic;

namespace PrinterService.MediatR.Notification
{
    internal class UnableToPrintJobNotification : INotification
    {
        /// <summary>
        ///  故障打印机
        /// </summary>
        public string PrinteName { get; set; }

        /// <summary>
        /// 可以使用的打印机
        /// </summary>
        public string UsablePrinter { get; set; }

        /// <summary>
        /// 故障任务id
        /// </summary>
        public ICollection<string> Ids { get; set; }
    }
}
