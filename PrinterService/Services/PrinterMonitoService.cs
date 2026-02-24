using NamedPipe;
using NamedPipe.Messages;
using PrinterService.Config;
using PrinterService.Listener;

namespace PrinterService.Services
{
    [PrinterCommon.Attributes.Components]
    internal class PrinterMonitoService : IMessageHandler<PrinterMonitorMessage>, IMessageHandler<PrinterMonitorStatusMessage>,IMessageHandler<PrinterMonitorUpdateMessage>
    {
        public void Handle(PrinterMonitorMessage message)
        {
            if (!PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.PrinterVideo, message))
            {
                var errMessage = new PrinterMonitorStatusMessage();
                errMessage.ErrMessage = "视频监控服务未启动";
                errMessage.HasError = true;
                PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.Printer, errMessage);
            };
        }

        public void Handle(PrinterMonitorStatusMessage message)
        {
            PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.Printer, message);
        }


        public void Handle(PrinterMonitorUpdateMessage message)
        {
            PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.PrinterVideo, message);
        }
    }
}
