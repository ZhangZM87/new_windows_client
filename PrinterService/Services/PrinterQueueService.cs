using PrinterCommon.Models.DbModel;
using PrinterUtility.Db;
using System;
using System.Threading.Tasks;

namespace PrinterService.Services;

internal class PrinterQueueService(IFreeSql dbContext)
    : BaseServiceAsync<PrinterQueue, long>(dbContext)
{
    //public string Id { get; set; }
    //public int Status { get; set; }
    //public int JobId { get; set; }
    //public DateTime PrinterTime { get; set; }
    public async Task<int> Insert(PrintJobs printJobs)
    {
        var dto = new PrinterQueue
        {

            Status = printJobs.Status,
            JobId = 0,
            PrinterTime = DateTime.Now
        };
        if (long.TryParse(printJobs.Id, out var id))
        {
            dto.Id = id;
        }
        return await this.Create(dto);
    }

    //public static int Insert(PrintJobs printJobs)
    //{
    //    try
    //    {
    //        var dto = new PrinterQueueService
    //        {
    //            Id = printJobs.Id,
    //            Status = printJobs.Status,
    //            JobId = 0,
    //            PrinterTime = DateTime.Now
    //        };
    //        using var connection = MySqLite.GetConnection();
    //        connection.Open();
    //        using var command = connection.CreateCommand();
    //        command.CommandText =
    //            "INSERT OR IGNORE Into PrinterQueue (Id, Status, PrinterTime) VALUES (@Id, @Status, @PrinterTime)";
    //        command.Parameters.AddWithValue("@Id", dto.Id);
    //        command.Parameters.AddWithValue("@Status", dto.Status);
    //        command.Parameters.AddWithValue("@PrinterTime", dto.PrinterTime);
    //        return command.ExecuteNonQuery();
    //    }
    //    catch
    //    {
    //        // ignored
    //    }

    //    return 0;
    //}
}