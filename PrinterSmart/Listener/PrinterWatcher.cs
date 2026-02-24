using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using log4net;
using PrinterSmart.Models;
using static PrinterSmart.Library.GetPrintJobList;

namespace PrinterSmart.Listener;

public class PrinterWatcher
{
    private static readonly ILog log = LogManager.GetLogger(
        MethodBase.GetCurrentMethod()?.DeclaringType
    );

    /// <summary>
    ///     已经暂停任务
    /// </summary>
    private static readonly ConcurrentDictionary<int, JOB_INFO_1> pausedTasks = new();

    public static void JobFinish(int jobId)
    {
        if (pausedTasks.TryRemove(jobId, out _)) log.Info($"{jobId}任务从队列移除完成");
    }

    public static void Reset()
    {
        var ins = new List<int>(pausedTasks.Keys);
        var minkey = ins.Min();
        if (minkey > 0) minkey = 0;
        var newTasks = new ConcurrentDictionary<int, JOB_INFO_1>();
        foreach (var item in pausedTasks)
        {
            newTasks.TryAdd(minkey, item.Value);
            minkey--;
        }

        pausedTasks.Clear();
        Parallel.ForEach(newTasks, item => { pausedTasks.TryAdd(item.Key, item.Value); });
    }

    /// <summary>
    ///     获取打印任务并暂停
    /// </summary>
    /// <param name="printerName"></param>
    /// <returns></returns>
    public static async Task GetPrintJobAsync(string printerName)
    {
        var hPrinter = IntPtr.Zero;
        if (OpenPrinter(printerName, ref hPrinter, IntPtr.Zero) != IntPtr.Zero)
            try
            {
                var pcbNeeded = 0;
                var pcReturned = 0;
                EnumJobs(hPrinter, 0, -1, 1, IntPtr.Zero, 0, ref pcbNeeded, ref pcReturned);
                if (pcbNeeded > 0)
                {
                    var pBuffer = Marshal.AllocHGlobal(pcbNeeded);
                    if (
                        EnumJobs(
                            hPrinter,
                            0,
                            -1,
                            1,
                            pBuffer,
                            pcbNeeded,
                            ref pcbNeeded,
                            ref pcReturned
                        )
                    )
                    {
                        //JOB_INFO_1[] jobs = new JOB_INFO_1[pcReturned];
                        var pCurrent = pBuffer;
                        if (pcReturned > 0)
                        {
                            var tasks = new List<Task>(pcReturned);
                            for (var i = 0; i < pcReturned; i++)
                            {
                                var job = (JOB_INFO_1)
                                    Marshal.PtrToStructure(pCurrent, typeof(JOB_INFO_1));
                                pCurrent += Marshal.SizeOf(typeof(JOB_INFO_1));
                                var task = Task.Run(async () => { await PauseJobAndInsert(job, pCurrent, hPrinter); });
                                tasks.Add(task);
                            }

                            await Task.WhenAll(tasks);
                        }
                    }

                    Marshal.FreeHGlobal(pBuffer);
                }
            }
            catch (Exception ex)
            {
                log.Error("GetPrintJobAsync err", ex);
            }
            finally
            {
                ClosePrinter(hPrinter);
            }
        else
            log.Info("Failed to open printer");
    }

    private static async Task PauseJobAndInsert(
        JOB_INFO_1 job,
        IntPtr pCurrent,
        IntPtr hPrinter
    )
    {
        var jobId = job.JobId;

        if (job.pDocument.StartsWith("_PreparatoryJob_"))
        {
            log.Info($"job{jobId} ---> 备份文档，忽略");
            return;
        }

        if (pausedTasks.TryAdd(jobId, job))
        {
            if (job.Status != 1)
            {
                log.Info($"hPrinter:{hPrinter},job.jobId:{jobId},0,IntPtr.Zero{IntPtr.Zero},1");
                if (SetJob(hPrinter, jobId, 0, IntPtr.Zero, 1)) // 3 表示暂停任务
                {
                    log.Info($"Print job {jobId} paused successfully.");
                    log.Info(
                        $"Job ID: {jobId}, Document: {job.pDocument}, Status: {job.pStatus},{job.Status}"
                    );
                }
                else
                {
                    var errorCode = Marshal.GetLastWin32Error();
                    log.Error($"Failed to pause print job {jobId}. Error code: {errorCode}");
                }
            }

            var localTime = ConvertUtcSystemTimeToLocalTime(job.Submitted);
            var name = job.pDocument;
            var submitted = localTime.ToString("yyyy-MM-dd HH:mm:ss");
            log.Info($" 打印机{job.pPrinterName}添加任务-->jobId{jobId},");
            await WaitQueue.InsertAsync(name, submitted);
        }
        else
        {
            log.Warn($"任务{jobId} 已经添加到对队列中");
        }
    }

    #region winapi

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr FindFirstPrinterChangeNotification(
        string pName,
        int dwOptions,
        IntPtr pdwChange
    );

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool FindNextPrinterChangeNotification(IntPtr hChangeRequest);

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool FindClosePrinterChangeNotification(IntPtr hChangeRequest);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern IntPtr OpenPrinter(
        string pPrinterName,
        ref IntPtr phPrinter,
        IntPtr pDefault
    );

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool SetJob(
        IntPtr hPrinter,
        int JobId,
        int Level,
        IntPtr pJob,
        int Command
    );

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool EnumJobs(
        IntPtr hPrinter,
        int FirstJob,
        int NoJobs,
        int Level,
        IntPtr pJob,
        int cbBuf,
        ref int pcbNeeded,
        ref int pcReturned
    );

    #endregion
}