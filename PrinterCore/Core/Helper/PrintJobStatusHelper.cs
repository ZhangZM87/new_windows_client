using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;

namespace PrinterCore.Core.Helper;

public static class PrintJobStatusHelper
{
    private static readonly Dictionary<PrintJobStatus, string> StatusDescriptions = new()
    {
        { PrintJobStatus.None, "无状态" },
        { PrintJobStatus.Paused, "已暂停" },
        { PrintJobStatus.Error, "错误" },
        { PrintJobStatus.Deleting, "正在删除" },
        { PrintJobStatus.Spooling, "正在缓存" },
        { PrintJobStatus.Printing, "正在打印" },
        { PrintJobStatus.Offline, "离线" },
        { PrintJobStatus.PaperOut, "缺纸" },
        { PrintJobStatus.Printed, "已打印" },
        { PrintJobStatus.Deleted, "已删除" },
        { PrintJobStatus.Blocked, "阻塞" },
        { PrintJobStatus.UserIntervention, "用户干预" },
        { PrintJobStatus.Restarted, "重新启动" },
        { PrintJobStatus.Completed, "已完成" },
        { PrintJobStatus.Retained, "排队中" }
    };

    /// <summary>
    ///     获取状态的字符串说明
    /// </summary>
    public static string GetStatusDescription(int status)
    {
        return status switch
        {
            0 => "准备就绪（Ready）",
            1 => "正在打印（Printing）",
            2 => "脱机（Offline）",
            3 => "出错状态（Error）",
            4 => "已删除（Deleted）",
            5 => "已暂停（Paused）",
            6 => "已完成（Completed）",
            7 => "等待用户操作（User Intervention Required）",
            8 => "被拒绝（Rejected）",
            9 => "未知状态（Unknown Status）",
            10 => "正在处理（Processing）",
            _ => "未知状态（Unknown Status）"
        };
    }

    public static string ToDescriptionString(this PrintJobStatus status)
    {
        // 提前判断 PrintJobStatus.None
        if (status == PrintJobStatus.None) return "无状态";

        // 使用 StringBuilder 来拼接状态字符串
        var sb = new StringBuilder();

        foreach (var kvp in StatusDescriptions.Where(kvp => kvp.Key != PrintJobStatus.None && status.HasFlag(kvp.Key)))
        {
            if (sb.Length > 0) sb.Append(", ");
            sb.Append(kvp.Value);
        }

        // 如果没有匹配到状态，返回 "无状态"
        return sb.Length > 0 ? sb.ToString() : "无状态";
    }


    public static string SpotTroubleUsingJobAttributes(PrintSystemJobInfo theJob)
    {
        var statusMessage = "";

        if ((theJob.JobStatus & PrintJobStatus.Blocked) == PrintJobStatus.Blocked) statusMessage += "打印任务被阻塞";
        if ((theJob.JobStatus & PrintJobStatus.Completed) == PrintJobStatus.Completed
            ||
            (theJob.JobStatus & PrintJobStatus.Printed) == PrintJobStatus.Printed)
            statusMessage += "打印任务已完成请用户检查所有输出纸盒，并确保检查正确的打印机";
        if ((theJob.JobStatus & PrintJobStatus.Deleted) == PrintJobStatus.Deleted
            ||
            (theJob.JobStatus & PrintJobStatus.Deleting) == PrintJobStatus.Deleting)
            statusMessage += "用户或具有队列管理权限的人已删除任务，任务需要重新提交";
        if ((theJob.JobStatus & PrintJobStatus.Error) == PrintJobStatus.Error) statusMessage += "打印任务出错";
        if ((theJob.JobStatus & PrintJobStatus.Offline) == PrintJobStatus.Offline)
            statusMessage += "打印机已离线请用户使用打印机面板将其切换为在线状态";
        if ((theJob.JobStatus & PrintJobStatus.PaperOut) == PrintJobStatus.PaperOut)
            statusMessage += "打印机缺少任务所需的纸张请用户添加纸张";

        if ((theJob.JobStatus & PrintJobStatus.Paused) == PrintJobStatus.Paused
            ||
            (theJob.HostingPrintQueue.QueueStatus & PrintQueueStatus.Paused) == PrintQueueStatus.Paused)
            statusMessage += "打印任务已暂停";

        if ((theJob.JobStatus & PrintJobStatus.Printing) == PrintJobStatus.Printing) statusMessage += "打印任务正在进行中";
        if ((theJob.JobStatus & PrintJobStatus.Spooling) == PrintJobStatus.Spooling) statusMessage += "打印任务正在假脱机";
        if ((theJob.JobStatus & PrintJobStatus.UserIntervention) == PrintJobStatus.UserIntervention)
            statusMessage += "打印机需要人工干预";

        return statusMessage;
    }
}