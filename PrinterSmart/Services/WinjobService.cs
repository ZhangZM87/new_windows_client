using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using log4net;
using PrinterCore.Library;
using PrinterCore.Model.WinModel;
using PrinterSmart.Db;
using PrinterSmart.Models;

namespace PrinterSmart.Services;

internal class WinjobService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(WinjobService));
    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern bool SetJob(IntPtr hPrinter, int JobId, int Level, IntPtr pJob, int Command);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    private const int JOB_CONTROL_RESUME = 2; //2 = 任务恢复

    public static int UpdateWinJob(WinJobs winJob)
    {
        try
        {
            using var connection = MySqLite.GetSmartConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"UPDATE WinJobs SET 
                            Code=@Code, 
                            JobId=@JobId, 
                            pPrinterName=@pPrinterName, 
                            pDocument=@pDocument, 
                            Submitted=@Submitted, 
                            TotalPages=@TotalPages, 
                            pStatus=@pStatus, 
                            Status=@Status, 
                            dmSize=@dmSize, 
                            dmOrientation=@dmOrientation, 
                            dmPaperSize=@dmPaperSize, 
                            dmPaperLength=@dmPaperLength, 
                            dmPaperWidth=@dmPaperWidth, 
                            dmScale=@dmScale, 
                            dmCopies=@dmCopies, 
                            dmDefaultSource=@dmDefaultSource, 
                            dmPrintQuality=@dmPrintQuality, 
                            dmColor=@dmColor, 
                            dmDuplex=@dmDuplex, 
                            dmMediaType=@dmMediaType, 
                            UnitPrice=@UnitPrice, 
                            Price=@Price, 
                            item2=@item2, 
                            item3=@item3, 
                            item4=@item4
                            WHERE JobId = @JobId AND Submitted = @Submitted";
            AddParameters(command, winJob);
            return command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Log.Error("UpdateTypeWinJob", ex);
        }

        return 0;
    }

    public static int UpdateTypeWinJob(int JobId, string Submitted, int NewType = 1)
    {
        try
        {
            using var connection = MySqLite.GetSmartConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"UPDATE WinJobs SET Type = @NewType WHERE JobId = @JobId AND Submitted = @Submitted";
            command.Parameters.AddWithValue("@NewType", NewType);
            command.Parameters.AddWithValue("@JobId", JobId);
            command.Parameters.AddWithValue("@Submitted", Submitted);
            // 执行更新
            return command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Log.Error("UpdateTypeWinJob", ex);
        }

        return 0;
    }

    /// <summary>
    ///     删除驱动中打印任务
    /// </summary>
    /// <param name="jobId"></param>
    /// <returns></returns>
    public static bool DeleteJob(int jobId)
    {
        try
        {
            using var searcher =
                new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob WHERE JobId='" + jobId + "'");
            var managementObjectCollection = searcher.Get();
            if (managementObjectCollection.Count > 0)
                foreach (ManagementObject job in managementObjectCollection)
                {
                    job.Delete();
                    return true;
                }
        }
        catch (Exception ex)
        {
            Log.Error("DeleteJob", ex);
        }

        return false;
    }

    public static int AddWinJob(WinJobs winJob)
    {
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
                INSERT OR IGNORE INTO WinJobs (Code, Type, FileUrl, LocalPath, JobId, pPrinterName, pDocument, Submitted, TotalPages, 
                                     pStatus, Status, dmSize, dmOrientation, dmPaperSize, dmPaperLength, dmPaperWidth, 
                                     dmScale, dmCopies, dmDefaultSource, dmPrintQuality, dmColor, dmDuplex, dmMediaType,UnitPrice, Price, item2, item3, item4, Deleted)
                VALUES (@Code, @Type, @FileUrl, @LocalPath, @JobId, @pPrinterName, @pDocument, @Submitted, @TotalPages, 
                        @pStatus, @Status, @dmSize, @dmOrientation, @dmPaperSize, @dmPaperLength, @dmPaperWidth, 
                        @dmScale, @dmCopies, @dmDefaultSource, @dmPrintQuality, @dmColor, @dmDuplex, @dmMediaType, @UnitPrice, @Price, @item2, @item3, @item4, @Deleted)";

        AddParameters(command, winJob);
        return command.ExecuteNonQuery();
    }

    private static void AddParameters(SQLiteCommand command, WinJobs winJob)
    {
        command.Parameters.AddWithValue("@Code", winJob.Code);
        command.Parameters.AddWithValue("@Type", winJob.Type);
        command.Parameters.AddWithValue("@FileUrl", winJob.FileUrl);
        command.Parameters.AddWithValue("@LocalPath", winJob.LocalPath);
        command.Parameters.AddWithValue("@JobId", winJob.JobId);
        command.Parameters.AddWithValue("@pPrinterName", winJob.pPrinterName);
        command.Parameters.AddWithValue("@pDocument", winJob.pDocument);
        command.Parameters.AddWithValue("@Submitted", winJob.Submitted);
        command.Parameters.AddWithValue("@TotalPages", winJob.TotalPages);
        command.Parameters.AddWithValue("@pStatus", winJob.pStatus);
        command.Parameters.AddWithValue("@Status", winJob.Status);
        command.Parameters.AddWithValue("@dmSize", winJob.dmSize);
        command.Parameters.AddWithValue("@dmOrientation", winJob.dmOrientation);
        command.Parameters.AddWithValue("@dmPaperSize", winJob.dmPaperSize);
        command.Parameters.AddWithValue("@dmPaperLength", winJob.dmPaperLength);
        command.Parameters.AddWithValue("@dmPaperWidth", winJob.dmPaperWidth);
        command.Parameters.AddWithValue("@dmScale", winJob.dmScale);
        command.Parameters.AddWithValue("@dmCopies", winJob.dmCopies);
        command.Parameters.AddWithValue("@dmDefaultSource", winJob.dmDefaultSource);
        command.Parameters.AddWithValue("@dmPrintQuality", winJob.dmPrintQuality);
        command.Parameters.AddWithValue("@dmColor", winJob.dmColor);
        command.Parameters.AddWithValue("@dmDuplex", winJob.dmDuplex);
        command.Parameters.AddWithValue("@dmMediaType", winJob.dmMediaType);
        command.Parameters.AddWithValue("@UnitPrice", winJob.UnitPrice);
        command.Parameters.AddWithValue("@Price", winJob.Price);
        command.Parameters.AddWithValue("@item2", winJob.item2);
        command.Parameters.AddWithValue("@item3", winJob.item3);
        command.Parameters.AddWithValue("@item4", winJob.item4);
        command.Parameters.AddWithValue("@Deleted", winJob.Deleted);
    }

    public static WinJobs FormatJobInfo(JOB_INFO_2 jobInfo, DEVMODE devMode)
    {
        Log.Info($"devMode.dmCopies:{devMode.dmCopies.ToString()}");
        //short dmCopies = (short)(devMode.dmCopies > 100 ? 1 : devMode.dmCopies);
        var dmCopies = devMode.dmCopies;
        var localTime = ConvertUtcSystemTimeToLocalTime(jobInfo.Submitted);
        var winJobs = new WinJobs
        {
            Type = 0,
            JobId = jobInfo.JobId,
            pPrinterName = jobInfo.pPrinterName,
            pDocument = jobInfo.pDocument,
            Submitted = localTime.ToString("yyyy-MM-dd HH:mm:ss"),
            TotalPages = jobInfo.TotalPages,
            pStatus = jobInfo.pStatus,
            Status = jobInfo.Status.ToString(),
            dmSize = devMode.dmSize.ToString(),
            dmOrientation = devMode.dmOrientation.ToString(),
            dmPaperSize = devMode.dmPaperSize.ToString(),
            dmPaperLength = devMode.dmPaperLength.ToString(),
            dmPaperWidth = devMode.dmPaperWidth.ToString(),
            dmScale = devMode.dmScale.ToString(),
            dmCopies = dmCopies.ToString(),
            dmDefaultSource = devMode.dmDefaultSource.ToString(),
            dmPrintQuality = devMode.dmPrintQuality.ToString(),
            dmColor = devMode.dmColor.ToString(),
            dmDuplex = devMode.dmDuplex.ToString(),
            dmMediaType = devMode.dmMediaType.ToString(),
            UnitPrice = "0.00",
            Price = "0.00"
        };
        return winJobs;
    }


    public static DateTime ConvertUtcSystemTimeToLocalTime(SYSTEMTIME utcSystemTime)
    {
        if (!Win32Api.SystemTimeToFileTime(ref utcSystemTime, out var utcFileTime)) return new DateTime();
        return Win32Api.FileTimeToLocalFileTime(ref utcFileTime, out var localFileTime)
            ? DateTime.FromFileTimeUtc(localFileTime)
            : new DateTime();
    }



    public static bool ResumeByJobId(int jobId, string printerName)
    {
        try
        {
            // 使用 SetJob API 恢复任务
            if (ResumePrintJob(printerName, jobId))
            {
                Log.Info($"[ResumeByJobId]成功恢复打印任务 打印机{printerName}jobId {jobId} ");
            }
            else
            {
                Log.Error($"[ResumeByJobId]恢复任务 {jobId} 失败");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            return false;
        }

        return true;
    }


    public static async Task<bool> ResumePausedPrintJobs(List<int> ids)
    {
        try
        {
            foreach (var winJobs in ids.Select(GetWinJobs)) // 遍历所有暂停任务
            {
                var jobId = winJobs.JobId;
                var printerName = winJobs.pPrinterName;

                // 使用 SetJob API 恢复任务
                if (ResumePrintJob(printerName, jobId))
                {
                    Log.Info($"成功恢复打印任务 文件名{winJobs.pDocument}jobId {jobId} ");
                }
                else
                {
                    Log.Error($"恢复任务 {jobId} 失败");
                    continue;
                }

                //if (!IsPrintJobPaused(jobId))
                //{
                //    Log.Info($"文件 {winJobs.pDocument} 任务 {jobId} 已恢复或不存在，跳过");
                //    continue;
                //}
                //if (!IsPrinterReady(printerName))
                //{
                //    Log.Warn($"打印机 {printerName} 状态异常，跳过任务 文件名{winJobs.pDocument}jobId {jobId}");
                //    continue;
                //}

                //// 重新确认任务状态
                //await Task.Delay(1000);
                //if (IsPrintJobPaused(jobId))
                //{
                //    Log.Error($" 文件名{winJobs.pDocument}jobId {jobId} 恢复失败，仍然是暂停状态");
                //}
                //else
                //{
                //    Log.Info($" 文件名{winJobs.pDocument}jobId {jobId} 确认已恢复");
                //}
            }

            return true;
        }
        catch (Exception ex)
        {
            Log.Error("恢复任务时发生异常", ex);
            return false;
        }
    }


    /// <summary>
    /// 使用 Win32 API 进行恢复
    /// </summary>
    private static bool ResumePrintJob(string printerName, int jobId)
    {
        var hPrinter = PrinterIntptrs.GetOrOpenPrinter(printerName);
        bool result = SetJob(hPrinter, jobId, 0, IntPtr.Zero, JOB_CONTROL_RESUME);
        return result;
    }


    public static WinJobs GetWinJobs(int id)
    {
        var winJob = new WinJobs();
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM WinJobs WHERE Id=" + id;
        using var reader = command.ExecuteReader();
        while (reader.Read()) winJob = ReadWinJob(reader);

        return winJob;
    }


    private static WinJobs ReadWinJob(IDataReader reader)
    {
        var winJob = new WinJobs();

        winJob.Id = Convert.ToInt32(reader["Id"]);
        winJob.Code = Convert.ToInt32(reader["Code"]);
        winJob.Type = Convert.ToInt32(reader["Type"]);
        winJob.FileUrl = Convert.ToString(reader["FileUrl"]);
        winJob.LocalPath = Convert.ToString(reader["LocalPath"]);
        winJob.JobId = Convert.ToInt32(reader["JobId"]);
        winJob.pPrinterName = Convert.ToString(reader["pPrinterName"]);
        winJob.pDocument = Convert.ToString(reader["pDocument"]);
        winJob.Submitted = Convert.ToString(reader["Submitted"]);
        winJob.TotalPages = Convert.ToInt32(reader["TotalPages"]);
        winJob.pStatus = Convert.ToString(reader["pStatus"]);
        winJob.Status = Convert.ToString(reader["Status"]);
        winJob.dmSize = Convert.ToString(reader["dmSize"]);
        winJob.dmOrientation = Convert.ToString(reader["dmOrientation"]);
        winJob.dmPaperSize = Convert.ToString(reader["dmPaperSize"]);
        winJob.dmPaperLength = Convert.ToString(reader["dmPaperLength"]);
        winJob.dmPaperWidth = Convert.ToString(reader["dmPaperWidth"]);
        winJob.dmScale = Convert.ToString(reader["dmScale"]);
        winJob.dmCopies = Convert.ToString(reader["dmCopies"]);
        winJob.dmDefaultSource = Convert.ToString(reader["dmDefaultSource"]);
        winJob.dmPrintQuality = Convert.ToString(reader["dmPrintQuality"]);
        winJob.dmColor = Convert.ToString(reader["dmColor"]);
        winJob.dmDuplex = Convert.ToString(reader["dmDuplex"]);
        winJob.dmMediaType = Convert.ToString(reader["dmMediaType"]);
        winJob.UnitPrice = Convert.ToString(reader["UnitPrice"]);
        winJob.Price = Convert.ToString(reader["Price"]);
        winJob.item2 = Convert.ToString(reader["item2"]);
        winJob.item3 = Convert.ToString(reader["item3"]);
        winJob.item4 = Convert.ToString(reader["item4"]);

        return winJob;
    }

    /// <summary>
    /// 判断打印任务是否处于暂停状态
    /// </summary>
    private static bool IsPrintJobPaused(int jobId)
    {
        using var searcher = new ManagementObjectSearcher($"SELECT * FROM Win32_PrintJob WHERE JobId={jobId}");
        foreach (ManagementObject job in searcher.Get())
        {
            string? jobStatus = job["Status"]?.ToString()?.ToLower(); // 获取任务状态

            if (!string.IsNullOrEmpty(jobStatus) && jobStatus.Contains("paused"))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 检查打印机是否可用（防止卡纸、缺纸等问题）
    /// </summary>
    private static bool IsPrinterReady(string printerName)
    {
        using var searcher = new ManagementObjectSearcher($"SELECT * FROM Win32_Printer WHERE Name='{printerName}'");
        foreach (ManagementObject printer in searcher.Get())
        {
            int status = Convert.ToInt32(printer["PrinterStatus"] ?? 0);
            return status == 3; // 3 = Ready
        }
        return false;
    }

}