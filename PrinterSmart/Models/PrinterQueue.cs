using log4net;
using PrinterSmart.Db;
using System;

namespace PrinterSmart.Models;

internal class PrinterQueue
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterQueue));
    public string Id { get; set; }
    public int Status { get; set; }
    public int JobId { get; set; }
    public DateTime PrinterTime { get; set; }

    //新增
    public static int Insert(string id, int JobId, DateTime PrinterTime)
    {
        try
        {
            var dto = new PrinterQueue
            {
                Id = id,
                Status = 0,
                JobId = JobId,
                PrinterTime = PrinterTime
            };
            using (var connection = MySqLite.GetConnection())
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText =
                        "INSERT OR IGNORE INTO PrinterQueue (Id, JobId, Status, PrinterTime) VALUES (@Id, @JobId, @Status, @PrinterTime)";
                    command.Parameters.AddWithValue("@Id", dto.Id);
                    command.Parameters.AddWithValue("@Status", dto.Status);
                    command.Parameters.AddWithValue("@JobId", dto.JobId);
                    command.Parameters.AddWithValue("@PrinterTime", dto.PrinterTime);
                    return command.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }

        return 0;
    }

    //public static bool IsExist(string id)
    //{
    //    using var connection = MySqLite.GetConnection();
    //    connection.Open();
    //    var query = "SELECT * FROM PrinterQueue WHERE Id='" + id + "'";
    //    using var command = new SQLiteCommand(query, connection);
    //    using var reader = command.ExecuteReader();
    //    return reader.HasRows;
    //}
}