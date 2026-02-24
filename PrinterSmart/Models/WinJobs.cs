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
using Newtonsoft.Json;
using PrinterSmart.Db;
using PrinterUtility.Print;
using static PrinterSmart.Library.GetPrintJobInfo;


namespace PrinterSmart.Models;

internal class WinJobs
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(WinJobs));

    private static readonly SemaphoreSlim _semaphore = new(1);

    public int Id { get; set; }
    public int Index { get; set; }
    public int Code { get; set; }
    public int Type { get; set; }
    public string FileUrl { get; set; }
    public string LocalPath { get; set; }
    public int JobId { get; set; }
    public string pPrinterName { get; set; }
    public string pDocument { get; set; }
    public string Submitted { get; set; }
    public int TotalPages { get; set; }
    public string TotalPagesText => TotalPages + "页";
    public string pStatus { get; set; }
    public string Status { get; set; }
    public string dmSize { get; set; }
    public string dmOrientation { get; set; }
    public string dmPaperSize { get; set; }
    public string dmPaperLength { get; set; }
    public string dmPaperWidth { get; set; }
    public string dmPaperSizeText => GetSize(dmPaperWidth, dmPaperLength);
    public string dmScale { get; set; }
    public string dmCopies { get; set; }
    public string dmCopiesText => dmCopies + "份";
    public string dmDefaultSource { get; set; }

    public string dmPrintQuality { get; set; }

    //2彩色打印。1表示单色（黑白）打印。
    public string dmColor { get; set; }
    public string dmColorText => dmColor == "2" ? "彩色" : "黑白";

    //1表示普通（非双面）打印。2表示短边绑定，即页面的长边缘是水平的。3表示长边绑定，即页面的长边缘是垂直的。
    public string dmDuplex { get; set; }
    public string dmDuplexText => dmDuplex == "1" ? "单面" : "双面";
    public string dmMediaType { get; set; }

    public string dmMediaTypeText
    {
        get
        {
            if (dmMediaType == "2")
                return "光泽";
            if (dmMediaType == "3")
                return "透明";
            return "普通";
        }
    }

    public string UnitPrice { get; set; }
    public string Price { get; set; }
    public string PriceText => $"￥{Price} (￥{UnitPrice}/张)";
    public int Deleted { get; set; }
    public string item2 { get; set; }
    public string item3 { get; set; }
    public string item4 { get; set; }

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

    public static void DeleteAllJob()
    {
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "Update WinJobs set Deleted=1";
        command.ExecuteNonQuery();
    }

    /// <summary>
    ///     获取打印队列中打印状态为2的任务
    /// </summary>
    /// <returns></returns>
    public static List<WinJobs> GetAllWinJobs(int type = 2)
    {
        var winJobs = new List<WinJobs>();
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM WinJobs WHERE type=@type AND Deleted=0";
        command.Parameters.AddWithValue("@type", type);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var winJob = ReadWinJob(reader);
            winJobs.Add(winJob);
        }

        return winJobs;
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

    public static WinJobs GetWinJobs(WinJobs winJobs)
    {
        WinJobs winJob = null;
        try
        {
            using (var connection = MySqLite.GetSmartConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText =
                    $"SELECT * FROM WinJobs WHERE JobId={winJobs.JobId} AND pPrinterName='{winJobs.pPrinterName}' AND pDocument='{winJobs.pDocument}' AND Submitted ='{winJobs.Submitted}' AND TotalPages={winJobs.TotalPages} AND Status='{winJobs.Status}' AND dmSize='{winJobs.dmSize}' AND  dmOrientation='{winJobs.dmOrientation}' AND dmPaperSize='{winJobs.dmPaperSize}' AND dmCopies='{winJobs.dmCopies}' AND dmColor='{winJobs.dmColor}' AND  dmDuplex='{winJobs.dmDuplex}' AND  dmMediaType='{winJobs.dmMediaType}' AND UnitPrice='{winJobs.UnitPrice}' AND Price='{winJobs.Price}'";
                //log.Info($"command:{command.CommandText}");
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read()) winJob = ReadWinJob(reader);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error("GetWinJobs", ex);
        }

        return winJob;
    }

    public static WinJobs GetLastWinJobs()
    {
        var winJob = new WinJobs();
        using (var connection = MySqLite.GetSmartConnection())
        {
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM WinJobs WHERE " +
                //"type=1 AND " +
                "Deleted=0 ORDER BY Id DESC LIMIT 1";
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read()) winJob = ReadWinJob(reader);
            }
        }

        return winJob;
    }

    /// <summary>
    ///     删除数据库中打印机任务
    /// </summary>
    /// <param name="id"></param>
    public static async Task<int> DeleteWinDataBaseJobAsync(int id)
    {
        var winJobs = GetWinJobs(id);
        using var connection = MySqLite.GetSmartConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE WinJobs SET Deleted=1 WHERE Id=@Id";
        command.Parameters.AddWithValue("@Id", id);
        // 只删除数据库，不删除队列
        //await Task.Run(() => DeleteJob(winJobs.JobId));
        await command.ExecuteNonQueryAsync();
        return winJobs.JobId;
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
            _semaphore.Wait();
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
        finally
        {
            _semaphore.Release();
        }

        return false;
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

    /// <summary>
    ///     恢复打印机任务
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    public static int ResumeJob(List<int> ids)
    {
        try
        {
            foreach (var winJob in ids.Select(GetWinJobs))
            {
                using var searcher =
                    new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob WHERE JobId='" + winJob.JobId + "'");
                if (searcher.Get().Count > 0)
                    foreach (ManagementObject printJob in searcher.Get())
                    {
                        printJob.InvokeMethod("Resume", null);
                        foreach (var property in printJob.Properties)
                            // 输出属性名称和值
                            Log.Info($"Property Name: {property.Name}" + $"Property Value: {property.Value}");
                        Log.Info($"====={winJob.pPrinterName}====");
                        Task.Run(() =>
                        {
                            try
                            {
                                Log.Info("=====write error start====");
                                PrinterErrorRepository.AddPrinterErrorQueue(winJob.pPrinterName, "PrinterSmart",
                                    winJob.JobId.ToString());
                                Log.Info("=====write error end====");
                            }
                            catch (Exception ex)
                            {
                                Log.Error(ex);
                            }
                        });
                    }

                UpdateTypeWinJob(winJob.JobId, winJob.Submitted);
            }

            return 1;
        }
        catch (Exception ex)
        {
            Log.Info("ResumeJob", ex);
        }

        return 0;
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

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SystemTimeToFileTime(ref SYSTEMTIME lpSystemTime, out long lpFileTime);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool FileTimeToLocalFileTime(ref long lpFileTime, out long lpLocalFileTime);

    public static DateTime ConvertUtcSystemTimeToLocalTime(SYSTEMTIME utcSystemTime)
    {
        if (!SystemTimeToFileTime(ref utcSystemTime, out var utcFileTime)) return new DateTime();
        return FileTimeToLocalFileTime(ref utcFileTime, out var localFileTime)
            ? DateTime.FromFileTimeUtc(localFileTime)
            : new DateTime();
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
}

public class PrintSetting
{
    [JsonProperty("product_id")] public string ProductId { get; set; }

    [JsonProperty("productKey")] public string ProductKey { get; set; }

    [JsonProperty("UnitPrice")] public double UnitPrice { get; set; }

    [JsonProperty("Price")] public double Price { get; set; }

    [JsonProperty("number")] public int Number { get; set; }

    [JsonProperty("copies")] public int Copies { get; set; }
}