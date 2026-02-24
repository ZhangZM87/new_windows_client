using System;
using System.Collections.Generic;
using System.Printing;

namespace testStatus
{
    public class CloudPrinter : IDisposable
    {
        private bool disposedValue;

        public string DeviceSN { get; set; }

        public long? DeviceId { get; set; }

        public int? Enable { get; set; }

        public string PrinterName { get; set; }

        public List<string> PageSize { get; set; }

        public List<string> MediaType { get; set; }

        public List<string> Bins { get; set; }

        public string FailStatus { get; set; }

        public int PrinterStatus { get; set; }

        public string ErrorMsg { get; set; }

        public int IsTonerLow { get; set; }

        public int IsBidiEnabled { get; set; }

        public int IsDoorOpened { get; set; }

        public int IsInError { get; set; }

        public int IsIoActive { get; set; }

        public int IsCoverOpen { get; set; }

        public int IsOutOfPaper { get; set; }

        public int IsOffline { get; set; }

        public int IsPaperJammed { get; set; }

        public int IsPaused { get; set; }

        public int IsWarmingUp { get; set; }

        public int IsManualFeedRequired { get; set; }

        public int IsServerUnknown { get; set; }

        public DateTime LastStatusTime { get; set; }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public static CloudPrinter Parse(PrintQueue data)
        {
            var res = PrintSpooler.PrinterStatus(data.Name);
            var spoolPrinter = PrintSpooler.GetPrinterStatusMessage(res);
            var result = new CloudPrinter
            {
                PrinterName = data.Name,
                IsTonerLow = Convert.ToInt32(data.IsTonerLow) + Convert.ToInt32(spoolPrinter.IsTonerLow),
                IsDoorOpened = Convert.ToInt32(data.IsDoorOpened) + Convert.ToInt32(spoolPrinter.IsDoorOpened),
                IsBidiEnabled = Convert.ToInt32(data.IsBidiEnabled) + Convert.ToInt32(spoolPrinter.IsBidiEnabled),
                IsInError = Convert.ToInt32(data.IsInError) + Convert.ToInt32(spoolPrinter.IsInError),
                IsIoActive = Convert.ToInt32(data.IsIOActive) + Convert.ToInt32(spoolPrinter.IsIoActive),
                IsOutOfPaper = Convert.ToInt32(data.IsOutOfPaper) + Convert.ToInt32(spoolPrinter.IsOutOfPaper),
                IsOffline = Convert.ToInt32(data.IsOffline) + Convert.ToInt32(spoolPrinter.IsOffline),
                IsPaperJammed = Convert.ToInt32(data.IsPaperJammed) + Convert.ToInt32(spoolPrinter.IsPaperJammed),
                IsPaused = Convert.ToInt32(data.IsPaused) + Convert.ToInt32(spoolPrinter.IsPaused),
                IsWarmingUp = Convert.ToInt32(data.IsWarmingUp) + Convert.ToInt32(spoolPrinter.IsWarmingUp),
                IsManualFeedRequired = Convert.ToInt32(data.IsManualFeedRequired) +
                                       Convert.ToInt32(spoolPrinter.IsManualFeedRequired),
                IsServerUnknown = Convert.ToInt32(data.IsServerUnknown) + Convert.ToInt32(spoolPrinter.IsServerUnknown),
                PrinterStatus = 1,
                ErrorMsg = PrinterStatusMsg(data) + "," + spoolPrinter.ErrorMsg
            };
            var code = result.IsTonerLow + result.IsDoorOpened + result.IsInError + result.IsIoActive +
                       result.IsOutOfPaper + result.IsOffline + result.IsPaperJammed + result.IsPaused +
                       result.IsManualFeedRequired;
            if (code > 0) result.PrinterStatus = 0;
            return result;
        }

        private static string PrinterStatusMsg(PrintQueue data)
        {
            var msg = new List<string>();
            if (data.IsTonerLow) msg.Add("打印机缺墨");
            if (data.IsDoorOpened) msg.Add("打印机门打开");
            if (data.IsInError) msg.Add("出错状态");
            if (data.IsIOActive) msg.Add("收发数据或信号");
            if (data.IsManualFeedRequired) msg.Add("打印机缺纸");
            if (data.IsOffline) msg.Add("脱机");
            if (data.IsPaperJammed) msg.Add("卡纸");
            if (data.IsPaused) msg.Add("已暂停");
            if (data.IsPrinting) msg.Add("正在打印");
            if (data.IsProcessing) msg.Add("正在处理打印");
            if (data.IsWaiting) msg.Add("准备");
            msg.Add(data.QueueStatus.ToString());
            return string.Join(",", msg);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                }

                disposedValue = true;
            }
        }
    }
}