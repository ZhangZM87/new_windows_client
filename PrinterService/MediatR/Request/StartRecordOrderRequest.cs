using MediatR;

namespace PrinterService.MediatR.Request
{
    internal class StartRecordOrderRequest : IRequest
    {
        public string OrderJobId { get; set; }
    }

    internal class EndRecordOrderRequest : IRequest
    {
        public string OrderJobId { get; set; }
    }
}
