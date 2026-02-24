using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Helper;
using System.Threading.Tasks;
namespace PrinterService.Services
{
    //[PrinterCommon.Attributes.Components]
    internal class ScanDeviceService
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(ScanDeviceService));


        public static void Execute(object args)
        {
            //发送扫描任务
            var message = JsonConvert.DeserializeObject<ScanEventData>(args.ToString());
            var scanMessage = new PerformScanMessage()
            {
                JobId = message.Id,
                Command = message.Adf == "1" ? PrinterCommon.Enum.ScanCommand.Feeder : PrinterCommon.Enum.ScanCommand.Flatbed,
                ScanName = message.Scan,
                IsA3 = "A3".Equals(message.ScanType, System.StringComparison.OrdinalIgnoreCase)
            };
            bool sent = PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.PrinterScan, scanMessage);

            if (!sent)
            {
                sent = PipeServiceConfig.PipeService.SendMessageByClientName(PipeNames.PrinterFeeder, scanMessage);
            }

            if (!sent)
            {
                _ = Scan_ScannerFail(message.Id);
            }
        }

        private static async Task Scan_ScannerFail(string jobId)
        {
            var data = new
            {
                job_id = jobId,
                status = "fail",
                command = LangHelper.GetLocalizedString("FeederOffline")
            };
            var url = $"/api/cloud/v2/submitScanStatus";
            await CurlClient.PostAsync<ResultVo<object>>(url, data);
        }
    }
}
