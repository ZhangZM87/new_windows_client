using System;
using System.IO;
using System.Management;
using System.Printing;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace PrinterScreen.Models
{
    [Serializable]
    public class PrintJobInfo : IDisposable
    {
        private bool disposedValue;

        public string Document { get; set; }

        public uint JobId { get; set; }

        public string JobStatus { get; set; } // e.g. 正在后台打印 | 正在打印

        public uint PagesPrinted { get; set; }

        public string PaperSize { get; set; } // e.g. A4 210 x 297 mm

        public uint Priority { get; set; } // e.g.1

        public uint TotalPages { get; set; }

        public string TimeSubmitted { get; set; }

        public string Status { get; set; }

        public uint StatusMask { get; set; }

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsInError" />
        /// </summary>
        public bool IsInError => (StatusMask & (int)PrintJobStatus.Error) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsPrinted" />
        /// </summary>
        public bool IsPrinted => (StatusMask & (int)PrintJobStatus.Printed) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsPaused" />
        /// </summary>
        public bool IsPaused => (StatusMask & (int)PrintJobStatus.Paused) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsDeleting" />
        /// </summary>
        public bool IsDeleting => (StatusMask & (int)PrintJobStatus.Deleting) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsCompleted" />
        /// </summary>
        public bool IsCompleted => (StatusMask & (int)PrintJobStatus.Completed) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsRestarted" />
        /// </summary>
        public bool IsRestarted => (StatusMask & (int)PrintJobStatus.Restarted) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsSpooling" />
        /// </summary>
        public bool IsSpooling => (StatusMask & (int)PrintJobStatus.Spooling) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsPrinting" />
        /// </summary>
        public bool IsPrinting => (StatusMask & (int)PrintJobStatus.Printing) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsRetained" />
        /// </summary>
        public bool IsRetained => (StatusMask & (int)PrintJobStatus.Retained) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsBlocked" />
        /// </summary>
        public bool IsBlocked => (StatusMask & (int)PrintJobStatus.Blocked) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsDeleted" />
        /// </summary>
        public bool IsDeleted => (StatusMask & (int)PrintJobStatus.Deleted) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsPaperOut" />
        /// </summary>
        public bool IsPaperOut => (StatusMask & (int)PrintJobStatus.PaperOut) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsOffline" />
        /// </summary>
        public bool IsOffline => (StatusMask & (int)PrintJobStatus.Offline) > 0;

        /// <summary>
        ///     <seealso cref="PrintSystemJobInfo.IsUserInterventionRequired" />
        /// </summary>
        public bool IsUserInterventionRequired => (StatusMask & (int)PrintJobStatus.UserIntervention) > 0;

        // // TODO: 仅当“Dispose(bool disposing)”拥有用于释放未托管资源的代码时才替代终结器
        // ~PrintJobInfo()
        // {
        //     // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public static PrintJobInfo Parse(ManagementObject data)
        {
            var result = new PrintJobInfo
            {
                Document = (string)data.Properties["Document"].Value,
                JobId = (uint)data.Properties["JobId"].Value,
                JobStatus = (string)data.Properties["JobStatus"].Value,
                PagesPrinted = (uint)data.Properties["PagesPrinted"].Value,
                PaperSize = (string)data.Properties["PaperSize"].Value,
                Priority = (uint)data.Properties["Priority"].Value,
                TotalPages = (uint)data.Properties["TotalPages"].Value,
                TimeSubmitted = (string)data.Properties["TimeSubmitted"].Value,
                Status = (string)data.Properties["TaskStatus"].Value,
                StatusMask = (uint)data.Properties["StatusMask"].Value
            };
            return result;
        }

        // 将类实例转换为字符串
        public static string SerializeToString(object obj)
        {
            using (var stream = new MemoryStream())
            {
                IFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, obj);
                return Convert.ToBase64String(stream.ToArray());
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: 释放托管状态(托管对象)
                }

                // TODO: 释放未托管的资源(未托管的对象)并重写终结器
                // TODO: 将大型字段设置为 null
                disposedValue = true;
            }
        }
    }
}