using System;
using System.Printing;

namespace PrinterCommon.Models.DbModel;

[Serializable]
public class PrintJobInfo
{
    public string Document { get; set; }
    public string Description { get; set; }
    public string HostPrintQueue { get; set; }
    public string InstallDate { get; set; }
    public string Name { get; set; }
    public string Notify { get; set; }
    public string Owner { get; set; }
    public string Size { get; set; }
    public string StartTime { get; set; }

    public uint JobId { get; set; }
    public string JobStatus { get; set; } // e.g. 正在后台打印 | 正在打印
    public uint PagesPrinted { get; set; }
    public string PaperSize { get; set; } // e.g. A4 210 x 297 mm
    public uint Priority { get; set; } // e.g.1
    public uint TotalPages { get; set; }
    public uint Copies { get; set; }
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
}