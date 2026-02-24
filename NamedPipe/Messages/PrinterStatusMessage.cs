using System;

namespace NamedPipe.Messages
{
    [Serializable]
    public class PrinterStatusMessage : IEquatable<PrinterStatusMessage>
    {
        public string PrinterName { get; set; }
        public string DeviceName { get; set; }

        public int PrinterStatus { get; set; }

        public string ErrorMsg { get; set; }

        /// <summary>
        /// 碳粉不足
        /// </summary>

        public bool IsTonerLow { get; set; }

        public bool IsDoorOpened { get; set; }

        public bool IsInError { get; set; }

        /// <summary>
        /// 机盖打开
        /// </summary>
        public bool IsCoverOpen { get; set; }

        /// <summary>
        /// 打印机缺纸
        /// </summary>

        public bool IsOutOfPaper { get; set; }

        public bool IsOffline { get; set; }

        /// <summary>
        /// 打印机卡纸
        /// </summary>

        public bool IsPaperJammed { get; set; }

        /// <summary>
        /// 打印机忙
        /// </summary>

        public bool IsWarmingUp { get; set; }

        public bool IsManualFeedRequired { get; set; }

        public bool IsServerUnknown { get; set; }

        /// <summary>
        ///     是否脱机
        /// </summary>
        public bool IsWeaning { get; set; }

        public bool Equals(PrinterStatusMessage other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;
            return PrinterName == other.PrinterName
                && DeviceName == other.DeviceName
                && PrinterStatus == other.PrinterStatus
                && IsTonerLow == other.IsTonerLow
                && IsDoorOpened == other.IsDoorOpened
                && IsInError == other.IsInError
                && IsCoverOpen == other.IsCoverOpen
                && IsOutOfPaper == other.IsOutOfPaper
                && IsOffline == other.IsOffline
                && IsPaperJammed == other.IsPaperJammed
                && IsWarmingUp == other.IsWarmingUp
                && IsManualFeedRequired == other.IsManualFeedRequired
                && IsServerUnknown == other.IsServerUnknown
                && IsWeaning == other.IsWeaning;
        }

        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;
            if (ReferenceEquals(this, obj))
                return true;
            return obj.GetType() == GetType() && Equals((PrinterStatusMessage)obj);
        }

    }
}
