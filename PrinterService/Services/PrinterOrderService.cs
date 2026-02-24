using PrinterCommon.Models.DbModel;
using PrinterService.Db;

namespace PrinterService.Services;

internal class PrinterOrderService
{
    public static int Insert(PrinterOrder dto)
    {
        try
        {
            using var connection = MySqLite.GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                "INSERT OR IGNORE INTO PrinterOrder (Id, Status, PrinterTime) VALUES (@Id, @Status, @PrinterTime)";
            command.Parameters.AddWithValue("@Id", dto.Id);
            command.Parameters.AddWithValue("@Status", dto.Status);
            command.Parameters.AddWithValue("@PrinterTime", dto.PrinterTime);
            return command.ExecuteNonQuery();
        }
        catch
        {
            // ignored
        }

        return 0;
    }
}