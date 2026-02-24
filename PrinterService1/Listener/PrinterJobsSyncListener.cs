using Autofac;
using PrinterCommon.Attributes;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterService.Config;
using PrinterService.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrinterService.Listener;
/// <summary>
///  同步未同步至服务器的打印状态
/// </summary>
[Components(ServiceLifetime.Singleton)]
internal class PrinterJobsSyncListener
{
    private static readonly PrinterJobService PrinterJobService = AutofacConfig.Container?.Resolve<PrinterJobService>();
    private readonly HashSet<string> _syncJobs = new();

    /// <summary>
    ///     打印任务状态同步
    /// </summary>
    public async Task StartSyncJobs()
    {
        var jobs = await PrinterJobService.GetSyncJobsAsync(_syncJobs);
        if (jobs.Count > 0)
        {
            var syncJobs = jobs.Select(x => new JobsStatus { JobId = x.Id, Msg = "", Status = x.Status.ToString() }).ToList();
            var result = await PrinterJobService.SubmitStatus<ResultSuccess>(syncJobs);
            if (result is { code: 200, success: true })
            {
                Parallel.ForEach(jobs, Body);
                _syncJobs.Clear();
            }
        }
    }

    private static async void Body(PrintJobs item)
    {
        item.Sync = true;
        await PrinterJobService.Update(item);
    }

    public bool RegisterJob(string id)
    {
        return _syncJobs.Add(id);
    }

    public void RegisterJobs(List<string> ids)
    {
        foreach (var item in ids)
        {
            _syncJobs.Add(item);
        }
    }
}