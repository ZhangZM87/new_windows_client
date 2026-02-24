using MediatR;
using System.Collections.Generic;

namespace PrinterService.MediatR.Request
{
    internal class DeletePrintJobRequest : IRequest
    {
        /// <summary>
        ///  故障打印机
        /// </summary>
        public string PrinteName { get; set; }
        /// <summary>
        /// 故障任务id
        /// </summary>
        public ICollection<string> Ids { get; set; }
    }
}
