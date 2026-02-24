using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CustomControlLibrary.ViewModel;
using log4net;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using Application = System.Windows.Application;
using Settings = Printer.Properties.Settings;

namespace Printer.ViewModel;

public class JobListViewModel : ViewModelBase
{
    private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);
    private readonly string _deviceSn = Settings.Default.DeviceSn;
    private readonly bool _isListener = true;
    private HashSet<string> _printJobIds;

    public ObservableCollection<PrintJobs> PrintJobs { get; set; } = new();

    public async Task InitAsync(CancellationToken? cancellationToken = null)
    {
        var token = cancellationToken ?? CancellationToken.None;
        while (Settings.Default.IsActivePage == "JobList" && _isListener)
        {
            if (token != CancellationToken.None && token.IsCancellationRequested)
                throw new OperationCanceledException("InitAsync task canceled ...");
            _printJobIds = PrintJobs.Select(x => x.Id).ToHashSet();
            var jobData = await GetOrderList();
            foreach (var item in jobData.Where(item => !_printJobIds.Contains(item.Id)))
                Application.Current.Dispatcher.Invoke(() => { PrintJobs.Add(item); });
            await Task.Delay(5000, token);
        }
    }

    private async Task<List<PrintJobs>> GetOrderList()
    {
        var url = "/api/cloud/win/getJobList";
        var postData = new { sn = _deviceSn }; // 替换为实际的POST数据对象
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<List<PrintJobs>>>(url, postData);
            if (result?.data != null) return result.data;
        }
        catch
        {
            //log.Error("GetOrderList", ex);
        }

        DeleteDir();
        return new List<PrintJobs>();
    }

    //删除下载文件夹
    public static void DeleteDir()
    {
        var currentHour = DateTime.Now.Hour;
        if (currentHour > 1) return;
        try
        {
            var rootFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Downloads");
            for (var i = 2; i < 7; i++)
            {
                var oldFolder = Path.Combine(rootFolder, DateTime.Now.AddDays(-i).ToString("yyyyMMdd"));
                if (Directory.Exists(oldFolder)) Directory.Delete(oldFolder);
            }
        }
        catch (Exception ex)
        {
            Log.Error("deleteDir", ex);
        }
    }

    public void Delete(long id)
    {
        var first = PrintJobs.FirstOrDefault(x => x.Id == id.ToString());
        if (first != null) PrintJobs.Remove(first);
    }
}