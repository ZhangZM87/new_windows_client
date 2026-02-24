using System;
using System.Diagnostics;

namespace PrinterUtility.Util;

/// <summary>
///     windows 时间类
/// </summary>
public class TimeSyncUtil
{
    /// <summary>
    ///     同步时间
    /// </summary>
    public static void SyncTime()
    {
        try
        {
            // 使用 Task Scheduler 创建一个计划任务以管理员权限运行
            var taskName = "SyncTimeTask";
            var taskCommand = "w32tm /resync";

            // 创建任务
            var createTask = new ProcessStartInfo("schtasks",
                $"/create /tn {taskName} /tr \"{taskCommand}\" /sc once /st 00:00 /rl highest /f")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            ExecuteCommand(createTask);

            // 运行任务
            var runTask = new ProcessStartInfo("schtasks", $"/run /tn {taskName}")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            ExecuteCommand(runTask);

            // 删除任务
            var deleteTask = new ProcessStartInfo("schtasks", $"/delete /tn {taskName} /f")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            ExecuteCommand(deleteTask);
        }
        catch (Exception ex)
        {
            // 处理异常
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static void ExecuteCommand(ProcessStartInfo startInfo)
    {
        using (var process = Process.Start(startInfo))
        {
            process.WaitForExit();
        }
    }
}