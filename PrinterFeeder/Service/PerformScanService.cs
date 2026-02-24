using Autofac;
using CustomControlLibrary.Library;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using PrinterCommon.Models.Vo;
using Scaner;
using System.Diagnostics;
namespace PrinterFeeder.Service
{
    [PrinterCommon.Attributes.Components]
    internal class PerformScanService : IMessageHandler<PerformScanMessage>
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PerformScanService));
        private PerformScanMessage message;
        public void Handle(PerformScanMessage message)
        {
            this.message = message;
            var scan = App.Container.Resolve<IScan>();
            scan.ScannerFail += Scan_ScannerFail;
            scan.ScannerEnd += Scan_ScannerEnd;
            scan.ScanFileEnd += Scan_ScanFileEnd;
            switch (message.Command)
            {
                case PrinterCommon.Enum.ScanCommand.Auto:
                case PrinterCommon.Enum.ScanCommand.Flatbed:
                    scan.StartConsoleScan(false,true,message.IsA3, removeAsh: Properties.Settings.Default.RemoveAsh);
                    break;
                case PrinterCommon.Enum.ScanCommand.Feeder:
                    scan.StartConsoleScan(true, true, message.IsA3, removeAsh: Properties.Settings.Default.RemoveAsh);
                    break;
                case PrinterCommon.Enum.ScanCommand.Duplex:
                    break;
                default:
                    break;
            }
        }

        private async void Scan_ScanFileEnd(object sender, ScanEventArgs e)
        {
            var url = $"{Properties.Settings.Default.API_URL}/{Properties.Settings.Default.API_Route}/cloud/v2/scanJobFile/{message.JobId}";
            Log.Info($"任务{message.JobId} 扫描仪{message.Driver}:{message.ScanName} 方式{message.Command} 扫描文件开始上传{e.FilePath}");
            Debug.WriteLine($"任务{message.JobId} 扫描仪{message.Driver}:{message.ScanName} 方式{message.Command} 扫描文件开始上传{e.FilePath}");
            var result = await CurlClient.FlurlUploadFileAsync<ResultVo<object>>(url, "file", e.FilePath);
            Log.Error($"任务{message.JobId} 扫描仪{message.Driver}:{message.ScanName} 方式{message.Command} 扫描文件上传完成{e.FilePath}");
            Debug.WriteLine($"任务{message.JobId} 扫描仪{message.Driver}:{message.ScanName} 方式{message.Command} 扫描文件上传完成{e.FilePath}");
        }

        private void Scan_ScannerEnd(object sender, System.EventArgs e)
        {
            Log.Info($"任务{message.JobId} 扫描仪{message.Driver}:{message.ScanName} 方式{message.Command} 扫描文件全部完成");
            Debug.WriteLine($"任务{message.JobId} 扫描仪{message.Driver}:{message.ScanName} 方式{message.Command} 扫描文件全部完成");
        }

        private async void Scan_ScannerFail(object sender,ScannerFailEventArgs e)
        {
            var errorMessage = LangHelper.GetLocalizedString(e.ErrMessage);
            var data = new
            {
                job_id = message.JobId,
                status = "fail",
                command = !string.IsNullOrEmpty(errorMessage)  ? errorMessage : e.ErrMessage
            };
            var url = $"/{Properties.Settings.Default.API_Route}/cloud/v2/submitScanStatus";
            await CurlClient.PostAsync<ResultVo<object>>(url, data);
            Debug.WriteLine(e.ErrMessage);
        }
    }
}
