using Autofac;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Interfaces;
using PrinterService.MediatR.Notification;
using PrinterService.Properties;
using PrinterUtility.Db;
using PrinterUtility.Mqtt;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Settings = PrinterService.Properties.Settings;
using TaskStatus = PrinterCommon.Models.DbModel.TaskStatus;

namespace PrinterService.Services;

internal class PrinterJobService(IFreeSql dbContext)
    : BaseServiceAsync<PrintJobs, string>(dbContext), IPrintJobLogInterface
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterJobService));
    private readonly PrintWinJobService printWinJob = AutofacConfig.Container.Resolve<PrintWinJobService>();
    private readonly PrintFailoverService _deviceTaskCounter = AutofacConfig.Container.Resolve<PrintFailoverService>();
    private readonly Lazy<MqttService> _lazyMqttHelper = new(AutofacConfig.Container.Resolve<MqttService>);

    private MqttService MqttHelper => _lazyMqttHelper.Value;

    internal async Task UpdateStatusBeginPrint(string id)
    {
        await this.DbContext.Update<PrintJobs>()
           .Set(x => x.Status, 2)
           .Where(x => x.Id == id)
           .ExecuteAffrowsAsync();
    }

    /// <summary>
    ///     打印完成
    /// </summary>
    /// <param name="id"></param>
    public async Task<bool> UpdateStatusEndPrint(string id)
    {
        try
        {
            VoiceQueueService.AddCompletedVoice();

            var printJob = new PrintJobs
            {
                Id = id,
                Status = 1,
                Sync = false
            };

            var statusList = new List<JobsStatus>
            {
                new()
                {
                    JobId = id,
                    Status = "1",
                    Msg = ""
                }
            };
            var res = await SubmitStatus<ResultSuccess>(statusList);
            if (res is { code: 200, success: true }) printJob.Sync = true;

            // 更新状态
            var rowsAffected = await DbContext.Update<PrintJobs>(printJob.Id)
                .Set(x => x.Status, printJob.Status)
                .Set(x => x.Sync, printJob.Sync)
                .ExecuteAffrowsAsync();
            return printJob.Sync == true;
        }
        catch (Exception ex)
        {
            Log.Error("UpdateStatusById", ex);
        }
        return false;
    }


    /// <summary>
    /// 更新打印任务进度
    /// </summary>
    /// <returns></returns>
    public async Task JobNodeAppend(PrintJobs job)
    {

        //"node_name": "接点名",
        //"node_key": "接点key",
        //"device_id": "设备",
        //"job_id": "任务",
        //"cloud_job_id": "云任务",
        //"node_text": "接点描述",
        //"ext": "扩展参数"
        try
        {
            var postData = new JobNodeAppendPayload()
            {
                NodeKey = job.TaskStatus switch
                {
                    TaskStatus.Printed => "job_status_completed",
                    TaskStatus.PrintFail => "job_status_completed",
                    _ => job.TaskStatus.ToString()
                },
                NodeName = GetTaskStatus(job.TaskStatus),
                DeviceId = job.DeviceId.ToString(),
                CloudJobId = job.Id,
                NodeText = job.Information,
                Ext = ""
            };
            switch (SystemService.Service)
            {
                case PrinterCommon.Enum.SystemServiceEnum.None:
                    {
                        var topic = TopicHelper.MapperTopic;

                        var payload = new DefaultPayload<JobNodeAppendPayload>(postData)
                        {
                            Sn = Properties.Settings.Default.DeviceSn,
                            Url = "/cloud/v2/JobNodeAppend",
                        };
                        await MqttHelper.PublishAsync(topic, payload);
                    }
                    break;
                case PrinterCommon.Enum.SystemServiceEnum.Twain:
                    {
                        var url = "/api/cloud/v2/JobNodeAppend";
                        await CurlClient.PostAsync<ResultVo<object>>(url, postData);
                    }
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            Log.Error("JobNodeAppend", ex);
        }


    }

    /// <summary>
    ///     更新打印任务状态
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="jobsStatusList"></param>
    /// <returns></returns>
    public async Task<T> SubmitStatus<T>(List<JobsStatus> jobsStatusList)
    {
        try
        {
            if (jobsStatusList.Count > 0)
            {
                var url = "/api/cloud/win/jobsStatus";
                var postData = new
                {
                    sn = Settings.Default.DeviceSn,
                    data = jobsStatusList
                };
                return await CurlClient.PostAsync<T>(url, postData);
            }
        }
        catch (Exception ex)
        {
            Log.Error("SubmitStatus", ex);
        }

        return default;
    }


    /// <summary>
    ///     更新打印任务
    /// </summary>
    /// <param name="printJobs"></param>
    /// <param name="printJobInfo"></param>
    /// <returns></returns>
    public async Task<int> Update(PrintJobs printJobs, PrintJobInfo printJobInfo = null)
    {
        try
        {
            // 创建打印任务信息
            if (printJobInfo != null)
            {
                var jobInfo = JsonConvert.SerializeObject(printJobInfo);

                // 更新打印作业的状态和信息
                printJobs.Result = jobInfo;
            }

            printJobs.Sync = printJobs.Sync ?? false; // 假设 Sync 为 bool 类型，如果为 null 则设置为 true

            // 插入或更新打印任务
            return await base.Update(printJobs);
        }
        catch (Exception ex)
        {
            Log.Error("UpdatePrintJob", ex);
        }

        return default;
    }

    /// <summary>
    ///     更新打印任务状态
    /// </summary>
    /// <param name="printJobs"></param>
    /// <returns>返回更新成功的行数</returns>
    public async Task<int> UpdateJobStatus(PrintJobs printJobs)
    {
        try
        {
            // 更新状态
            var rowsAffected = await DbContext.Update<PrintJobs>(printJobs.Id)
                .Set(x => x.Status, printJobs.Status)
                .ExecuteAffrowsAsync();

            Log.Info($"Updated JobStatus {printJobs.Id} to status {printJobs.Status}");
            return rowsAffected;
        }
        catch (Exception ex)
        {
            Log.Error("UpdateJobStatus", ex);
            return 0; // 返回 0 表示更新失败
        }
    }


    /// <summary>
    ///     下载文件失败后，更改任务状态
    /// </summary>
    /// <param name="id"></param>
    /// <param name="status"></param>
    /// <param name="msg"></param>
    public async Task UpdateOrderJobs(string id, int status = 3, string msg = "")
    {
        var postData = new
        {
            sn = Settings.Default.DeviceSn,
            job_id = id,
            status,
            msg
        };
        switch (SystemService.Service)
        {
            case PrinterCommon.Enum.SystemServiceEnum.None:
                var topic = TopicHelper.MapperTopic;
                await MqttHelper.PublishAsync(topic, new DefaultPayload<object>(postData)
                {
                    Sn = Properties.Settings.Default.DeviceSn,
                    Url = "/cloud/win/printJobCallback",
                });
                break;
            case PrinterCommon.Enum.SystemServiceEnum.Twain:
                try
                {
                    var url = "/api/cloud/win/printJobCallback";
                    var res = await CurlClient.PostAsync<ResultVo<object>>(url, postData);
                    Log.Error("UpdateOrderJobs:" + id);
                }
                catch (Exception ex)
                {
                    Log.Error("UpdateOrderJobs" + ex);
                }
                break;
            default:
                break;
        }

    }

    /// <summary>
    ///     下载文件状态
    /// </summary>
    /// <param name="printJobs"></param>
    /// <returns></returns>
    public async Task<int> DownFileStatusAsync(PrintJobs printJob)
    {
        using var uow = this.DbContext.CreateUnitOfWork();

        try
        {
            var affectedRows = await uow.Orm.Update<PrintJobs>()
                .Set(x => x.Status, printJob.Status)
                .Set(x => x.TaskStatus, printJob.TaskStatus)
                .Set(x => x.LocalPath, printJob.LocalPath)
                .Set(x => x.Information, printJob.Information)
                .Set(x => x.PrintedCopies, printJob.PrintedCopies)
                .Where(x => x.Id == printJob.Id)
                .ExecuteAffrowsAsync();

            if (affectedRows > 0)
                uow.Commit();
            else
                uow.Rollback();

            return affectedRows;
        }
        catch (Exception ex)
        {
            uow.Rollback();
            Log.Error(ex);
            throw;
        }
    }


    /// <summary>
    ///     获取当天所有数据
    /// </summary>
    /// <param name="status"></param>
    /// <returns></returns>
    public async Task<List<PrintJobs>> GetCurrentDayAllJobsAsync(int status = 2)
    {
        try
        {
            var today = DateTime.Now.Date; // 获取今天的日期
            var printJobsList = await DbContext
                .Select<PrintJobs>()
                .Where(job =>
                    job.Status == status && job.CreateTime != null && job.CreateTime.Value.Date == today.Date)
                .OrderBy(job => job.CreateTime)
                .ToListAsync();

            return printJobsList;
        }
        catch (Exception ex)
        {
            Log.Error("GetCurrentDayAllJobs", ex);
            return new List<PrintJobs>(); // 返回空列表表示查询失败
        }
    }



    /// <summary>
    ///     保存打印任务 查询打印任务状态为3的任务
    /// </summary>
    /// <returns></returns>
    public async Task<List<PrintJobs>> GetCurrentDayWaitJobs()
    {
        var printJobsList = new List<PrintJobs>();
        try
        {
            var stopwatch = Stopwatch.StartNew();
            stopwatch.Start();
            var result = DbContext.Select<PrintJobs>()
                .Where(j => j.CreateTime != null && (j.Status == 3 || j.Status == 4) && j.CreateTime >= DateTime.Today)
                .OrderBy(g => g.CreateTime)
                .GroupBy(j => j.DeviceName)
                .Select(g => g.Value.Id)
                .ToList();
            if (result == null || result.Count == 0)
                return printJobsList;
            printJobsList = await DbContext.Select<PrintJobs>()
               .Where(j => result.Contains(j.Id) && j.Status == 3)
               .ToListAsync();
            stopwatch.Stop();
            Debug.WriteLine($"GetCurrentDayWaitJobs{stopwatch.ElapsedMilliseconds}");
        }
        catch (Exception ex)
        {
            Log.Error("GetCurrentDayWaitJobs", ex);
        }

        return printJobsList;
    }

    public async Task<Dictionary<string, PrintJobs>> GetCurrentDayWaitJobsByDict()
    {
        try
        {
            //var stopwatch = Stopwatch.StartNew();
            //stopwatch.Start();
            // 先过滤当天且状态是 3 或 4
            var allJobs = await DbContext.Select<PrintJobs>()
                .Where(j => j.CreateTime != null && (j.Status == 3 || j.Status == 4) && j.CreateTime >= DateTime.Today)
                .OrderBy(j => j.CreateTime)
                .ToListAsync();
            if (allJobs == null || allJobs.Count == 0)
                return [];
            // 按 DeviceName 分组，并且只取状态为3的最早任务
            var result = allJobs
                .GroupBy(j => j.DeviceName)
                .Select(g => g
                    .OrderBy(j => j.CreateTime)
                    .FirstOrDefault())
                .Where(j => j != null && j.Status == 3)
                .ToDictionary(j => j.DeviceName, j => j);
            //stopwatch.Stop();
            //Debug.WriteLine($"GetCurrentDayWaitJobsByDict{stopwatch.ElapsedMilliseconds}");
            return result;
        }
        catch (Exception ex)
        {
            Log.Error("GetCurrentDayWaitJobsByDict", ex);
            return [];
        }
    }



    ///// <summary>
    ///// 获取打印任务
    ///// </summary>
    ///// <param name="id"></param>
    ///// <returns></returns>
    public async Task<PrintJobs> GetJobById(string id)
    {
        try
        {
            return await GetByIdAsync(id);
        }
        catch (Exception e)
        {
            Log.Error("GetJobById", e);
        }

        return null;
    }



    /// <summary>
    ///     当天之前所有未完成任务全部标记失败
    /// </summary>
    /// <param name="oldStatus"></param>
    /// <param name="status"></param>
    public async Task BatchUpdateByBeforeTheDayStatusAsync(int oldStatus, byte status = 0)
    {
        try
        {
            var today = DateTime.Today;
            var jobsToUpdate = await DbContext
                .Select<PrintJobs>()
                .Where(job => job.Status == oldStatus
                              && job.CreateTime != null
                              && job.CreateTime.Value.Date < today)
                .ToListAsync();


            if (jobsToUpdate.Any())
            {
                foreach (var job in jobsToUpdate) job.Status = status; // 更新状态

                await
                    InsertOrUpdate(jobsToUpdate);
            }
        }
        catch (Exception ex)
        {
            Log.Error("BatchUpdateByBeforeTheDayStatusAsync", ex);
        }
    }

    public async Task<int> NewJob(PrintJobs printJob)
    {
        printJob.Status = 4;
        var pageAndCopies =
            CalculateTotalPagesAndCopies(printJob.JobSetting.PageRange, printJob.JobSetting.PrintCopiesNumber);
        printJob.TotalPages = pageAndCopies.totalPages;
        printJob.Copies = pageAndCopies.totalCopies;
        printJob.OrderNo = printJob.JobSetting.Extend?.OrderNumber;
        if (await Create(printJob) > 0)
        {
            List<PrintWinJob> winJobs = new List<PrintWinJob>();
            for (var i = 0; i < printJob.Copies; i++)
            {
                var winJob = new PrintWinJob()
                {
                    OrderJobId = printJob.Id,
                    PrinterName = printJob.DeviceName,
                    Bin = printJob.JobSetting.Bin,
                    LayoutType = printJob.JobSetting.LayoutType,
                    Type = printJob.JobSetting.Type,
                    DefaultSetting = printJob.JobSetting.DefaultSetting,
                    Duplex = printJob.JobSetting.Duplex,
                    MediaType = printJob.JobSetting.MediaType,
                    OutputColor = printJob.JobSetting.OutputColor,
                    PageRange = printJob.JobSetting.PageRange,
                    Paper = printJob.JobSetting.Paper,
                };
                winJobs.Add(winJob);
                winJob.Id = (int)await printWinJob.CreateIdentity(winJob);
                _deviceTaskCounter.NewJob(winJob);
            }

            return winJobs.Count;
        }
        return 0;
    }

    public static (int totalPages, int totalCopies) CalculateTotalPagesAndCopies(string pageRange, string printCopiesNumber)
    {
        // 默认值为1页1份
        var totalPages = 1;
        var totalCopies = 1;

        try
        {
            // 检查 pageRange 是否为空
            if (!string.IsNullOrWhiteSpace(pageRange))
            {
                // 分割 pageRange，检查是否包含 '-'
                var pages = pageRange.Split('-');
                if (pages.Length == 2 &&
                    int.TryParse(pages[0], out var startPage) &&
                    int.TryParse(pages[1], out var endPage) &&
                    startPage > 0 && endPage > 0 && startPage <= endPage)
                    // 计算页数
                    totalPages = endPage - startPage + 1;
            }

            // 解析打印份数
            if (int.TryParse(printCopiesNumber, out var copies) && copies > 0) totalCopies = copies;
            totalPages *= totalCopies;
        }
        catch (Exception exception)
        {
            // 捕获异常，但不抛出，保持默认值
            Log.Error($"CalculateTotalPagesAndCopies {exception}");
        }

        // 返回总页数和打印份数
        return (totalPages, totalCopies);
    }

    public static string RecalculatePrintRange(string range, long missedPages)
    {
        if (string.IsNullOrWhiteSpace(range) || missedPages <= 0)
            return range; // 无效输入，返回原范围

        var parts = range.Split('-');
        if (parts.Length != 2 || !int.TryParse(parts[0], out int start) || !long.TryParse(parts[1], out long end))
        {
            Console.WriteLine($"打印范围格式错误 {range}，应为 '起始页-结束页'");
            return range;
        }
        long newStart = end - missedPages + 1;

        return newStart > end ? string.Empty : $"{newStart}-{end}";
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
            TaskStatus.Exception => LangHelper.GetLocalizedString("TaskStatus_Exception"),
            TaskStatus.Failover => LangHelper.GetLocalizedString("TaskStatus_Failover"),
            TaskStatus.Canceled => LangHelper.GetLocalizedString("TaskStatus_Canceled"),
            _ => ""
        };
    }

    public async Task<int> UpdateTaskStatus(PrintJobs printJob)
    {
        using var unitOfWork = this.DbContext.CreateUnitOfWork(); // 开启事务
        try
        {
            var job = await unitOfWork.Orm.Select<PrintJobs>()
           .Where(x => x.Id == printJob.Id)
           .ForUpdate()
           .ToOneAsync();
            if (job == null)
            {
                Log.Error($"UpdateTaskStatus: 未找到 ID 为 {printJob.Id} 的任务，可能已被删除");
                return 0;
            }
            job.Status = printJob.Status;
            job.TaskStatus = printJob.TaskStatus;
            job.LocalPath = printJob.LocalPath;
            job.Information = printJob.Information;
            job.PrintedCopies = printJob.PrintedCopies;

            var rows = await unitOfWork.Orm.Update<PrintJobs>()
                .SetSource(job)
                .ExecuteAffrowsAsync();
            if (rows > 0)
            {
                unitOfWork.Commit();
            }
            else
            {
                unitOfWork.Rollback();
                Log.Error($"UpdateTaskStatus: 受影响行数为 0，事务已回滚。\n" +
                    $"Id {printJob.Id}\n" +
                    $"status {printJob.Status}\n" +
                    $"taskStatus {printJob.TaskStatus}\n" +
                    $"LocalPath {printJob.LocalPath}\n" +
                    $"Information {printJob.Information}\n" +
                    $"PrintedCopies {printJob.PrintedCopies}\n" +
                    $"");
            }
            return rows;
        }
        catch (Exception ex)
        {
            unitOfWork.Rollback();
            Log.Error($"{ex} UpdateTaskStatus: 受影响行数为 0，事务已回滚。\n" +
                   $"Id {printJob.Id}\n" +
                   $"status {printJob.Status}\n" +
                   $"taskStatus {printJob.TaskStatus}\n" +
                   $"LocalPath {printJob.LocalPath}\n" +
                   $"Information {printJob.Information}\n" +
                   $"PrintedCopies {printJob.PrintedCopies}\n" +
                   $"");
            throw;
        }




    }



    public async Task<List<PrintJobs>> GetSyncJobsAsync(ICollection<string> ids)
    {
        try
        {
            return await DbContext.Select<PrintJobs>().Where(x => ids.Contains(x.Id) || x.Sync == false).ToListAsync();

        }
        catch (Exception ex)
        {
            Log.Error("GetSyncJobsAsync", ex);
        }

        return [];
    }

    internal async Task<List<PrintJobs>> GetPrintingByJobIds(string deviceName, ICollection<string> ids)
    {
        try
        {
            return await DbContext.Select<PrintJobs>().Where(x => ids.Contains(x.Id) && x.DeviceName == deviceName && x.JobId != 0).ToListAsync();
        }
        catch (Exception ex)
        {
            Log.Error("GetPrintingByJobIds", ex);
        }

        return [];
    }

    public async Task UpdateJobId(JobAddedNotification notification)
    {
        await DbContext.Update<PrintJobs>()
            .Set(x => x.JobId, notification.JobId)
            .Where(x => x.DeviceName == notification.PrinterName && x.Id == notification.Id)
            .ExecuteAffrowsAsync();

    }

    internal async Task<List<PrintJobs>> GetPrintingJobByIdsAsync(string printerName, ICollection<string> ids)
    {
        return await DbContext.Select<PrintJobs>()
                         .Where(x => x.DeviceName == printerName && ids.Contains(x.Id))
                         .ToListAsync();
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

    internal async Task<bool> AllJobCompleted(string document)
    {
        return await this.DbContext.Select<PrintJobs>()
        .Where(x => x.Id == document && x.Copies == x.PrintedCopies)
        .AnyAsync();
    }
}