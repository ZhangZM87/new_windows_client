using log4net;
using Printer.Models.Vo;
using PrinterCommon.Models.DbModel;
using PrinterUtility.Db;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Threading.Tasks;
using PrinterCommon.Models.Vo;
using MySqLite = Printer.Db.MySqLite;
using TaskStatus = PrinterCommon.Models.DbModel.TaskStatus;
using Printer.Library;
using Printer.Properties;


namespace Printer.Service;

public class PrinterJobService(IFreeSql dbContext) : BaseServiceAsync<PrintJobs, string>(dbContext)
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterJobService));

    /// <summary>
    ///     任务重试
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task RelayTask(string id)
    {
        await Update(new PrintJobs { Id = id, Status = 4, TaskStatus = TaskStatus.Retry, JobSetting = null });
    }

    /// <summary>
    ///     任务删除
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task DeleteTask(string id)
    {
        await Update(new PrintJobs { Id = id, Status = 0, Deleted = true, TaskStatus = TaskStatus.Deleted, JobSetting = null });
    }

    /// <summary>
    ///     保存打印任务状态
    /// </summary>
    /// <param name="id"></param>
    /// <param name="status"></param>
    /// <returns></returns>
    public static int UpdateJobStatus(string id, byte status)
    {
        try
        {
            using var connection = MySqLite.GetConnection();
            connection.Open();
            var updateSql = "UPDATE PrintJobs SET  Status = " + status + " WHERE Id =  '" + id + "'";
            using var command = new SQLiteCommand(updateSql, connection);
            return command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Log.Error("UpdateJobStatus", ex);
        }

        return 0;
    }

    internal async Task Initialize()
    {
        var today = DateTime.Today;

        // 删除创建时间在今天之前的数据
        await DbContext.Delete<PrintJobs>()
            .DisableGlobalFilter()
            .Where(x => (!x.CreateTime.HasValue || x.CreateTime.Value < today))
            .ExecuteAffrowsAsync();

        // 更新今天创建的数据的 isDeleted 字段为 1
        await DbContext.Update<PrintJobs>()
            .Set(x => x.Deleted, true)
            .Where(x => x.CreateTime.HasValue && x.CreateTime.Value >= today)
            .ExecuteAffrowsAsync();
    }

    /// <summary>
    /// 获取所有异常任务
    /// </summary>
    /// <returns></returns>
    internal async Task<List<PendingPrintTaskVo>> GetAllAbnormalTask()
    {
        return await DbContext.Select<PrintJobs>()
              .Where(x => x.Status != 1)
              .ToListAsync<PendingPrintTaskVo>();
    }

    internal async Task<List<PendingPrintTaskVo>> GerCurrentDayAbnormalTask()
    {
        return await DbContext.Select<PrintJobs>()
              .Where(x => x.Status != 1 && (x.CreateTime.HasValue && x.CreateTime.Value.Date == DateTime.Now.Date))
              .ToListAsync<PendingPrintTaskVo>();
    }

    /// <summary>
    /// 更新打印任务进度
    /// </summary>
    /// <returns></returns>
    public async Task JobNodeAppend(PendingPrintTaskVo job)
    {
        try
        {

            var url = "/api/cloud/v2/JobNodeAppend";
            var postData = new
            {
                node_key = job.TaskStatus switch
                {
                    TaskStatus.Printed => "job_status_completed",
                    _ => job.TaskStatus.ToString()
                },
                node_name = GetTaskStatus(job.TaskStatus),
                device_id = job.DeviceId,
                cloud_job_id = job.Id,
                node_text = job.Information,
                ext = ""
            };
            await CurlClient.PostAsync<ResultVo<object>>(url, postData);
        }
        catch (Exception ex)
        {
            Log.Error("JobNodeAppend", ex);
        }
    }

    private static string GetTaskStatus(TaskStatus status)
    {
        return status switch
        {
            TaskStatus.Failure => LangHelper.GetLocalizedString("TaskStatus_Failure"),
            TaskStatus.None => LangHelper.GetLocalizedString("TaskStatus_None"),
            TaskStatus.WaitingDownload => LangHelper.GetLocalizedString("TaskStatus_WaitingDownload"),
            TaskStatus.BeginDownload => LangHelper.GetLocalizedString("TaskStatus_BeginDownload"),
            TaskStatus.Retry => LangHelper.GetLocalizedString("TaskStatus_Retry"),
            TaskStatus.DownloadFailed => LangHelper.GetLocalizedString("TaskStatus_DownloadFailed"),
            TaskStatus.Downloaed => LangHelper.GetLocalizedString("TaskStatus_Downloaded"),
            TaskStatus.WaitingPrint => LangHelper.GetLocalizedString("TaskStatus_WaitingPrint"),
            TaskStatus.ReadyForPlayPrint => LangHelper.GetLocalizedString("TaskStatus_ReadyForPlayPrint"),
            TaskStatus.BeginPrint => LangHelper.GetLocalizedString("TaskStatus_BeginPrint"),
            TaskStatus.Printing => LangHelper.GetLocalizedString("TaskStatus_Printing"),
            TaskStatus.PrintFail => LangHelper.GetLocalizedString("TaskStatus_PrintFail"),
            TaskStatus.Printed => LangHelper.GetLocalizedString("TaskStatus_Printed"),
            TaskStatus.Deleted => LangHelper.GetLocalizedString(nameof(Lang.TaskStatus_Deleted)),
            TaskStatus.Timeout => LangHelper.GetLocalizedString("TaskStatus_Timeout"),
            TaskStatus.SendToPrinter => LangHelper.GetLocalizedString("TaskStatus_Printing"),
            _ => ""
        };
    }

    ///// <summary>
    /////     清空数据库
    ///// </summary>
    //internal static async Task Clear()
    //{
    //    try
    //    {
    //        using var connection = MySqLite.GetConnection();
    //        connection.Open();
    //        var updateSql = "Delete from PrintJobs where 1 = 1";
    //        using var command = new SQLiteCommand(updateSql, connection);
    //        await command.ExecuteNonQueryAsync();
    //    }
    //    catch (Exception ex)
    //    {
    //        Log.Error("DeleteAll", ex);
    //    }
    //}
}